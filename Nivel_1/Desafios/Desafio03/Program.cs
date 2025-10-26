//1.Crie um programa com 2 valores do tipo **`double`** já declarados ****que retorne:
//      - soma entre esses dois números;
//      - subtração entre os dois números;
//      - multiplicação entre os dois números;
//      - divisão entre os dois números (vale uma verificação se o segundo número é 0!);
//      - média entre os dois números.

class Program
{
    static void Main(string[] args)
    {
        double num1 = 10.5;
        double num2 = 2.5;
        double sum = num1 + num2;
        double difference = num1 - num2;
        double product = num1 * num2;
        double quotient = num2 != 0 ? num1 / num2 : double.NaN; // Verificação para divisão por zero
        double average = (num1 + num2) / 2;
        Console.WriteLine($"Soma: {sum}");
        Console.WriteLine($"Subtração: {difference}");
        Console.WriteLine($"Multiplicação: {product}");
        Console.WriteLine(quotient != double.NaN ? $"Divisão: {quotient}" : "Divisão: Não é possível dividir por zero");
        Console.WriteLine($"Média: {average}");
    }
}