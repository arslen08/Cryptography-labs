using System.Numerics;
using System.Security.Cryptography;

namespace CryptoLab.Common;

public static class RandomBigInteger
{
    public static BigInteger NextBits(int bitLength)
    {
        if (bitLength < 2)
            throw new ArgumentOutOfRangeException(nameof(bitLength), "Минимум 2 бита.");

        int byteCount = (bitLength + 7) / 8;
        var bytes = new byte[byteCount + 1];           
        RandomNumberGenerator.Fill(bytes.AsSpan(0, byteCount));

        int extraBits = byteCount * 8 - bitLength;
        bytes[byteCount - 1] &= (byte)(0xFF >> extraBits);         
        bytes[byteCount - 1] |= (byte)(1 << ((bitLength - 1) % 8)); 

        return new BigInteger(bytes);                  
    }

    public static BigInteger NextInRange(BigInteger min, BigInteger max)
    {
        if (min > max)
            throw new ArgumentException("min must be <= max.");

        BigInteger range = max - min + 1;
        byte[] rangeBytes = range.ToByteArray(isUnsigned: true);   
        int byteCount = rangeBytes.Length;

        int mask = rangeBytes[^1];
        mask |= mask >> 1;
        mask |= mask >> 2;
        mask |= mask >> 4;

        var bytes = new byte[byteCount + 1];
        while (true)
        {
            RandomNumberGenerator.Fill(bytes.AsSpan(0, byteCount));
            bytes[byteCount - 1] &= (byte)mask;
            var candidate = new BigInteger(bytes);
            if (candidate < range)
                return min + candidate;
        }
    }
}