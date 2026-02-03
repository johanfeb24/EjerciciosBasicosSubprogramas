using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjerciciosLogica
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Por favor ingrese el año: ");
            int year = int.Parse(Console.ReadLine());

            DateTime fecha= DateTime.Now;
            string aux;

            if (fecha.Year == year) aux = "es";
            else if (fecha.Year < year) aux = "será";
            else aux = "fue";


            if (EsBisiesto(year))
            {
                Console.WriteLine("El año {0} {1} si bisiesto", year, aux);
            }
            else
            {
                Console.WriteLine("El año {0} no {1} bisiesto", year, aux);
            }
            Console.WriteLine("Presiones Enter para continuar evaluando otro año o Ctrl + C para terminar");
            Console.ReadKey();
        }
        static bool EsBisiesto(int year)
        {
            if (year % 4 == 0)
            {
                if (year % 100 == 0)
                {
                    if (year % 400 == 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
                else
                {
                    return true;
                }
            }
            else
            {
                return false;
            }
        }
    }
}
