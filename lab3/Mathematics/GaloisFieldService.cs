using System;
using System.Collections.Generic;
using System.Numerics;

namespace CryptoLab.Mathematics;

public sealed class GaloisFieldService : IGaloisFieldService
{
    public byte Add(byte a, byte b)
    {
        return (byte)(a ^ b);
    }

    public byte Multiply(byte a, byte b, byte modulus)
    {
        ValidateModulus(modulus);

        return MultiplyCore(a, b, modulus);
    }

    public byte Inverse(byte element, byte modulus)
    {
        ValidateModulus(modulus);

        if (element == 0)
        {
            throw new DivideByZeroException(
                "Нулевой элемент не имеет обратного.");
        }

        byte result = 1;
        byte current = element;
        int exponent = 254;

        while (exponent != 0)
        {
            if ((exponent & 1) != 0)
            {
                result = MultiplyCore(
                    result, current, modulus);
            }

            current = MultiplyCore(
                current, current, modulus);

            exponent >>= 1;
        }

        return result;
    }

    public bool IsIrreducible(byte modulus)
    {
        int polynomial = 0x100 | modulus;

        for (int divisor = 2; divisor < 32; divisor++)
        {
            var (_, remainder) = Divide(
                polynomial, divisor);

            if (remainder.IsZero)
            {
                return false;
            }
        }

        return true;
    }

    public IReadOnlyList<byte> GetIrreduciblePolynomials()
    {
        List<byte> result = new();

        for (int i = 0; i <= byte.MaxValue; i++)
        {
            if (IsIrreducible((byte)i))
            {
                result.Add((byte)i);
            }
        }

        return result.AsReadOnly();
    }

    public IReadOnlyList<BigInteger> Factorize(
        BigInteger polynomial)
    {
        if (polynomial <= BigInteger.Zero)
        {
            throw new ArgumentOutOfRangeException(
                nameof(polynomial),
                "Полином должен быть положительным числом.");
        }

        List<BigInteger> factors = new();

        BigInteger divisor = 2;

        while (Degree(divisor) <= Degree(polynomial) / 2)
        {
            var (quotient, remainder) = Divide(
                polynomial, divisor);

            if (remainder.IsZero)
            {
                factors.Add(divisor);
                polynomial = quotient;
            }
            else
            {
                divisor++;
            }
        }

        if (polynomial > BigInteger.One)
        {
            factors.Add(polynomial);
        }

        return factors.AsReadOnly();
    }

    private static byte MultiplyCore(
        byte a, byte b, byte modulus)
    {
        int left = a;
        int right = b;
        int result = 0;

        while (right != 0)
        {
            if ((right & 1) != 0)
            {
                result ^= left;
            }

            bool overflow = (left & 0x80) != 0;

            left = (left << 1) & 0xFF;

            if (overflow)
            {
                left ^= modulus;
            }

            right >>= 1;
        }

        return (byte)result;
    }

    private static (
        BigInteger Quotient,
        BigInteger Remainder
    ) Divide(
        BigInteger dividend,
        BigInteger divisor)
    {
        if (divisor.IsZero)
        {
            throw new DivideByZeroException(
                "Деление на нулевой полином.");
        }

        BigInteger quotient = BigInteger.Zero;
        BigInteger remainder = dividend;

        int divisorDegree = Degree(divisor);

        while (!remainder.IsZero &&
               Degree(remainder) >= divisorDegree)
        {
            int shift = Degree(remainder) - divisorDegree;

            quotient ^= BigInteger.One << shift;

            remainder ^= divisor << shift;
        }

        return (quotient, remainder);
    }

    private static int Degree(BigInteger polynomial)
    {
        return checked((int)(polynomial.GetBitLength() - 1));
    }

    private void ValidateModulus(byte modulus)
    {
        if (!IsIrreducible(modulus))
        {
            throw new ArgumentException(
                $"Полином 0x{(0x100 | modulus):X3} приводим.",
                nameof(modulus));
        }
    }
}