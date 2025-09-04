using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class E1secuencial
    {
        public void areatriangulo()
        {
            //definir variables
            //Primera forma
            double s;

            //Segunda forma
            double area=0;
            Console.WriteLine("--Algoritmo Area Triangulo");
            Console.WriteLine("Ingrese dato a: " );
            var a =int. Parse (Console.ReadLine());

            Console.WriteLine("Ingrese dato b: ");
            var b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese dato c: ");
            var test = int.TryParse(Console.ReadLine(), out int c);
           
            //proceso
            s = (a+b+c)/2;
            area= Math.Sqrt(s * (s-a) * (s-b) * (s-c));

            //Salida datos
            Console.WriteLine($"El area del triangulo segun lados {a},{b},{c} es {area}");
        }
    }
}
