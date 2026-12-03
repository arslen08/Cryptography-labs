using System.Numerics;
using CryptoLab.NumberTheory;
using CryptoLab.Primality;

namespace CryptoLab.Demo.Tasks;

public static class Task2Demo
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 2: Проверки простоты и генерация простых ===");

        NumberTheoryService numberTheory = new();
        IPrimalityTest[] tests =
        {
            new FermatTest(numberTheory),
            new SolovayStrassenTest(numberTheory),
            new MillerRabinTest(numberTheory)
        };

        BigInteger sample = 2147483647;
        foreach (IPrimalityTest test in tests)
        {
            bool isPrime = test.IsProbablyPrime(sample, 0.999);
            Console.WriteLine($"{test.GetType().Name}: {sample} -> {(isPrime ? "простое" : "составное")}");
        }

        foreach (IPrimalityTest test in tests)
        {
            BigInteger prime = PrimeGenerator.Generate(32, test, 0.999);
            Console.WriteLine($"{test.GetType().Name}: сгенерировано простое {prime} (битов: {prime.GetBitLength()})");
        }

        Console.WriteLine();
    }
}
