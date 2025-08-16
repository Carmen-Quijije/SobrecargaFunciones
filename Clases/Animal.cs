using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SobrecargaFunciones.Clases
{
    public class Animal
    {
        private string nombre;
        private string especie;

        public string Nombre { get => nombre; }
        public string Especie { get => especie; }


        public Animal(string nombre, string especie)
        {
            this.nombre = nombre;
            this.especie = especie;
        }
             

        public Animal (string nombre)
        {
            this.nombre = nombre;
            this.especie = "Desconocida";
        }

        public Animal()
        {
            this.nombre = " ";
            this.especie = " ";
        }

        public void Imprimir()
        {
            Console.WriteLine($"Nombre: {this.nombre}");
            Console.WriteLine($"Especie: {this.especie}");
        }

        public virtual void caminar()
        {
            Console.WriteLine($"{this.nombre} está caminando.");
        }
    }
}
