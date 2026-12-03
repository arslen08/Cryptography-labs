using System.Numerics;

namespace CryptoLab.NumberTheory;

public sealed partial class NumberTheoryService
{
    public int Jacobi(BigInteger a, BigInteger n)
    {
        if (n.Sign <= 0 || n.IsEven)
            throw new ArgumentException("Символ Якоби определён для нечётного n > 0.", nameof(n));

        a = BigMath.Mod(a, n);
        int result = 1;

        while (!a.IsZero)
        {
            while (a.IsEven)
            {
                a >>= 1;
                int r = (int)(n % 8);
                if (r == 3 || r == 5)
                    result = -result;
            }

            (a, n) = (n, a);
            if ((int)(a % 4) == 3 && (int)(n % 4) == 3)
                result = -result;

            a %= n;
        }

        return n.IsOne ? result : 0;
    }

    public int Legendre(BigInteger a, BigInteger p)
    {
        if (p < 3 || p.IsEven)
            throw new ArgumentException("Символ Лежандра определён для нечётного простого p.", nameof(p));

        a = BigMath.Mod(a, p);
        if (a.IsZero)
            return 0;

        BigInteger r = ModPow(a, (p - 1) >> 1, p);
        if (r.IsOne)
            return 1;
        if (r == p - 1)
            return -1;

        throw new ArgumentException("p не является простым: критерий Эйлера не выполнился.", nameof(p));
    }
}