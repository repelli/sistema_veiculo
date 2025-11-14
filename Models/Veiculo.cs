using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace SistemaVeiculosMVC.Models
{
    public abstract class Veiculo
    {
     [Key]
     public int Id{get;set;}

     public string Modelo {get;set;} = string.Empty;
     public int Ano {get;set;}

     public Veiculo()
     {}

     public Veiculo( string ModeloConstrutor, int AnoConstrutor)
        {
            Modelo = ModeloConstrutor;
            Ano= AnoConstrutor;
        }
        
        public  abstract void ExibirResumo();

        public abstract double CalcularRevisao();
    }
}