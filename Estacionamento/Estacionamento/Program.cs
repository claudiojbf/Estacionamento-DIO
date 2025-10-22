using Estacionamento.Models;
using Estacionamento.Funcoes;

Funcinalidades func = new();

float valorInicial = func.valorInicial();
float valorHora = func.valorHora();

DependenciaDoEstacionamento estacionamento = new(valorInicial, valorHora);

Menu menu = new(estacionamento);

while(menu.valor != 4)
{
    menu.showmenu(estacionamento);
}

