using CryptoLab.Mathematics;

namespace CryptoLab.PrimitiveRoots;

public class PrimitiveRootService
{
    public bool Exists(int n)
    {
        if (n < 2)
            throw new ArgumentOutOfRangeException(nameof(n));

        if (n == 2 || n == 4)
            return true;

        if (n % 2 == 0)
            n /= 2;

        if (n % 2 == 0)
            return false;

        return NumberTheory.PrimeDivisors(n).Count == 1;
    }

    public int Count(int n)
    {
        if (!Exists(n))
            return 0;

        return NumberTheory.EulerPhi(
            NumberTheory.EulerPhi(n)
        );
    }

    public int FindFirst(int n)
    {
        if (!Exists(n))
            return -1;

        int phi = NumberTheory.EulerPhi(n);

        List<int> divisors =
            NumberTheory.PrimeDivisors(phi);

        return FindGenerator(n, phi, divisors);
    }

    private static int FindGenerator(
        int n,
        int phi,
        List<int> divisors)
    {
        for (int g = 1; g < n; g++)
        {
            if (NumberTheory.Gcd(g, n) != 1)
                continue;

            if (NumberTheory.PowMod(g, phi, n) != 1)
                continue;

            bool isPrimitive = true;

            foreach (int q in divisors)
            {
                if (NumberTheory.PowMod(g, phi / q, n) == 1)
                {
                    isPrimitive = false;
                    break;
                }
            }

            if (isPrimitive)
                return g;
        }

        throw new InvalidOperationException(
            "Первообразный корень не найден.");
    }

    public IEnumerable<int> FindAll(int n)
    {
        if (!Exists(n))
            yield break;

        int phi = NumberTheory.EulerPhi(n);

        List<int> divisors =
            NumberTheory.PrimeDivisors(phi);

        int g = FindGenerator(n, phi, divisors);

        bool[] excluded = new bool[phi];

        foreach (int q in divisors)
        {
            for (long i = 0; i < phi; i += q)
                excluded[(int)i] = true;
        }

        long power = 1;

        for (int i = 0; i < phi; i++)
        {
            if (!excluded[i])
                yield return (int)power;

            power = power * g % n;
        }
    }
}