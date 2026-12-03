using System.Numerics;

namespace CryptoLab.NumberTheory;

public sealed partial class NumberTheoryService
{
    public BigInteger Lcm(BigInteger a, BigInteger b)
    {
        if (a.IsZero || b.IsZero)
            return BigInteger.Zero;
        return BigInteger.Abs(a / Gcd(a, b) * b);
    }

    public List<(BigInteger Prime, int Power)> Factorize(BigInteger n)
    {
        if (n < 1)
            throw new ArgumentOutOfRangeException(nameof(n), "Требуется n >= 1.");

        var result = new List<(BigInteger, int)>();

        int twos = 0;
        while (n.IsEven)
        {
            n >>= 1;
            twos++;
        }
        if (twos > 0)
            result.Add((2, twos));

        for (BigInteger d = 3; d * d <= n; d += 2)
        {
            int power = 0;
            while ((n % d).IsZero)
            {
                n /= d;
                power++;
            }
            if (power > 0)
                result.Add((d, power));
        }

        if (n > 1)
            result.Add((n, 1));

        return result;
    }
}