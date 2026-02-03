using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Descuentos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numeroEscritorios;
            decimal valorAPagar;
            PedirDatos(out numeroEscritorios);
            valorAPagar=CalcularValor(numeroEscritorios);
            MostrarResultado(valorAPagar);
        }
        static void PedirDatos(out int numeroEscritorios)
        {
            Console.WriteLine("Ingrese la cantidad de escritorios: ");
            numeroEscritorios = int.Parse(Console.ReadLine());
        }
        static decimal CalcularValor(int numeroEscritorios)
        {
            decimal valor = numeroEscritorios * 650000;
            if (numeroEscritorios < 5) return valor * 0.9M;
            if (numeroEscritorios < 10) return valor * 0.8M;
            return valor * 0.6M;
        }
        static void MostrarResultado(decimal valorAPagar)
        {
            Console.WriteLine("El valor a pagar es: ${0:N0}", valorAPagar);
            Console.ReadKey();
        }
    }
}
