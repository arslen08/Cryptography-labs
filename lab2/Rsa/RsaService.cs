using System.Numerics;
using CryptoLab.NumberTheory;
using CryptoLab.Primality;

namespace CryptoLab.Rsa;

public sealed class RsaService
{
    public enum PrimalityTestType
    {
        Fermat,
        SolovayStrassen,
        MillerRabin
    }

    private readonly NumberTheoryService _numberTheory = new();
    private readonly KeyGenerator _keyGenerator;

    public RsaPublicKey? PublicKey { get; private set; }
    public RsaPrivateKey? PrivateKey { get; private set; }

    public RsaService(PrimalityTestType testType, double minProbability, int bitLength)
    {
        _keyGenerator = new KeyGenerator(testType, minProbability, bitLength);
    }

    public void GenerateNewKeyPair()
    {
        var (publicKey, privateKey) = _keyGenerator.Generate();
        PublicKey = publicKey;
        PrivateKey = privateKey;
    }

    public BigInteger Encrypt(BigInteger message)
    {
        RsaPublicKey key = PublicKey ?? throw NoKeys();
        if (message.Sign < 0 || message >= key.N)
            throw new ArgumentOutOfRangeException(nameof(message), "Требуется 0 <= m < n.");

        return _numberTheory.ModPow(message, key.E, key.N);
    }

    public BigInteger Decrypt(BigInteger cipher)
    {
        RsaPrivateKey key = PrivateKey ?? throw NoKeys();
        if (cipher.Sign < 0 || cipher >= key.N)
            throw new ArgumentOutOfRangeException(nameof(cipher), "Требуется 0 <= c < n.");

        return _numberTheory.ModPow(cipher, key.D, key.N);
    }


    public byte[] Encrypt(byte[] data)
    {
        RsaPublicKey key = PublicKey ?? throw NoKeys();
        int plainBlock = PlainBlockSize(key.N);
        int cipherBlock = CipherBlockSize(key.N);

        byte[] framed = new byte[8 + data.Length];
        BitConverter.TryWriteBytes(framed.AsSpan(0, 8), (long)data.Length);
        data.CopyTo(framed, 8);

        int blocks = (framed.Length + plainBlock - 1) / plainBlock;
        byte[] result = new byte[blocks * cipherBlock];

        for (int i = 0; i < blocks; i++)
        {
            int offset = i * plainBlock;
            int len = Math.Min(plainBlock, framed.Length - offset);
            var chunk = new byte[plainBlock];                       
            Array.Copy(framed, offset, chunk, 0, len);

            BigInteger m = new(chunk, isUnsigned: true, isBigEndian: true);
            WriteFixed(Encrypt(m), result.AsSpan(i * cipherBlock, cipherBlock));
        }
        return result;
    }

    public byte[] Decrypt(byte[] cipher)
    {
        RsaPrivateKey key = PrivateKey ?? throw NoKeys();
        int plainBlock = PlainBlockSize(key.N);
        int cipherBlock = CipherBlockSize(key.N);

        if (cipher.Length == 0 || cipher.Length % cipherBlock != 0)
            throw new ArgumentException("Длина шифртекста не кратна размеру блока.", nameof(cipher));

        int blocks = cipher.Length / cipherBlock;
        byte[] framed = new byte[blocks * plainBlock];

        for (int i = 0; i < blocks; i++)
        {
            var c = new BigInteger(cipher.AsSpan(i * cipherBlock, cipherBlock), isUnsigned: true, isBigEndian: true);
            WriteFixed(Decrypt(c), framed.AsSpan(i * plainBlock, plainBlock));
        }

        long length = BitConverter.ToInt64(framed, 0);
        if (length < 0 || length > framed.Length - 8)
            throw new InvalidOperationException("Повреждённые данные: неверная длина сообщения.");

        return framed.AsSpan(8, (int)length).ToArray();
    }

    private static int PlainBlockSize(BigInteger n) => (int)((n.GetBitLength() - 1) / 8);
    private static int CipherBlockSize(BigInteger n) => (int)((n.GetBitLength() + 7) / 8);

    private static void WriteFixed(BigInteger value, Span<byte> destination)
    {
        destination.Clear();
        byte[] bytes = value.ToByteArray(isUnsigned: true, isBigEndian: true);
        if (value.IsZero)
            return;
        bytes.CopyTo(destination[(destination.Length - bytes.Length)..]);
    }

    private static InvalidOperationException NoKeys() =>
        new("Ключи не сгенерированы: вызовите GenerateNewKeyPair().");


    private sealed class KeyGenerator
    {
        private static readonly BigInteger DefaultE = 65537;

        private readonly NumberTheoryService _numberTheory = new();
        private readonly IPrimalityTest _test;
        private readonly double _minProbability;
        private readonly int _bitLength;

        public KeyGenerator(PrimalityTestType testType, double minProbability, int bitLength)
        {
            if (minProbability < 0.5 || minProbability >= 1.0)
                throw new ArgumentOutOfRangeException(nameof(minProbability), "Требуется [0.5; 1).");
            if (bitLength < 16)
                throw new ArgumentOutOfRangeException(nameof(bitLength), "Минимальная битовая длина — 16.");

            _minProbability = minProbability;
            _bitLength = bitLength;
            _test = testType switch
            {
                PrimalityTestType.Fermat => new FermatTest(_numberTheory),
                PrimalityTestType.SolovayStrassen => new SolovayStrassenTest(_numberTheory),
                PrimalityTestType.MillerRabin => new MillerRabinTest(_numberTheory),
                _ => throw new ArgumentOutOfRangeException(nameof(testType))
            };
        }

        public (RsaPublicKey, RsaPrivateKey) Generate()
        {
            while (true)
            {
                BigInteger p = PrimeGenerator.Generate(_bitLength, _test, _minProbability);
                BigInteger q = PrimeGenerator.Generate(_bitLength, _test, _minProbability);
                if (p == q)
                    continue;

                BigInteger n = p * q;

                if (!IsFermatSafe(p, q, n))
                    continue;

                BigInteger phi = (p - 1) * (q - 1);
                BigInteger e = DefaultE;
                if (e >= phi || !_numberTheory.Gcd(e, phi).IsOne)
                    continue;

                BigInteger d = _numberTheory.ModInverse(e, phi);

                if (!IsWienerSafe(d, n))
                    continue;

                return (new RsaPublicKey(e, n), new RsaPrivateKey(d, n));
            }
        }

        private static bool IsFermatSafe(BigInteger p, BigInteger q, BigInteger n) =>
            BigInteger.Abs(p - q) > 2 * BigMath.IRoot4(n);

        private static bool IsWienerSafe(BigInteger d, BigInteger n) =>
            3 * d > BigMath.IRoot4(n);
    }
}