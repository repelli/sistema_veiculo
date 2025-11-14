using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaVeiculosMVC.Models
{
    public abstract class Carro : Veiculo
    {
        public Carro(){}

        public Carro(string ModeloConstrutor, int AnoConstrutor)
        {
            
        }

        public override double CalcularRevisao()
        {
         return 500.00;   
        }
        
    }
}