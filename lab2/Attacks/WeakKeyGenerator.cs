using System.Numerics;
using CryptoLab.Common;
using CryptoLab.NumberTheory;
using CryptoLab.Primality;
using CryptoLab.Rsa;

namespace CryptoLab.Attacks;

public sealed record WeakRsaKey(
    RsaPublicKey PublicKey,
    RsaPrivateKey PrivateKey,
    BigInteger P,
    BigInteger Q,
    BigInteger Phi);

public sealed class WeakKeyGenerator
{
    private readonly NumberTheoryService _numberTheory;
    private readonly IPrimalityTest _test;
    private readonly double _minProbability;

    public WeakKeyGenerator(NumberTheoryService numberTheory, IPrimalityTest test, double minProbability = 0.999)
    {
        _numberTheory = numberTheory;
        _test = test;
        _minProbability = minProbability;
    }

    public WeakRsaKey Generate(int primeBitLength)
    {
        while (true)
        {
            BigInteger p = PrimeGenerator.Generate(primeBitLength, _test, _minProbability);
            BigInteger q = PrimeGenerator.Generate(primeBitLength, _test, _minProbability);
            if (p == q)
                continue;

            BigInteger n = p * q;
            BigInteger phi = (p - 1) * (q - 1);

            BigInteger bound = BigMath.IRoot4(n) / 3;
            if (bound < 8)
                continue;

            BigInteger d = RandomBigInteger.NextInRange(bound >> 1, bound - 1) | BigInteger.One;
            if (d >= bound || !_numberTheory.Gcd(d, phi).IsOne)
                continue;

            BigInteger e = _numberTheory.ModInverse(d, phi);

            return new WeakRsaKey(new RsaPublicKey(e, n), new RsaPrivateKey(d, n), p, q, phi);
        }
    }
}