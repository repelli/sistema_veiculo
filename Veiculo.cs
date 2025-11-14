using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_Veiculos
{
    public abstract class Veiculo
    {
        public string Modelo { get; set; }
        public int Ano { get; set; }

        public string Tipo { get; set; }


        public double CalcularRevisao;

        public Veiculo()
        {

        }


        public void ExibirResumo()
        {
            Console.WriteLine(">> RESUMO <<");
            Console.WriteLine($"Modelo: {Modelo}");
            Console.WriteLine($"Ano:{Ano}");

        }
        public void CalcularRevisaoCarro(double CustoRevisaoCarro)
        {
            Console.WriteLine($"Custo de Revisão: {CustoRevisaoCarro}");
        }

         public void CalcularRevisaoMoto(double CustoRevisaoMoto)
        {
            Console.WriteLine($"Custo de Revisão: {CustoRevisaoMoto}");
        }
    }

}
