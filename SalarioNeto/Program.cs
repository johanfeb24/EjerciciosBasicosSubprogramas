using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalarioNeto
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nombre;
            int codigo, valorHora;
            decimal horasTrabajadas, salarioBasico;
            PedirDatos(out nombre, out codigo, out valorHora, out horasTrabajadas);
            salarioBasico=calcularSalario(valorHora, horasTrabajadas);
            decimal descuentos = Descuentos(salarioBasico);
            MostrarResultados(nombre, codigo, salarioBasico, descuentos);
        }
        static void PedirDatos(out string nombre, out int codigo, out int valorHora, out decimal horasTrabajadas)
        {
            Console.Write("Ingresa tu nombre: ");
            nombre=Console.ReadLine();
            Console.Write("Ingresa tu codigo: ");
            codigo=int.Parse(Console.ReadLine());
            Console.Write("Ingresa el valor de la hora laboral: ");
            valorHora=int.Parse(Console.ReadLine());
            Console.Write("Ingresa la cantidad de horas trabajadas: ");
            horasTrabajadas=decimal.Parse(Console.ReadLine());
        }
        static decimal calcularSalario(int valorHora, decimal horasTrabajadas)
        {
            decimal salario = valorHora * horasTrabajadas;
            return salario;
        }
        static decimal Descuentos(decimal salarioBasico)
        {
            decimal impuesto = salarioBasico * 0.06M;
            decimal seguridadSocial = salarioBasico * 0.08M;

            if (salarioBasico >= 2500000) 
                return impuesto+seguridadSocial;
            
            return 0;
        }
        static void MostrarResultados(string nombre, int codigo, decimal salarioBasico, decimal descuentos)
        {
            decimal salarioNeto = salarioBasico - descuentos;

            Console.WriteLine(
                "Hola {0} (Código {1})\nSalario Básico: ${2:N0}\nDescuentos: ${3:N0}\nSalario Neto: ${4:N0}",
                nombre, codigo, salarioBasico, descuentos, salarioNeto
            );

            Console.ReadKey();
        }

    }
}
