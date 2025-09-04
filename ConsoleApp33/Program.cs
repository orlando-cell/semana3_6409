using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp33
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //hallar el costo total a pagar por estacionamiento
            //si el monto por hora cuesta $/. 2.5.,
            //segun la horas ingresadas
            //´por teclado

            //entrada
            float costo;
            int horas;
            float Extra;
            //PROCESO (logica)
            Console.WriteLine("ingrese  las horas utilizadas : ");
            horas = int.Parse(Console.ReadLine()); //horas = 3
            costo = horas * 2.5f;

            //SALIDA
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("la tarifa a pagar es $/." + costo);

        }
    }
}
