using System.Numerics;

namespace CryptoLab.NumberTheory;

public sealed partial class NumberTheoryService
{
    public static readonly BigInteger FourierMaxN = 1_000_000;

    public BigInteger PhiByDefinition(BigInteger n)
    {
        RequirePositive(n);

        BigInteger count = BigInteger.Zero;
        for (BigInteger k = 1; k <= n; k++)
        {
            if (Gcd(k, n).IsOne)
                count++;
        }
        return count;
    }

    public BigInteger PhiByFactorization(BigInteger n)
    {
        RequirePositive(n);

        BigInteger result = n;
        foreach (var (prime, _) in Factorize(n))
            result -= result / prime;
        return result;
    }

    public BigInteger PhiByFourier(BigInteger n)
    {
        RequirePositive(n);
        if (n > FourierMaxN)
            throw new ArgumentOutOfRangeException(nameof(n),
                $"Вариант через ДПФ ограничен точностью double: n <= {FourierMaxN}.");

        long nl = (long)n;
        double sum = 0.0;
        for (long k = 1; k <= nl; k++)
        {
            double g = (double)Gcd(k, nl);
            sum += g * BigMath.Cos(2.0 * BigMath.Pi * k / nl);
        }

        return new BigInteger((long)(sum + 0.5));
    }

    public BigInteger Carmichael(BigInteger n)
    {
        RequirePositive(n);

        BigInteger result = BigInteger.One;
        foreach (var (prime, power) in Factorize(n))
        {
            BigInteger lambda;
            if (prime == 2)
            {
                lambda = power switch
                {
                    1 => BigInteger.One,
                    2 => new BigInteger(2),
                    _ => BigInteger.One << (power - 2)
                };
            }
            else
            {
                lambda = (prime - 1) * Pow(prime, power - 1);
            }
            result = Lcm(result, lambda);
        }
        return result;
    }

    private static void RequirePositive(BigInteger n)
    {
        if (n.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(n), "Требуется n >= 1.");
    }

    private static BigInteger Pow(BigInteger b, int exponent)
    {
        BigInteger result = BigInteger.One;
        while (exponent > 0)
        {
            if ((exponent & 1) == 1)
                result *= b;
            b *= b;
            exponent >>= 1;
        }
        return result;
    }
}