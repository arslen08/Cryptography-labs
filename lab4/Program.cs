using System.Diagnostics;
using System.Text;
using CryptoLab.PrimitiveRoots;
using CryptoLab.DiffieHellman;

if (args.Length > 0 && args[0] == "dh")
{
    try
    {
        if (args.Length == 3 && args[1] == "alice")
        {
            CipherAlgorithm algorithm =
                args[2].ToLowerInvariant() switch
                {
                    "des" => CipherAlgorithm.Des,
                    "128" => CipherAlgorithm.Rijndael128,
                    "192" => CipherAlgorithm.Rijndael192,
                    "256" => CipherAlgorithm.Rijndael256,

                    _ => throw new ArgumentException(
                        "Неизвестный алгоритм."
                    )
                };

            DhProtocol.RunAlice(algorithm);
        }
        else if (args.Length == 2 && args[1] == "bob")
        {
            DhProtocol.RunBob();
        }
        else
        {
            Console.WriteLine(
                "Использование:"
            );

            Console.WriteLine(
                "dotnet run -- dh alice des|128|192|256"
            );

            Console.WriteLine(
                "dotnet run -- dh bob"
            );
        }
    }
    catch (Exception exception)
    {
        Console.Error.WriteLine(
            $"Ошибка: {exception.Message}"
        );

        Environment.ExitCode = 1;
    }

    return;
}

PrimitiveRootService service = new();

if (args.Length == 1 && int.TryParse(args[0], out int n) && n >= 2)
{
    ShowPrimitiveRoots(n);
}
else if (args.Length == 0)
{
    RunFullDemonstration();
}
else
{
    Console.WriteLine("Использование: dotnet run -- [n]");
}

void ShowPrimitiveRoots(int n)
{
    Console.WriteLine($"n = {n}");

    if (!service.Exists(n))
    {
        Console.WriteLine("Первообразных корней нет.");
        return;
    }

    Console.WriteLine($"Первый корень: {service.FindFirst(n)}");
    Console.WriteLine($"Количество: {service.Count(n)}");

    Console.Write("Все корни: ");

    foreach (int root in service.FindAll(n))
        Console.Write($"{root} ");

    Console.WriteLine();
}

void RunFullDemonstration()
{
    const int limit = 100_000;

    long totalRoots = 0;
    int withRoots = 0;
    int withoutRoots = 0;

    Stopwatch stopwatch = Stopwatch.StartNew();

    using StreamWriter writer = new(
        "primitive_roots.txt",
        false,
        Encoding.UTF8,
        65536
    );

    StringBuilder line = new();

    for (int n = 2; n <= limit; n++)
    {
        line.Clear();
        line.Append(n).Append(": ");

        int actualCount = 0;

        foreach (int root in service.FindAll(n))
        {
            line.Append(root).Append(' ');
            actualCount++;
        }

        int expectedCount = service.Count(n);

        if (actualCount != expectedCount)
        {
            throw new InvalidOperationException(
                $"Ошибка для n = {n}: " +
                $"ожидалось {expectedCount}, " +
                $"получено {actualCount}."
            );
        }

        if (actualCount == 0)
        {
            line.Append("Нет первообразных корней");
            withoutRoots++;
        }
        else
        {
            withRoots++;
        }

        totalRoots += actualCount;

        writer.WriteLine(line.ToString());

        if (n % 1000 == 0)
            Console.WriteLine($"Обработано: {n}/{limit}");
    }

    writer.Flush();
    stopwatch.Stop();

    Console.WriteLine();
    Console.WriteLine("=== РЕЗУЛЬТАТЫ ===");
    Console.WriteLine($"Проверено чисел: {limit - 1}");
    Console.WriteLine($"С корнями: {withRoots}");
    Console.WriteLine($"Без корней: {withoutRoots}");
    Console.WriteLine($"Всего корней: {totalRoots}");
    Console.WriteLine($"Время: {stopwatch.Elapsed}");
    Console.WriteLine("Результаты: primitive_roots.txt");
}