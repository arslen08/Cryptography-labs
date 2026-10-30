using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;

namespace CryptoLab
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            string workDir = Path.Combine(Directory.GetCurrentDirectory(), "test");
            if (!Directory.Exists(workDir))
            {
                Console.WriteLine($"Папка test/ не найдена: {workDir}");
                return;
            }

            string[] files = Directory.GetFiles(workDir)
                .Where(f => !f.EndsWith(".enc", StringComparison.OrdinalIgnoreCase)
                         && !f.EndsWith(".dec", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f)
                .ToArray();

            if (files.Length == 0)
            {
                Console.WriteLine("В test/ нет файлов.");
                return;
            }

            Console.WriteLine($"test/: {workDir}");
            foreach (var f in files)
                Console.WriteLine($"  • {Path.GetFileName(f)} ({new FileInfo(f).Length} байт)");
            Console.WriteLine();

            try
            {
                Console.WriteLine("=== Задание 5: DES ===\n");
                await DemoRandomBytesAsync(des: true);
                await DemoFilesAsync(workDir, files, des: true);

                Console.WriteLine("=== Задание 7: DEAL ===\n");
                await DemoRandomBytesAsync(des: false);
                await DemoFilesAsync(workDir, files, des: false);

                Console.WriteLine("=== Готово ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nОШИБКА: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }
        }

        static async Task DemoRandomBytesAsync(bool des)
        {
            Console.WriteLine("1. Псевдослучайные байты\n");

            int keyLen = des ? 8 : 16;
            int blockSize = des ? 8 : 16;
            byte[] key = RandomBytes(keyLen);

            int[] lengths = { 1, 7, 8, 9, 15, 16, 17, 31, 64, 100, 1024 };
            CipherMode[] modes =
            {
                CipherMode.ECB, CipherMode.CBC, CipherMode.PCBC,
                CipherMode.CFB, CipherMode.OFB, CipherMode.CTR, CipherMode.RandomDelta
            };
            PaddingMode[] paddings =
            {
                PaddingMode.PKCS7, PaddingMode.ANSIX923,
                PaddingMode.ISO10126, PaddingMode.Zeros
            };

            foreach (var mode in modes)
            {
                foreach (var padding in paddings)
                {
                    if (!NeedsPadding(mode) && padding != PaddingMode.PKCS7)
                        continue;

                    byte[]? iv = mode == CipherMode.ECB ? null : RandomBytes(blockSize);
                    byte[]? delta = mode == CipherMode.RandomDelta ? RandomBytes(blockSize) : null;

                    foreach (int len in lengths)
                    {
                        byte[] plain = RandomBytes(len);
                        if (padding == PaddingMode.Zeros && plain.Length > 0)
                            plain[^1] = (byte)(1 + plain[^1] % 255);

                        var ctxEnc = MakeContext(des, key, mode, padding, iv, delta);
                        var ctxDec = MakeContext(des, key, mode, padding, iv, delta);

                        ctxEnc.Encrypt(plain, out byte[] cipher);
                        ctxDec.Decrypt(cipher, out byte[] recovered);

                        if (!plain.SequenceEqual(recovered))
                            throw new Exception($"Round-trip fail: {(des ? "DES" : "DEAL")} {mode} {padding} len={len}");

                        byte[]? asyncRecovered = null;
                        await ctxEnc.EncryptAsync(plain, c =>
                        {
                            ctxDec.DecryptAsync(c, r => asyncRecovered = r).GetAwaiter().GetResult();
                        });

                        if (asyncRecovered == null || !plain.SequenceEqual(asyncRecovered))
                            throw new Exception($"Async fail: {(des ? "DES" : "DEAL")} {mode} {padding} len={len}");
                    }

                    Console.WriteLine($"  [OK] {mode,-12} + {padding}");
                }
            }
            Console.WriteLine();
        }

        static async Task DemoFilesAsync(string dir, string[] files, bool des)
        {
            Console.WriteLine("2. Файлы\n");

            int keyLen = des ? 8 : 16;
            int blockSize = des ? 8 : 16;
            byte[] key = des
                ? Encoding.ASCII.GetBytes("DES_KEY!")
                : Encoding.ASCII.GetBytes("DEAL_KEY!!16BYTE");

            CipherMode[] modes =
            {
                CipherMode.ECB, CipherMode.CBC, CipherMode.PCBC,
                CipherMode.CFB, CipherMode.OFB, CipherMode.CTR, CipherMode.RandomDelta
            };
            var padding = PaddingMode.PKCS7;
            string tag = des ? "DES" : "DEAL";

            foreach (string inputPath in files)
            {
                string name = Path.GetFileName(inputPath);
                byte[] original = File.ReadAllBytes(inputPath);
                Console.WriteLine($"  {name} ({original.Length} байт)");

                foreach (var mode in modes)
                {
                    byte[]? iv = mode == CipherMode.ECB ? null : RandomBytes(blockSize);
                    byte[]? delta = mode == CipherMode.RandomDelta ? RandomBytes(blockSize) : null;

                    string encPath = Path.Combine(dir, $"{name}.{tag}.{mode}.enc");
                    string decPath = Path.Combine(dir, $"{name}.{tag}.{mode}.dec");

                    var ctxEnc = MakeContext(des, key, mode, padding, iv, delta);
                    var ctxDec = MakeContext(des, key, mode, padding, iv, delta);

                    var sw = Stopwatch.StartNew();
                    await ctxEnc.EncryptFileAsync(inputPath, encPath);
                    await ctxDec.DecryptFileAsync(encPath, decPath);
                    sw.Stop();

                    if (!original.SequenceEqual(File.ReadAllBytes(decPath)))
                        throw new Exception($"File fail: {name} {tag} {mode}");

                    Console.WriteLine($"    [OK] {mode,-12}  {sw.ElapsedMilliseconds} мс");
                }
                Console.WriteLine();
            }
        }

        static CipherContext MakeContext(bool des, byte[] key, CipherMode mode, PaddingMode padding, byte[]? iv, byte[]? delta)
        {
            ISymmetricCipher cipher = des ? new Des() : new Deal(key.Length);
            if (mode == CipherMode.RandomDelta)
                return new CipherContext(cipher, key, mode, padding, iv,
                    delta ?? throw new InvalidOperationException("RandomDelta дельта не настроена."));
            return new CipherContext(cipher, key, mode, padding, iv);
        }

        static bool NeedsPadding(CipherMode mode) =>
            mode is CipherMode.ECB or CipherMode.CBC or CipherMode.PCBC or CipherMode.RandomDelta;

        static byte[] RandomBytes(int n)
        {
            byte[] b = new byte[n];
            RandomNumberGenerator.Fill(b);
            return b;
        }
    }
}