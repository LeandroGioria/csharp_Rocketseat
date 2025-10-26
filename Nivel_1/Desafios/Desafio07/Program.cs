
class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Qual modelo de data gostaria?");
        Console.WriteLine("1 - Formato completo (dia da semana, dia do mês, mês, ano, hora, minutos, segundos).");
        Console.WriteLine("2 - Apenas a data no formato \"01/03/2024\".");
        Console.WriteLine("3 - Apenas a hora no formato de 24 horas.");
        Console.WriteLine("4 - A data com o mês por extenso.");

        int choice = int.Parse(Console.ReadLine() ?? "0");

        string message = choice switch
        {
            1 => DateTime.Now.ToString("F"),
            2 => DateTime.Now.ToString("d"),
            3 => DateTime.Now.ToString("HH:mm:ss"),
            4 => DateTime.Now.ToString("dd 'de' MMMM 'de' yyyy"),
            _ => "Opção inválida."
        };

        Console.WriteLine(message);
    }
}
