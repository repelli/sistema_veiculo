using System.Runtime.CompilerServices;

namespace Sistema_Veiculos;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine(">> Revisão de Veiculos <<");

        Carro carro1 = new Carro("Gol", 2011,500);
        Moto moto1 = new Moto("Yamaha", 2000, 300);



        carro1.ExibirResumo();
        moto1.ExibirResumo();
    }
}
