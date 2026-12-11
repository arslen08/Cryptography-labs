using System.Numerics;

namespace CryptoLab.Mathematics;

public static class NumberTheory
{
    public static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int remainder = a % b;
            a = b;
            b = remainder;
        }

        return a;
    }

    public static List<int> PrimeDivisors(int n)
    {
        if (n < 1)
            throw new ArgumentOutOfRangeException(nameof(n));

        List<int> divisors = new();

        for (int p = 2; p <= n / p; p++)
        {
            if (n % p != 0)
                continue;

            divisors.Add(p);

            while (n % p == 0)
                n /= p;
        }

        if (n > 1)
            divisors.Add(n);

        return divisors;
    }

    public static int EulerPhi(int n)
    {
        if (n < 1)
            throw new ArgumentOutOfRangeException(nameof(n));

        int result = n;

        foreach (int p in PrimeDivisors(n))
        {
            result -= result / p;
        }

        return result;
    }

    public static int PowMod(int value, int exponent, int modulus)
    {
        if (modulus < 2)
            throw new ArgumentOutOfRangeException(nameof(modulus));

        if (exponent < 0)
            throw new ArgumentOutOfRangeException(nameof(exponent));

        long result = 1;
        long current = ((long)value % modulus + modulus) % modulus;

        while (exponent > 0)
        {
            if ((exponent & 1) == 1)
                result = result * current % modulus;

            current = current * current % modulus;
            exponent >>= 1;
        }

        return (int)result;
    }

    public static BigInteger PowMod(
        BigInteger value,
        BigInteger exponent,
        BigInteger modulus)
    {
        if (modulus < 2)
            throw new ArgumentOutOfRangeException(nameof(modulus));

        if (exponent < 0)
            throw new ArgumentOutOfRangeException(nameof(exponent));

        BigInteger result = BigInteger.One;
        value = ((value % modulus) + modulus) % modulus;

        while (exponent > 0)
        {
            if (!exponent.IsEven)
                result = result * value % modulus;

            value = value * value % modulus;
            exponent >>= 1;
        }

        return result;
    }
}