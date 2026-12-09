using System.Collections.Generic;
using System.Numerics;

namespace CryptoLab.Mathematics;

public interface IGaloisFieldService
{
    byte Add(byte a, byte b);

    byte Multiply(byte a, byte b, byte modulus);

    byte Inverse(byte element, byte modulus);

    bool IsIrreducible(byte modulus);

    IReadOnlyList<byte> GetIrreduciblePolynomials();

    IReadOnlyList<BigInteger> Factorize(BigInteger polynomial);
}