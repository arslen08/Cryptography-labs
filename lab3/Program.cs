using System;
using System.IO;
using System.Linq;
using System.Numerics;
using CryptoLab;
using CryptoLab.Mathematics;

int[] sizes = { 16, 24, 32 };
byte[] moduli = { 0x1B, 0x1D, 0x2B };
CipherMode[] modes = Enum.GetValues<CipherMode>();
PaddingMode[] paddings = Enum.GetValues<PaddingMode>();
Random random = new(42);

Console.WriteLine("1. Арифметика GF(2^8):");
TestField();
Console.WriteLine("\n2. RIJNDAEL:");
TestRijndael();
Console.WriteLine("\n3. РЕЖИМЫ И НАБИВКИ:");
TestModeVectors();
await TestArraysAsync();
await TestFilesAsync(args);
Console.WriteLine("\nВсе проверки пройдены.");

void TestField()
{
    IGaloisFieldService field = new GaloisFieldService();
    byte sum = field.Add(0x57, 0x83);
    byte product = field.Multiply(0x57, 0x83, 0x1B);
    byte inverse = field.Inverse(0x53, 0x1B);
    Require(sum == 0xD4, "Сложение");
    Require(product == 0xC1, "Умножение");
    Require(inverse == 0xCA && field.Multiply(0x53, inverse, 0x1B) == 1, "Обратный элемент");
    Console.WriteLine($"Сложение: 0x57 + 0x83 = 0x{sum:X2}");
    Console.WriteLine($"Умножение: 0x57 * 0x83 = 0x{product:X2}");
    Console.WriteLine($"Обратный к 0x53: 0x{inverse:X2}");
    Require(field.IsIrreducible(0x1B) && !field.IsIrreducible(0x01), "Неприводимость");
    Console.WriteLine("0x11B: неприводим; 0x101: приводим");
    var irreducible = field.GetIrreduciblePolynomials();
    Require(irreducible.Count == 30, "Число неприводимых полиномов");
    Console.WriteLine(string.Join(" ", irreducible.Select(m => $"0x{(0x100 | m):X3}")));
    Console.WriteLine($"Количество: {irreducible.Count}");
    var factors = field.Factorize(0x27);
    Require(factors.SequenceEqual(new BigInteger[] { 3, 3, 11 }), "Факторизация");
    Console.WriteLine("0x27 = " + string.Join(" * ", factors.Select(f => $"0x{f:X2}")));
    Expect<ArgumentException>(() => field.Multiply(0x57, 0x83, 0x01));
    Expect<ArgumentException>(() => field.Inverse(0x53, 0x01));
    Expect<DivideByZeroException>(() => field.Inverse(0, 0x1B));
}

void TestRijndael()
{
    string[] expected = {
        "69C4E0D86A7B0430D8CDB78070B4C55A",
        "DDA97CA4864CDFE06EAF70A0EC0D7191",
        "8EA2B7CA516745BFEAFC49904B496089"
    };
    byte[] plaintext = Convert.FromHexString("00112233445566778899AABBCCDDEEFF");
    for (int i = 0; i < sizes.Length; i++)
    {
        int keySize = sizes[i];
        byte[] key = Enumerable.Range(0, keySize).Select(x => (byte)x).ToArray();
        ISymmetricCipher cipher = new Rijndael(16);
        cipher.SetRoundKeys(key);
        byte[] actual = cipher.EncryptBlock(plaintext);
        byte[] reference = Convert.FromHexString(expected[i]);
        Require(actual.SequenceEqual(reference), $"AES-{keySize * 8} шифрование");
        Require(cipher.DecryptBlock(reference).SequenceEqual(plaintext), $"AES-{keySize * 8} дешифрование");
        Console.WriteLine($"AES-{keySize * 8}: {Convert.ToHexString(actual)} — OK");
    }
    int count = 0;
    foreach (byte modulus in moduli)
    foreach (int blockSize in sizes)
    {
        ISymmetricCipher cipher = new Rijndael(blockSize, modulus);
        foreach (int keySize in sizes)
        {
            cipher.SetRoundKeys(RandomBytes(keySize));
            for (int i = 0; i < 10; i++)
            {
                byte[] block = RandomBytes(blockSize);
                Require(cipher.DecryptBlock(cipher.EncryptBlock(block)).SequenceEqual(block),
                    $"Rijndael {blockSize}/{keySize}/{modulus:X2}");
                count++;
            }
        }
    }
    Console.WriteLine($"Проверки обратимости и переиспользования ключей: {count}");
    Expect<ArgumentException>(() => new Rijndael(16, 0x01));
    Expect<InvalidOperationException>(() => new Rijndael(16).EncryptBlock(new byte[16]));
}

void TestModeVectors()
{
    byte[] key = Convert.FromHexString("2B7E151628AED2A6ABF7158809CF4F3C");
    byte[] block = Convert.FromHexString("6BC1BEE22E409F96E93D7E117393172A");
    byte[] iv = Convert.FromHexString("000102030405060708090A0B0C0D0E0F");
    byte[] counter = Convert.FromHexString("F0F1F2F3F4F5F6F7F8F9FAFBFCFDFEFF");
    var vectors = new (CipherMode Mode, byte[]? IV, string Hex)[]
    {
        (CipherMode.ECB, null, "3AD77BB40D7A3660A89ECAF32466EF97"),
        (CipherMode.CBC, iv, "7649ABAC8119B246CEE98E9B12E9197D"),
        (CipherMode.CFB, iv, "3B3FD92EB72DAD20333449F8E83CFB4A"),
        (CipherMode.OFB, iv, "3B3FD92EB72DAD20333449F8E83CFB4A"),
        (CipherMode.CTR, counter, "874D6191B620E3261BEF6864990DB6CE"),
        (CipherMode.PCBC, iv, "7649ABAC8119B246CEE98E9B12E9197D")
    };
    foreach (var v in vectors)
    {
        var ctx = new CipherContext(new Rijndael(16), key, v.Mode, PaddingMode.Zeros, v.IV);
        byte[] expected = Convert.FromHexString(v.Hex);
        Require(ctx.Encrypt(block).SequenceEqual(expected), $"Вектор {v.Mode}");
        Require(ctx.Decrypt(expected, block.Length).SequenceEqual(block), $"Обратный вектор {v.Mode}");
    }
    Console.WriteLine($"Контрольные проверки режимов: {vectors.Length} OK");
}

async Task TestArraysAsync()
{
    int combinations = 0;
    int checks = 0;
    foreach (byte modulus in moduli)
    foreach (int blockSize in sizes)
    {
        ISymmetricCipher cipher = new Rijndael(blockSize, modulus);
        foreach (int keySize in sizes)
        {
            byte[] key = RandomBytes(keySize);
            foreach (CipherMode mode in modes)
            foreach (PaddingMode padding in paddings)
            {
                var ctx = MakeContext(cipher, key, mode, padding);
                foreach (int length in new[] { 0, 1, blockSize - 1, blockSize, blockSize + 1, 2 * blockSize + 3 })
                {
                    byte[] data = RandomBytes(length);
                    if (length > 0) data[^1] = 0;
                    byte[] encrypted = await ctx.EncryptAsync(data);
                    byte[] decrypted = await ctx.DecryptAsync(encrypted,
                        padding == PaddingMode.Zeros ? data.Length : (int?)null);
                    Require(data.SequenceEqual(decrypted), $"Массив {mode}/{padding}/{blockSize}/{keySize}/{modulus:X2}/{length}");
                    int expectedLength = padding == PaddingMode.Zeros
                        ? ((length + blockSize - 1) / blockSize) * blockSize
                        : (length / blockSize + 1) * blockSize;
                    Require(encrypted.Length == expectedLength, $"Длина шифртекста {mode}/{padding}");
                    checks++;
                }
                combinations++;
            }
        }
        Console.WriteLine($"Массивы: модуль 0x{(0x100 | modulus):X3}, блок {blockSize * 8} бит — OK");
    }
    Console.WriteLine($"Комбинации: {combinations}; проверки массивов: {checks}");
}

async Task TestFilesAsync(string[] paths)
{
    string root = Path.GetFullPath("test_output");
    Directory.CreateDirectory(root);
    string textPath = Path.Combine(root, "sample.txt");
    string binaryPath = Path.Combine(root, "sample.bin");
    string emptyPath = Path.Combine(root, "empty.bin");
    string largePath = Path.Combine(root, "large.bin");
    await File.WriteAllTextAsync(textPath, "Лабораторная работа №3. Проверка Rijndael.\n");
    byte[] binary = RandomBytes(93);
    binary[^1] = 0;
    binary[^2] = 0;
    await File.WriteAllBytesAsync(binaryPath, binary);
    await File.WriteAllBytesAsync(emptyPath, Array.Empty<byte>());
    byte[] large = RandomBytes(16 * 4096 + 37);
    Array.Clear(large, large.Length - 64, 64);
    await File.WriteAllBytesAsync(largePath, large);

    int fileChecks = 0;
    int index = 0;
    foreach (CipherMode mode in modes)
    foreach (PaddingMode padding in paddings)
    {
        int blockSize = sizes[index % sizes.Length];
        int keySize = sizes[(index / sizes.Length) % sizes.Length];
        byte modulus = moduli[(index / 2) % moduli.Length];
        var cipher = new Rijndael(blockSize, modulus);
        var ctx = MakeContext(cipher, RandomBytes(keySize), mode, padding);
        foreach (string path in new[] { textPath, binaryPath, emptyPath })
        {
            await CheckFileAsync(ctx, padding, path, root, $"{mode}_{padding}");
            fileChecks++;
        }
        Console.WriteLine($"Файлы: {mode,-11} {padding,-9} | блок {blockSize * 8}, ключ {keySize * 8}, модуль 0x{(0x100 | modulus):X3} — OK");
        index++;
    }

    foreach (CipherMode mode in modes)
    foreach (PaddingMode padding in new[] { PaddingMode.PKCS7, PaddingMode.Zeros })
    {
        var ctx = MakeContext(new Rijndael(16, 0x1D), RandomBytes(32), mode, padding);
        await CheckFileAsync(ctx, padding, largePath, root, $"large_{mode}_{padding}");
        fileChecks++;
    }
    
    for (int i = 0; i < paths.Length; i++)
    {
        string path = Path.GetFullPath(paths[i]);
        if (!File.Exists(path)) throw new FileNotFoundException("Файл не найден.", path);
        CipherMode mode = modes[i % modes.Length];
        PaddingMode padding = paddings[i % paddings.Length];
        var ctx = MakeContext(new Rijndael(sizes[i % sizes.Length], moduli[i % moduli.Length]),
            RandomBytes(sizes[(i + 1) % sizes.Length]), mode, padding);
        await CheckFileAsync(ctx, padding, path, root, $"external_{i}_{mode}_{padding}");
        Console.WriteLine($"Дополнительный файл: {path} — OK ({mode}, {padding})");
        fileChecks++;
    }
    Console.WriteLine($"Проверки файлов: {fileChecks}");
    Console.WriteLine($"Результаты сохранены в {root}");
}

async Task CheckFileAsync(CipherContext ctx, PaddingMode padding, string path, string root, string tag)
{
    string prefix = Path.Combine(root, tag + "_" + Path.GetFileName(path));
    string encrypted = prefix + ".enc";
    string decrypted = prefix + ".dec";
    long length = new FileInfo(path).Length;
    await ctx.EncryptFileAsync(path, encrypted);
    if (padding == PaddingMode.Zeros)
        await ctx.DecryptFileAsync(encrypted, decrypted, length);
    else
        await ctx.DecryptFileAsync(encrypted, decrypted);
    Require(FilesEqual(path, decrypted), $"Содержимое файла {tag}/{path}");
}

CipherContext MakeContext(ISymmetricCipher cipher, byte[] key, CipherMode mode, PaddingMode padding)
{
    byte[]? iv = mode == CipherMode.ECB ? null : RandomBytes(cipher.BlockSize);
    if (mode == CipherMode.RandomDelta)
    {
        byte[] delta = RandomBytes(cipher.BlockSize);
        delta[^1] |= 1;
        return new CipherContext(cipher, key, mode, padding, iv, delta);
    }
    return new CipherContext(cipher, key, mode, padding, iv);
}

byte[] RandomBytes(int length)
{
    byte[] bytes = new byte[length];
    random.NextBytes(bytes);
    return bytes;
}

static bool FilesEqual(string first, string second)
{
    using var a = File.OpenRead(first);
    using var b = File.OpenRead(second);
    if (a.Length != b.Length) return false;
    byte[] left = new byte[65536];
    byte[] right = new byte[65536];
    while (true)
    {
        int n = a.ReadAtLeast(left, left.Length, false);
        int m = b.ReadAtLeast(right, right.Length, false);
        if (n != m || !left.AsSpan(0, n).SequenceEqual(right.AsSpan(0, m))) return false;
        if (n == 0) return true;
    }
}

static void Require(bool condition, string name)
{
    if (!condition) throw new Exception($"FAIL: {name}");
}

static void Expect<T>(Action action) where T : Exception
{
    try { action(); }
    catch (T ex) { Console.WriteLine($"Перехвачено: {ex.Message}"); return; }
    throw new Exception($"Ожидалось исключение {typeof(T).Name}.");
}