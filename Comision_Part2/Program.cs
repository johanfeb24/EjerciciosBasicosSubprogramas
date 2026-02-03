using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Comision_Part2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Cuantos vendedores desea ingresar: ");
            int cantidadVendedores= int.Parse(Console.ReadLine());

            for (int i = 1; i <= cantidadVendedores; i++)
            {
                string nombre;
                int codigo;
                decimal valorVenta, comision;
                PedirDatos(out nombre, out codigo, out valorVenta);
                comision = CalcularComision(valorVenta);
                MostrarResultados(comision, nombre, codigo);
                
            }
        }
        static void PedirDatos(out string nombre, out int codigo, out decimal valorVenta)
        {
            Console.Write("Por favor ingrese su nombre: ");
            nombre = Console.ReadLine();
            Console.Write("Ingrese su codigo de vendedor: ");
            codigo = int.Parse(Console.ReadLine());
            Console.Write("Ingrese el valor de la venta: ");
            valorVenta = decimal.Parse(Console.ReadLine());
        }
        static decimal CalcularComision(decimal valorVenta)
        {
            if (valorVenta <= 2500000) return 20000 + (valorVenta * 0.025M);
            if (valorVenta > 2500000 && valorVenta <= 4500000) return 15000 + (valorVenta * 0.035M);
            if (valorVenta > 4500000) return 10000 + (valorVenta * 0.08M);
            return valorVenta;
        }
        static void MostrarResultados(decimal comision, string nombre, int codigo)
        {
            Console.WriteLine("{0} (Codigo {1}), la comisión a pagar es: ${2:N0}", nombre, codigo, comision);
        }
    }
}
