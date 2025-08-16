using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SobrecargaFunciones.Clases
{
    public class Perro : Animal
    {
        private string raza;
        private string color;

        public Perro(string nombre, string raza, string color) : base(nombre, "Perro")
        {
            this.raza = raza;
            this.color = color;
        }

        public string Raza { get => raza;  }
        public string Color { get => color;  }


        public void imprimirPerro()
        {
            base.Imprimir();
            Console.WriteLine($"Raza: {this.raza}");
            Console.WriteLine($"Color: {this.color}");
        }

        public override void caminar()
        {
            Console.WriteLine($"{this.Nombre} está caminando en 4 patas.");
        }
    }
}
