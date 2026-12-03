using System.Numerics;
using CryptoLab.NumberTheory;

namespace CryptoLab.Primality;

public sealed class FermatTest : PrimalityTestBase
{
    public FermatTest(NumberTheoryService numberTheory) : base(numberTheory)
    {
    }

    protected override double ErrorPerIteration => 0.5;

    protected override bool RunIteration(BigInteger n, BigInteger witness)
    {
        return NumberTheory.ModPow(witness, n - 1, n).IsOne;
    }
}