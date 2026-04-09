using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace REGISTRO_UPN
{
    public class Estudiante
    {
        private Nodo primero = null;
       
        public void Registrar_alumno()
        {
            Nodo nuevo = new Nodo();
            Random rnd = new Random();

            int cod = rnd.Next(1000, 9999);
            nuevo.Codigo = "N" + cod + "P";

            Console.WriteLine("Ingrese su nombre completo: ");
            nuevo.Nombres = Console.ReadLine();

            Console.WriteLine("Ingrese su edad: ");
            nuevo.Edad = int.Parse(Console.ReadLine());

            Console.WriteLine("¿Desea ingresar su propio correo? (S/N): ");
            string opcion = Console.ReadLine().ToUpper();

            if (opcion == "S")
            {
                Console.WriteLine("Ingrese su correo: ");
                nuevo.Correo = Console.ReadLine();
            }
            else 
            {
                string nombrecorreo = nuevo.Nombres.Replace(" ", "").ToLower();
                nuevo.Correo = nombrecorreo + "@upn.pe";
            }

            string[] cursos = { "COMUNICACION", "MATEMATICA", "CIENCIA Y TECNOLOGIA ","HISTORIA " };
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("-- Notas de cursos " + cursos[i] + " --");
                for (int j = 0; j < 3; j++)
                {
                    Console.WriteLine(" Nota " + (j + 1) + " : ");
                    nuevo.notas[i, j] = double.Parse(Console.ReadLine());

                }
            }

            nuevo.siguiente = primero;
            primero = nuevo;

            Console.WriteLine("\n  Alumno agregado correctamente ");

        }

        public void MostrarLista()
        {
            Nodo actual = primero;
            if (actual == null)
            {
                Console.WriteLine("La lista está vacia . . .");
                Console.ReadKey();
                return;
            }
            while (actual != null)
            {
                Console.WriteLine("  ===================================================================");
                
                Console.WriteLine("|| CODIGO : " + actual.Codigo + " | NOMBRES : " + actual.Nombres + " [" + actual.Edad + " años]");
                Console.WriteLine("|| CORREO : " + actual.Correo);
                Console.WriteLine("|| NOTAS: ");
                Console.WriteLine("|| COM\tMAT\tCYT");

                for (int col = 0; col < 3; col++)
                {
                    Console.WriteLine("|| " + actual.notas[0, col] + "\t" + actual.notas[1, col] + "\t" + actual.notas[2, col] + "\n");
                }
                actual = actual.siguiente;
                Console.ReadKey();
            }
        }
    }
}
    