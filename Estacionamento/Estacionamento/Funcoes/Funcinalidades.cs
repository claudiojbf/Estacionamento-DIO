using System.Globalization;

namespace Estacionamento.Funcoes
{
    public class Funcinalidades
    {
        public float valorInicial() 
        {
            Console.WriteLine("Informe o valor inicial a ser cobrado:");
            string? valorInicial = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(valorInicial) || !double.TryParse(valorInicial, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                Console.WriteLine("Valor digitado incorreto, tente novamente:");
                valorInicial = Console.ReadLine();
            }
            return float.Parse(valorInicial);
        }
        public float valorHora() 
        {
            Console.WriteLine("Informe o valor que sera cobredo por hora:");
            string? valorHora = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(valorHora) || !double.TryParse(valorHora, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
            {
                Console.WriteLine("Valor digitado incorreto, tente novamente:");
                valorHora = Console.ReadLine();
            }
            return float.Parse(valorHora);
        }
    }
}
