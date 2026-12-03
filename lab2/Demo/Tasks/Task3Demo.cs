using System.Numerics;
using System.Text;
using CryptoLab.Rsa;

namespace CryptoLab.Demo.Tasks;

public static class Task3Demo
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 3: RSA ===");

        RsaService rsa = new(RsaService.PrimalityTestType.MillerRabin, 0.999, 256);
        rsa.GenerateNewKeyPair();

        BigInteger message = 1234567890123456789;
        BigInteger encrypted = rsa.Encrypt(message);
        BigInteger decrypted = rsa.Decrypt(encrypted);

        Console.WriteLine($"Открытый текст (BigInteger): {message}");
        Console.WriteLine($"Шифртекст: {encrypted}");
        Console.WriteLine($"Расшифровка: {decrypted}");

        string plainText = "RSA lab 2";
        byte[] cipherText = rsa.Encrypt(Encoding.UTF8.GetBytes(plainText));
        byte[] recovered = rsa.Decrypt(cipherText);

        Console.WriteLine($"Открытый текст (bytes): {plainText}");
        Console.WriteLine($"Расшифровка байтов: {Encoding.UTF8.GetString(recovered)}");
        Console.WriteLine();
    }
}
