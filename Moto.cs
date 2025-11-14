using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_Veiculos
{
    public class Moto : Veiculo
    {



        public double CustoRevisaoMoto = 300.00;
        

        public Moto(string ModeloConstrutor, int AnoConstrutor, double CustoRevisaoMotoConstrutor)
        {

            Modelo = ModeloConstrutor;
            Ano = AnoConstrutor;
            CustoRevisaoMoto = CustoRevisaoMotoConstrutor;
            
        }
    }
}