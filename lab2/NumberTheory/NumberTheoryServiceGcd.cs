using System.Numerics;

namespace CryptoLab.NumberTheory;

public readonly record struct Bezout(BigInteger Gcd, BigInteger X, BigInteger Y);

public sealed partial class NumberTheoryService
{
    public BigInteger Gcd(BigInteger a, BigInteger b)
    {
        a = BigInteger.Abs(a);
        b = BigInteger.Abs(b);
        while (!b.IsZero)
            (a, b) = (b, a % b);
        return a;
    }

    public BigInteger BinaryGcd(BigInteger a, BigInteger b)
    {
        a = BigInteger.Abs(a);
        b = BigInteger.Abs(b);
        if (a.IsZero) return b;
        if (b.IsZero) return a;

        int shift = 0;
        while (a.IsEven && b.IsEven)
        {
            a >>= 1;
            b >>= 1;
            shift++;
        }

        while (a.IsEven) a >>= 1;

        while (!b.IsZero)
        {
            while (b.IsEven) b >>= 1;   
            if (a > b)
                (a, b) = (b, a);
            b -= a;
        }

        return a << shift;
    }

    public Bezout ExtendedGcd(BigInteger a, BigInteger b)
    {
        BigInteger oldR = a, r = b;
        BigInteger oldX = 1, x = 0;
        BigInteger oldY = 0, y = 1;

        while (!r.IsZero)
        {
            BigInteger q = oldR / r;
            (oldR, r) = (r, oldR - q * r);
            (oldX, x) = (x, oldX - q * x);
            (oldY, y) = (y, oldY - q * y);
        }

        if (oldR.Sign < 0)
            return new Bezout(-oldR, -oldX, -oldY);

        return new Bezout(oldR, oldX, oldY);
    }
}