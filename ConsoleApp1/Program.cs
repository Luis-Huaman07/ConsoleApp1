using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Mostrar mensaje
            Console.WriteLine("Bienvenido a C#");
            //Definir variables
            int a, b, suma;

            //--Entrada de datos
            //Solicitando datos
            Console.WriteLine("Ingrese el primer numero");
            //Guardar datos
            a=Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Ingrese el segundo numero");
            //Guardar datos
            b = Convert.ToInt32(Console.ReadLine());

            //--Porceso--
            suma = a + b;

            //--Salida de datos
            Console.WriteLine("La suma es: "+suma);
            Console.WriteLine($"la suma de {a} + {b} ={suma}");


            E1secuencial EJ1 = new E1secuencial();
            EJ1.areatriangulo();

            //Pausar para mostrar Resultados 
            Console.ReadKey();
        }
    }
}
