using System.Text.RegularExpressions;

namespace Estacionamento.Models
{
    public class DependenciaDoEstacionamento
    {
        public float valorInicial;
        public float valorHora;
        public List<string> veiculos;

        public DependenciaDoEstacionamento(float valorInicial, float valorHora) {
            this.valorInicial = valorInicial;
            this.valorHora = valorHora;
            this.veiculos = new List<string>();
        }

        public void Continuar()
        {
            Console.WriteLine("Pressione uma tecla para continuar");
            string? continuar = Console.ReadLine();
        }

        public bool _placaValida(string placa)
        {
            string padraoAntigo = @"^[A-Z]{3}-?\d{4}$";
            string padraoNovo = @"^[A-Z]{3}\d[A-Z]\d{2}$";

            return Regex.IsMatch(placa, padraoNovo) || Regex.IsMatch(placa, padraoAntigo);
        }

        public bool _placaJaCadastrada(string placa)
        {
            return veiculos.Contains(placa);
        }

        public bool ValidarPlaca(string placa)
        {
            return !string.IsNullOrWhiteSpace(placa) && _placaValida(placa);
        }

        public void AdicionarVeiculo()
        {
            Console.WriteLine("Digite a placa do veiculo para estacionar:");
            string? placa = Console.ReadLine();

            while (!ValidarPlaca(placa) || _placaJaCadastrada(placa))
            {
                if (_placaJaCadastrada(placa))
                    Console.WriteLine("Veiculo já cadastrado");
                Console.WriteLine("Digite um valor valido para a placa:");
                placa = Console.ReadLine();
            }

            Continuar();
            this.veiculos.Add(placa);
        }

        public void ListarVeiculos()
        {
            if (veiculos.Any())
            {
                Console.WriteLine("Os veiculos estacionados são:");
                foreach (string veiculo in veiculos)
                { 
                    Console.WriteLine(veiculo);
                }
            }
            else
                Console.WriteLine("Nenhum veiculo cadastrado");

            Continuar();
        }

        public void RemoverVeiculo()
        {
            ListarVeiculos();

            Console.WriteLine("Digite a placa do veiculo para remover:");
            string? placa = Console.ReadLine();
            while (!ValidarPlaca(placa) && !_placaJaCadastrada(placa))
            {
                Console.WriteLine("Digite um valor valido de placa:");
                placa = Console.ReadLine();
            }
            Console.WriteLine("Digite a quantidade de horas que o veiculo permaneceu estacionado:");
            string? horas = Console.ReadLine();
            while (!int.TryParse(horas, out _))
            {
                Console.WriteLine("Digite um valor valido:");
                horas = Console.ReadLine();
            }
            int _horas = int.Parse(horas);
            veiculos.Remove(placa);

            float valorTotal = valorInicial + (valorHora * _horas);

            Console.WriteLine($"O veiculo {placa} foi removido e o preço total foi de: R$ {valorTotal}");

            Continuar();
        }
    }
}
