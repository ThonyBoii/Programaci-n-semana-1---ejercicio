using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego_de_aventura_de_texto
{
    class Policia : Personaje
    {
        public Policia(string nombre, int vida) : base(nombre, vida) { }

        public override void MostrarInfo()
        {
            Console.WriteLine($"Soy el detective {Nombre} con {Vida} de vida.");
        }
    }
}
