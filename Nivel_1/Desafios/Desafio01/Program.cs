//### Exercícios práticos

//1.Crie um programa em que o usuário precisa digitar um nome e uma mensagem de boas vindas personalizada com o nome dele é exibida:  **`Olá, Welisson! Seja muito bem-vindo!`**

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite seu nome:");
        string name = Console.ReadLine() ?? "";
        string message = $"Olá, {name}!Seja muito bem-vindo!";
        Console.WriteLine(message);
    }
}
