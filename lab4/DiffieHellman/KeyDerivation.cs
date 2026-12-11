using System.Numerics;

namespace CryptoLab.DiffieHellman;

public enum CipherAlgorithm : byte
{
    Des = 1,
    Rijndael128 = 2,
    Rijndael192 = 3,
    Rijndael256 = 4
}

public static class KeyDerivation
{
    public static byte[] Derive(
        BigInteger sharedSecret,
        CipherAlgorithm algorithm)
    {
        if (sharedSecret <= 0 || sharedSecret >= DhParameters.P)
            throw new ArgumentOutOfRangeException(nameof(sharedSecret));

        int keyLength = algorithm switch
        {
            CipherAlgorithm.Des => 8,
            CipherAlgorithm.Rijndael128 => 16,
            CipherAlgorithm.Rijndael192 => 24,
            CipherAlgorithm.Rijndael256 => 32,
            _ => throw new ArgumentOutOfRangeException(nameof(algorithm))
        };

        BigInteger modulus = BigInteger.One << (keyLength * 8);
        BigInteger keyValue = sharedSecret % modulus;

        byte[] key = keyValue.ToByteArray(
            isUnsigned: true,
            isBigEndian: false
        );

        Array.Resize(ref key, keyLength);

        if (algorithm == CipherAlgorithm.Des)
            SetDesParity(key);

        return key;
    }

    private static void SetDesParity(byte[] key)
    {
        for (int i = 0; i < key.Length; i++)
        {
            byte value = (byte)(key[i] & 0xFE);
            int ones = 0;

            for (int bit = 1; bit < 8; bit++)
                ones += (value >> bit) & 1;

            if (ones % 2 == 0)
                value |= 1;

            key[i] = value;
        }
    }
}