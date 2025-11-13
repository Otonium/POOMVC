using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ELaVamosNos.Models
{
    public abstract class Animal
    {
        public string Nome {get; set;} = string.Empty;
        public Animal(string nomeConstrutor)
        {
            Nome = nomeConstrutor;
        }

        public abstract void EmitirSom();
        public abstract void TipoAlimentacao();

    }
}