using System.Numerics;
using CryptoLab.NumberTheory;

namespace CryptoLab.Primality;

public sealed class MillerRabinTest : PrimalityTestBase
{
    public MillerRabinTest(NumberTheoryService numberTheory) : base(numberTheory)
    {
    }

    protected override double ErrorPerIteration => 0.25;

    protected override bool RunIteration(BigInteger n, BigInteger witness)
    {
        BigInteger d = n - 1;
        int s = 0;
        while (d.IsEven)
        {
            d >>= 1;
            s++;
        }

        BigInteger x = NumberTheory.ModPow(witness, d, n);
        if (x.IsOne || x == n - 1)
            return true;

        for (int r = 1; r < s; r++)
        {
            x = x * x % n;
            if (x == n - 1)
                return true;
            if (x.IsOne)       
                return false;
        }

        return false;
    }
}