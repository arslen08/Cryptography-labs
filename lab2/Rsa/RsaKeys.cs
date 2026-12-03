using System.Numerics;

namespace CryptoLab.Rsa;

public sealed record RsaPublicKey(BigInteger E, BigInteger N);

public sealed record RsaPrivateKey(BigInteger D, BigInteger N);