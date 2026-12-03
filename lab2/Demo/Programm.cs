using System.Text;
using CryptoLab.Demo.Tasks;

namespace CryptoLab.Demo;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine();

        Task1Demo.Run();
        Task2Demo.Run();
        Task3Demo.Run();
        Task4Demo.Run();
    }
}
