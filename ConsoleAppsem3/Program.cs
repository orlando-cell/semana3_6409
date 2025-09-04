using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppsem3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //que pida e imprima el nombre, edad , estatura 
            //de un alumno y ademas indique en que año 
            //nacio dicho alumno


            //ENTRADA (definir las variables)
            string nombre; //juan perez
            int edad;     // 21 
            float estatura; // 1.76
            int anioNacimiento;



            //PROCESO (logica)

            Console.WriteLine("ingrese su nombre"); //imprime cadena o escribir 
            nombre = Console.ReadLine();
            Console.Beep(1300, 1000);
            Console.WriteLine("ingrede su edad :");
             edad =int.Parse(Console.ReadLine());
            Console.Beep(900, 600);
            Console.WriteLine("ingrede su estatura:");
            estatura =float.Parse(Console.ReadLine());
            Console.Beep(1300, 500);

            anioNacimiento = 2025 - edad;
            //SALIDA (mostrar resultado)
            Console.WriteLine("bienvenido!!!");
            Console.WriteLine(nombre+ " y tu edad es :"+edad+"años");
            Console.WriteLine("y tu naciste el año:" + anioNacimiento);

        }
    }
}
