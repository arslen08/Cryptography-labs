using System.Numerics;

namespace CryptoLab.NumberTheory;

public sealed partial class NumberTheoryService
{
    public BigInteger ModPow(BigInteger value, BigInteger exponent, BigInteger modulus)
    {
        if (modulus.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(modulus), "Модуль должен быть > 0.");
        if (modulus.IsOne)
            return BigInteger.Zero;

        if (exponent.Sign < 0)
        {
            value = ModInverse(value, modulus);
            exponent = -exponent;
        }

        BigInteger result = BigInteger.One;
        value = BigMath.Mod(value, modulus);

        while (!exponent.IsZero)
        {
            if (!exponent.IsEven)
                result = result * value % modulus;
            value = value * value % modulus;
            exponent >>= 1;
        }

        return result;
    }

    public BigInteger ModInverse(BigInteger a, BigInteger modulus)
    {
        if (modulus.Sign <= 0)
            throw new ArgumentOutOfRangeException(nameof(modulus), "Модуль должен быть > 0.");

        Bezout b = ExtendedGcd(BigMath.Mod(a, modulus), modulus);
        if (!b.Gcd.IsOne)
            throw new ArgumentException("Обратный элемент не существует: числа не взаимно просты.");

        return BigMath.Mod(b.X, modulus);
    }
}