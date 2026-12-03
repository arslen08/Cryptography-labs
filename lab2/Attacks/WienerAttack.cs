using System.Numerics;
using CryptoLab.NumberTheory;
using CryptoLab.Rsa;

namespace CryptoLab.Attacks;

public sealed record WienerAttackResult(
    bool Success,
    BigInteger D,
    BigInteger Phi,
    IReadOnlyList<Fraction> Convergents);

public sealed class WienerAttackService
{
    public WienerAttackResult Attack(RsaPublicKey key) => Attack(key.E, key.N);

    public WienerAttackResult Attack(BigInteger e, BigInteger n)
    {
        var convergents = new List<Fraction>();

        foreach (Fraction fraction in ContinuedFraction.Convergents(e, n))
        {
            convergents.Add(fraction);

            BigInteger k = fraction.Numerator;
            BigInteger d = fraction.Denominator;
            if (k.IsZero || d.IsZero)
                continue;

            BigInteger edMinus1 = e * d - 1;
            if (!(edMinus1 % k).IsZero)
                continue;

            BigInteger phi = edMinus1 / k;
            if (IsValidPhi(phi, n))
                return new WienerAttackResult(true, d, phi, convergents);
        }

        return new WienerAttackResult(false, BigInteger.Zero, BigInteger.Zero, convergents);
    }

    private static bool IsValidPhi(BigInteger phi, BigInteger n)
    {
        if (phi.Sign <= 0 || phi >= n)
            return false;

        BigInteger s = n - phi + 1;                 
        BigInteger discriminant = s * s - 4 * n;    
        if (discriminant.Sign < 0)
            return false;

        BigInteger root = BigMath.ISqrt(discriminant);
        if (root * root != discriminant)
            return false;

        BigInteger sum = s + root;
        if (!sum.IsEven)
            return false;

        BigInteger p = sum >> 1;
        BigInteger q = (s - root) >> 1;
        return q > 1 && p * q == n;
    }
}