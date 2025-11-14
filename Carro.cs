using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Sistema_Veiculos
{
    public  class Carro : Veiculo
    {

        public double CustoRevisaoCarro = 500.00;

        public Carro(string ModeloConstrutor, int AnoConstrutor, double CustoRevisaoCarroConstrutor)
        {

            Modelo = ModeloConstrutor;
            Ano = AnoConstrutor;
            CustoRevisaoCarro = CustoRevisaoCarroConstrutor;
        }



    }
}
