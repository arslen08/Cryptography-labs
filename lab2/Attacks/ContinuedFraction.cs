using System.Numerics;

namespace CryptoLab.Attacks;

public readonly record struct Fraction(BigInteger Numerator, BigInteger Denominator)
{
    public override string ToString() => $"{Numerator}/{Denominator}";
}

public static class ContinuedFraction
{
    public static IEnumerable<BigInteger> Expand(BigInteger num, BigInteger den)
    {
        while (!den.IsZero)
        {
            BigInteger q = BigInteger.DivRem(num, den, out BigInteger rem);
            yield return q;
            (num, den) = (den, rem);
        }
    }

    public static IEnumerable<Fraction> Convergents(BigInteger num, BigInteger den)
    {
        BigInteger hPrev2 = 0, hPrev1 = 1;  
        BigInteger kPrev2 = 1, kPrev1 = 0;   

        foreach (BigInteger a in Expand(num, den))
        {
            BigInteger h = a * hPrev1 + hPrev2;
            BigInteger k = a * kPrev1 + kPrev2;
            yield return new Fraction(h, k);

            (hPrev2, hPrev1) = (hPrev1, h);
            (kPrev2, kPrev1) = (kPrev1, k);
        }
    }
}