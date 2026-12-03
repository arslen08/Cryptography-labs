using CryptoLab.Attacks;
using CryptoLab.NumberTheory;
using CryptoLab.Primality;

namespace CryptoLab.Demo.Tasks;

public static class Task4Demo
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 4: Атака Винера ===");

        NumberTheoryService numberTheory = new();
        WeakKeyGenerator weakKeyGenerator = new(numberTheory, new MillerRabinTest(numberTheory), 0.999);
        WeakRsaKey weakKey = weakKeyGenerator.Generate(32);

        Console.WriteLine($"p = {weakKey.P}");
        Console.WriteLine($"q = {weakKey.Q}");
        Console.WriteLine($"e = {weakKey.PublicKey.E}");
        Console.WriteLine($"d = {weakKey.PrivateKey.D}");
        Console.WriteLine($"φ(n) = {weakKey.Phi}");

        WienerAttackService attack = new();
        WienerAttackResult result = attack.Attack(weakKey.PublicKey);

        Console.WriteLine($"Атака Винера успешна: {result.Success}");
        if (result.Success)
        {
            Console.WriteLine($"Восстановленный d = {result.D}");
            Console.WriteLine($"Ожидалось d = {weakKey.PrivateKey.D}");
            Console.WriteLine($"Восстановленный φ(n) = {result.Phi}");
            Console.WriteLine($"Количество подходящих дробей = {result.Convergents.Count}");
        }

        Console.WriteLine();
    }
}
