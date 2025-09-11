using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego_de_aventura_de_texto
{
    abstract class Personaje
    {
        public string Nombre { get; set; }
        public int Vida { get; set; }

        public Personaje(string nombre, int vida)
        {
            Nombre = nombre;
            Vida = vida;
        }

        public abstract void MostrarInfo();
    }
}
