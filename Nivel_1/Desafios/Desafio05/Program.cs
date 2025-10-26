//1.Crie um programa em que o usuário precisa digitar a placa de um veículo e o programa verifica se a placa é válida, seguindo o padrão brasileiro válido até 2018:
//    -A placa deve ter 7 caracteres alfanuméricos;
//    -Os três primeiros caracteres são letras (maiúsculas ou minúsculas);
//    -Os quatro últimos caracteres são números;

//Ao final, o programa deve exibir ***Verdadeiro*** se a placa for válida e ***Falso*** caso contrário.


using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Digite a placa do veículo: ");
        string placa = Console.ReadLine()?.Trim() ?? "";

        bool valida = Regex.IsMatch(placa, @"^[A-Za-z]{3}[0-9]{4}$");

        Console.WriteLine(valida ? "Verdadeiro" : "Falso");
    }
}