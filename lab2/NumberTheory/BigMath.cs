using System.Numerics;

namespace CryptoLab.NumberTheory;

public static class BigMath
{
    public const double Pi = 3.14159265358979323846;
    private const double TwoPi = 2 * Pi;

    public static BigInteger Mod(BigInteger a, BigInteger m)
    {
        BigInteger r = a % m;
        return r.Sign < 0 ? r + m : r;
    }

    public static BigInteger ISqrt(BigInteger n)
    {
        if (n.Sign < 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Корень из отрицательного числа.");
        if (n < 2)
            return n;

        BigInteger x = BigInteger.One << (int)((n.GetBitLength() + 1) / 2);
        while (true)
        {
            BigInteger y = (x + n / x) >> 1;
            if (y >= x)
                return x;
            x = y;
        }
    }

    public static BigInteger IRoot4(BigInteger n) => ISqrt(ISqrt(n));

    public static bool IsPerfectSquare(BigInteger n)
    {
        if (n.Sign < 0)
            return false;
        BigInteger r = ISqrt(n);
        return r * r == n;
    }

    public static double Cos(double x)
    {
        x -= TwoPi * (long)(x / TwoPi);
        if (x < 0) x += TwoPi;
        if (x > Pi) x -= TwoPi;

        double x2 = x * x;
        double term = 1.0;
        double sum = 1.0;
        for (int k = 1; k <= 30; k++)
        {
            term *= -x2 / ((2.0 * k - 1) * (2.0 * k));
            sum += term;
            if (term < 1e-17 && term > -1e-17)
                break;
        }
        return sum;
    }
}