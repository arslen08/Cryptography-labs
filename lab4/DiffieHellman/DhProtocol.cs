using System.IO.Pipes;
using System.Numerics;

namespace CryptoLab.DiffieHellman;

public static class DhProtocol
{
    private const string PipeName = "lab4_diffie_hellman";

    public static void RunAlice(CipherAlgorithm algorithm)
    {
        DhParticipant alice = new();

        using NamedPipeServerStream pipe = new(
            PipeName,
            PipeDirection.InOut,
            1,
            PipeTransmissionMode.Byte
        );

        Console.WriteLine("=== ALICE ===");
        Console.WriteLine($"PID: {Environment.ProcessId}");
        Console.WriteLine($"Алгоритм: {algorithm}");
        Console.WriteLine("Ожидание подключения Боба...");

        pipe.WaitForConnection();

        Console.WriteLine("Боб подключился.");

        pipe.WriteByte((byte)algorithm);

        SendPublicKey(pipe, alice.PublicKey);

        Console.WriteLine("Открытый ключ A отправлен.");

        BigInteger bobPublicKey = ReceivePublicKey(pipe);

        Console.WriteLine("Открытый ключ B получен.");

        BigInteger sharedSecret =
            alice.ComputeSharedSecret(bobPublicKey);

        byte[] key = KeyDerivation.Derive(
            sharedSecret,
            algorithm
        );

        PrintResult(
            alice.PublicKey,
            bobPublicKey,
            sharedSecret,
            key
        );
    }

    public static void RunBob()
    {
        DhParticipant bob = new();

        using NamedPipeClientStream pipe = new(
            ".",
            PipeName,
            PipeDirection.InOut
        );

        Console.WriteLine("=== BOB ===");
        Console.WriteLine($"PID: {Environment.ProcessId}");
        Console.WriteLine("Подключение к Алисе...");

        pipe.Connect(30_000);

        Console.WriteLine("Подключение установлено.");

        int algorithmId = pipe.ReadByte();

        if (algorithmId < 1 || algorithmId > 4)
        {
            throw new InvalidDataException(
                "Неизвестный алгоритм."
            );
        }

        CipherAlgorithm algorithm =
            (CipherAlgorithm)algorithmId;

        Console.WriteLine($"Алгоритм: {algorithm}");

        BigInteger alicePublicKey = ReceivePublicKey(pipe);

        Console.WriteLine("Открытый ключ A получен.");

        BigInteger sharedSecret =
            bob.ComputeSharedSecret(alicePublicKey);

        SendPublicKey(pipe, bob.PublicKey);

        Console.WriteLine("Открытый ключ B отправлен.");

        byte[] key = KeyDerivation.Derive(
            sharedSecret,
            algorithm
        );

        PrintResult(
            bob.PublicKey,
            alicePublicKey,
            sharedSecret,
            key
        );
    }

    private static void SendPublicKey(
        Stream stream,
        BigInteger publicKey)
    {
        byte[] bytes = DhParameters.Encode(publicKey);

        stream.Write(bytes, 0, bytes.Length);
        stream.Flush();
    }

    private static BigInteger ReceivePublicKey(
        Stream stream)
    {
        byte[] bytes =
            new byte[DhParameters.ByteLength];

        stream.ReadExactly(bytes);

        return new BigInteger(
            bytes,
            isUnsigned: true,
            isBigEndian: true
        );
    }

    private static void PrintResult(
        BigInteger publicKey,
        BigInteger otherPublicKey,
        BigInteger sharedSecret,
        byte[] key)
    {
        Console.WriteLine();

        Console.WriteLine(
            $"Свой открытый ключ:\n{publicKey}"
        );

        Console.WriteLine(
            $"Полученный открытый ключ:\n{otherPublicKey}"
        );

        Console.WriteLine(
            $"Общий секрет:\n{sharedSecret}"
        );

        Console.WriteLine();

        Console.WriteLine(
            $"Размер симметричного ключа: " +
            $"{key.Length * 8} бит"
        );

        Console.WriteLine(
            $"Симметричный ключ: {Convert.ToHexString(key)}"
        );
    }
}