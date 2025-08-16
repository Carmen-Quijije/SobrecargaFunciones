using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SobrecargaFunciones.Clases
{
    public class Conejo : Animal
    {
        private string raza;
        private string color;

        public Conejo(string nombre, string raza, string color) : base(nombre, "Perro")
        {
            this.raza = raza;
            this.color = color;
        }

        public string Raza { get => raza; }
        public string Color { get => color; }


        public void imprimirConejo()
        {
            base.Imprimir();
            Console.WriteLine($"Raza: {this.raza}");
            Console.WriteLine($"Color: {this.color}");
        }

        public override void caminar()
        {
            Console.WriteLine($"{this.Nombre} está saltando en 4 patas.");
        }
    }
}
