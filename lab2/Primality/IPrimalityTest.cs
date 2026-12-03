using System.Numerics;

namespace CryptoLab.Primality;

public interface IPrimalityTest
{
    bool IsProbablyPrime(BigInteger n, double minProbability);
}