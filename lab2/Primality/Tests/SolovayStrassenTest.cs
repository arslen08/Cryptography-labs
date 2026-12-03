using System.Numerics;
using CryptoLab.NumberTheory;

namespace CryptoLab.Primality;

public sealed class SolovayStrassenTest : PrimalityTestBase
{
    public SolovayStrassenTest(NumberTheoryService numberTheory) : base(numberTheory)
    {
    }

    protected override double ErrorPerIteration => 0.5;

    protected override bool RunIteration(BigInteger n, BigInteger witness)
    {
        if (!NumberTheory.Gcd(witness, n).IsOne)
            return false;

        BigInteger jacobi = BigMath.Mod(NumberTheory.Jacobi(witness, n), n);
        BigInteger power = NumberTheory.ModPow(witness, (n - 1) >> 1, n);

        return power == jacobi;
    }
}