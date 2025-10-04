using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EjemploGenerics
    {
        // Clase genérica
        public class Caja<T>
        {
            private T contenido;

            // Método para guardar un valor
            public void Guardar(T valor)
            {
                contenido = valor;
            }

            // Método para obtener el valor guardado
            public T Obtener()
            {
                return contenido;
            }
        }

        class Program
        {
            static void Main(string[] args)
            {
                // Caja para enteros
                Caja<int> cajaEntero = new Caja<int>();
                cajaEntero.Guardar(100);
                Console.WriteLine("Contenido de la caja de enteros: " + cajaEntero.Obtener());

                // Caja para cadenas
                Caja<string> cajaTexto = new Caja<string>();
                cajaTexto.Guardar("Hola mundo");
                Console.WriteLine("Contenido de la caja de texto: " + cajaTexto.Obtener());

                // Caja para decimales
                Caja<double> cajaDecimal = new Caja<double>();
                cajaDecimal.Guardar(3.1416);
                Console.WriteLine("Contenido de la caja decimal: " + cajaDecimal.Obtener());

                Console.ReadLine(); // Espera a que presiones Enter
            }
        }
    }



