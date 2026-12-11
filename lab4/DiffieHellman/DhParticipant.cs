using System.Numerics;
using CryptoLab.Mathematics;

namespace CryptoLab.DiffieHellman;

public sealed class DhParticipant
{
    private readonly BigInteger _privateKey;

    public BigInteger PublicKey { get; }

    public DhParticipant()
    {
        _privateKey = GeneratePrivateKey();

        PublicKey = NumberTheory.PowMod(
            DhParameters.G,
            _privateKey,
            DhParameters.P
        );
    }

    private static BigInteger GeneratePrivateKey()
    {
        byte[] buffer = new byte[32];

        using FileStream random =
            File.OpenRead("/dev/urandom");

        BigInteger key;

        do
        {
            random.ReadExactly(buffer);

            key = new BigInteger(
                buffer,
                isUnsigned: true,
                isBigEndian: true
            );

        } while (key < 2 || key >= DhParameters.Q);

        return key;
    }

    public BigInteger ComputeSharedSecret(
        BigInteger otherPublicKey)
    {
        if (otherPublicKey <= 1 ||
            otherPublicKey >= DhParameters.P - 1)
        {
            throw new ArgumentException(
                "Недопустимый открытый ключ."
            );
        }

        if (NumberTheory.PowMod(
                otherPublicKey,
                DhParameters.Q,
                DhParameters.P) != BigInteger.One)
        {
            throw new ArgumentException(
                "Открытый ключ не принадлежит подгруппе."
            );
        }

        return NumberTheory.PowMod(
            otherPublicKey,
            _privateKey,
            DhParameters.P
        );
    }
}