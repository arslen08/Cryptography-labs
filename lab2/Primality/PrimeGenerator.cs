using System.Numerics;
using CryptoLab.Common;

namespace CryptoLab.Primality;

public static class PrimeGenerator
{
    private static readonly int[] SmallPrimes = { 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47 };

    public static BigInteger Generate(int bitLength, IPrimalityTest test, double minProbability)
    {
        if (bitLength < 16)
            throw new ArgumentOutOfRangeException(nameof(bitLength), "Минимальная битовая длина простого — 16.");

        while (true)
        {
            BigInteger candidate = RandomBigInteger.NextBits(bitLength) | BigInteger.One;

            if (HasSmallFactor(candidate))
                continue;

            if (test.IsProbablyPrime(candidate, minProbability))
                return candidate;
        }
    }

    private static bool HasSmallFactor(BigInteger n)
    {
        foreach (int p in SmallPrimes)
        {
            if ((n % p).IsZero)
                return true;
        }
        return false;
    }
}