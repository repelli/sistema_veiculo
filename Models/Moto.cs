using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaVeiculosMVC.Models
{
    public abstract  class Moto : Veiculo
    {

        public Moto(){}

        public Moto(string ModeloConstrutor, int AnoConstrutor)
        {
            
        }

        public override double CalcularRevisao()
        {
            return 300.00;
        }
        
    }
}