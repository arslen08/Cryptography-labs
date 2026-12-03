using System.Numerics;
using CryptoLab.Common;
using CryptoLab.NumberTheory;

namespace CryptoLab.Primality;

public abstract class PrimalityTestBase : IPrimalityTest
{
    protected NumberTheoryService NumberTheory { get; }

    protected PrimalityTestBase(NumberTheoryService numberTheory)
    {
        NumberTheory = numberTheory ?? throw new ArgumentNullException(nameof(numberTheory));
    }

    protected abstract double ErrorPerIteration { get; }

    protected abstract bool RunIteration(BigInteger n, BigInteger witness);

    protected virtual BigInteger PickWitness(BigInteger n) => RandomBigInteger.NextInRange(2, n - 2);

    public bool IsProbablyPrime(BigInteger n, double minProbability)
    {
        ValidateProbability(minProbability);

        if (n < 2) return false;
        if (n == 2 || n == 3) return true;
        if (n.IsEven) return false;

        int rounds = CalculateRounds(minProbability);
        for (int i = 0; i < rounds; i++)
        {
            BigInteger witness = PickWitness(n);
            if (!RunIteration(n, witness))
                return false;
        }
        return true;
    }

    private static void ValidateProbability(double p)
    {
        if (double.IsNaN(p) || p < 0.5 || p >= 1.0)
            throw new ArgumentOutOfRangeException(nameof(p), "Вероятность простоты должна быть в диапазоне [0.5; 1).");
    }

    private int CalculateRounds(double minProbability)
    {
        double allowedError = 1.0 - minProbability;
        double error = 1.0;
        int rounds = 0;
        while (error > allowedError)
        {
            error *= ErrorPerIteration;
            rounds++;
        }
        return rounds;
    }
}