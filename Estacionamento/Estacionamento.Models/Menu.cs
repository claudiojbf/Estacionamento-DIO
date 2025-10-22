using System.Numerics;
using System.Text.RegularExpressions;

namespace Estacionamento.Models
{
    public class Menu
    {
        public int valor = 0;
        DependenciaDoEstacionamento estacionamento;

        public Menu(DependenciaDoEstacionamento estacionamento)
        {
            this.estacionamento = estacionamento;
        }

        public void Encerrar()
        {
            Console.WriteLine("Pressione uma tecla para continuar");
            string? continuar = Console.ReadLine();
        }

        

        public void showmenu(DependenciaDoEstacionamento estacionamento)
        {
            Console.Clear();
            Console.WriteLine("Digite sua opção:");
            Console.WriteLine("1 - Cadastrar veículo");
            Console.WriteLine("2 - Remover veículo");
            Console.WriteLine("3 - Listar veículo");
            Console.WriteLine("4 - Encerrar");
            int escolha = int.Parse(Console.ReadLine());
            switch (escolha)
            {
                case 1:
                    estacionamento.AdicionarVeiculo();
                    this.valor = 1;
                    break;
                case 2:
                    estacionamento.RemoverVeiculo();
                    this.valor = 2;
                    break;
                case 3:
                    estacionamento.ListarVeiculos();
                    this.valor = 3;
                    break;
                case 4:
                    Encerrar();
                    this.valor = 4;
                    break;
            }
        }


    }
}
