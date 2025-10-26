//Crie um programa em que o usuário digita uma ou mais palavras e é exibido a quantidade de caracteres que a palavra inserida tem.

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Digite uma frase:");
        string words = Console.ReadLine() ?? string.Empty;

        int numCharacters = 0;

        for(int i = 0; i < words.Length; i++)
        {
            if (!words[i].Equals(' '))
                numCharacters++;
        }   

        Console.WriteLine($"A frase possui {numCharacters} characters.");
    }
}