//2.Crie um programa que concatene um nome e um sobrenome inseridos pelo usuário e ao final exiba o nome completo.

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite seu nome:");
        string name = Console.ReadLine() ?? string.Empty;

        Console.WriteLine("Digite seu Sobrenome:");
        string surname = Console.ReadLine() ?? string.Empty;

        string message = $"Nome completo: {name} {surname}";
        Console.WriteLine(message);
    }
}
