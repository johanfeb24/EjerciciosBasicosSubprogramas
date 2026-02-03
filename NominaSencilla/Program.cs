using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NominaSencilla
{
    class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            decimal valorHora, numeroHoras, salarioMinimo, salario;
            PedirDatos (out nombre, out valorHora, out numeroHoras, out salarioMinimo); //Subprograma
            salario=CalcularSalario(numeroHoras,valorHora); //Subprograma
            MostrarResultado(nombre, salario, salarioMinimo); //Subprograma
        }

        public static void PedirDatos(out string nombre, out decimal valorHora, out decimal numeroHoras, out decimal salarioMinimo)
        {
            Console.WriteLine("Ingrese nombre: ");
            nombre= Console.ReadLine();
            Console.WriteLine("Ingrese el valor de la hora: ");
            valorHora = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el numero de horas trabajadas: ");
            numeroHoras = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el salario minimo: ");
            salarioMinimo = decimal.Parse(Console.ReadLine());
        }

        public static decimal CalcularSalario(decimal numeroHoras, decimal valorHora)
        {
            return numeroHoras * valorHora;
        }

        public static void MostrarResultado(string nombre, decimal salario, decimal salarioMinimo)
        {
            Console.WriteLine("Nombre: {0}", nombre);
            if (salario > salarioMinimo)
            {
                Console.WriteLine("Salario: ${0}", salario);
            }
            Console.ReadKey();
        }
    }
}
