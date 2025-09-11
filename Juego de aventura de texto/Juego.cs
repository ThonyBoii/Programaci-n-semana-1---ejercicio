using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Juego_de_aventura_de_texto
{
    internal class Juego : TDecisiones
    {
        Policia jugador;
        List<string> inventario;
        Dictionary<string, string> pistas;
        string[] Enemigos = { "perros", "ayudante", "asesino" };

        public Juego()
        {
            jugador = new Policia("Detective", 100);
            inventario = new List<string>();
            pistas = new Dictionary<string, string>()
        {
            {"cueva", "Oscura y peligrosa"},
            {"bosque", "Lleno de sospechosos"},
            {"cabaña abandonada", "El jefe final te espera"}
        };
        }

        public bool VerificarVida(int dano)
        {
            jugador.Vida -= dano;
            if (jugador.Vida <= 0) return false;
            return true;
        }

        public void TomarDecision()
        {
            jugador.MostrarInfo();
            Console.WriteLine("Tu aventura comienza...");

            // if-else
            Console.WriteLine("¿Quieres entrar al bosque? (si/no)");
            string opcion = Console.ReadLine();
            if (opcion == "si")
            {
                Console.WriteLine("Entras al bosque y escuchas ruidos extraños...");
            }
            else
            {
                Console.WriteLine("Te quedas en el pueblo y pierdes la aventura.");
                return;
            }

            // switch
            Console.WriteLine("¿A dónde deseas ir ahora? (cueva / cabaña abandonada)");
            string lugar = Console.ReadLine();
            switch (lugar)
            {
                case "cueva":
                    Console.WriteLine("Entras a la cueva " + pistas["cueva"]);
                    break;
                case "cabaña abandonada":
                    Console.WriteLine("Vas directo a la cabaña abandonada " + pistas["cabaña abandonada"]);
                    break;
                default:
                    Console.WriteLine("No entiendes el camino y regresas al bosque.");
                    break;
            }

            // for
            Console.WriteLine("Encuentras 3 enemigos...");
            for (int i = 0; i < Enemigos.Length; i++)
            {
                Console.WriteLine($"Aparece un {Enemigos[i]}");
            }

            // while
            int turno = 0;
            while (jugador.Vida > 0 && turno < 3)
            {
                Console.WriteLine("El enemigo te ataca! Pierdes 10 de vida.");
                if (!VerificarVida(10))
                {
                    Console.WriteLine("Has muerto en batalla...");
                    return;
                }
                turno++;
            }
            // for
            Console.WriteLine("¡Es tu turno de atacar!");
            for (int i = 0; i < Enemigos.Length; i++)
            {
                Console.WriteLine($"Atacas al {Enemigos[i]} y lo derrotas!");
            }

            inventario.Add("Carta Misteriosa");
            Console.WriteLine("¡Has conseguido una pista nueva!");
            Console.WriteLine("Inventario:");
            foreach (string item in inventario)
            {
                Console.WriteLine("- " + item);
            }

            Console.WriteLine("¡Felicidades! Terminaste la aventura 1.");
        }
    }
}
