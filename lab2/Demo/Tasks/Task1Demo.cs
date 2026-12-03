using System.Numerics;
using CryptoLab.NumberTheory;

namespace CryptoLab.Demo.Tasks;

public static class Task1Demo
{
    public static void Run()
    {
        Console.WriteLine("=== Задание 1: Теория чисел ===");

        NumberTheoryService numberTheory = new();
        BigInteger a = 123456789;
        BigInteger b = 987654321;

        Console.WriteLine($"НОД({a}, {b}) = {numberTheory.Gcd(a, b)}");
        Console.WriteLine($"Бинарный НОД({a}, {b}) = {numberTheory.BinaryGcd(a, b)}");

        Bezout bezout = numberTheory.ExtendedGcd(a, b);
        Console.WriteLine($"Расширенный НОД: gcd={bezout.Gcd}, x={bezout.X}, y={bezout.Y}");
        Console.WriteLine($"НОК({a}, {b}) = {numberTheory.Lcm(a, b)}");

        var factors = numberTheory.Factorize(360);
        Console.WriteLine($"Факторизация 360 = {string.Join(", ", factors.Select(f => $"{f.Prime}^{f.Power}"))}");

        BigInteger n = 35;
        Console.WriteLine($"φ(35) через определение = {numberTheory.PhiByDefinition(n)}");
        Console.WriteLine($"φ(35) через разложение = {numberTheory.PhiByFactorization(n)}");
        Console.WriteLine($"φ(35) через ДПФ = {numberTheory.PhiByFourier(n)}");
        Console.WriteLine($"λ(360) = {numberTheory.Carmichael(360)}");
        Console.WriteLine($"Символ Якоби(2/35) = {numberTheory.Jacobi(2, n)}");
        Console.WriteLine($"Символ Лежандра(2/11) = {numberTheory.Legendre(2, 11)}");
        Console.WriteLine($"2^100 mod 101 = {numberTheory.ModPow(2, 100, 101)}");
        Console.WriteLine($"Обратный элемент 7 mod 13 = {numberTheory.ModInverse(7, 13)}");
        Console.WriteLine();
    }
}
