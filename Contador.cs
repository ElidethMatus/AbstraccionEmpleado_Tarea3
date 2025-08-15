using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Trabajador;

namespace Contaduria
{
    public class Contador : Empleado
    {
        public int HorasExtras { get; set; }
        public double PagoPorHoraExtra { get; set; }

        public override double CalcularSalarioAnual()
        {
            double pagoHorasExtras = HorasExtras * PagoPorHoraExtra;
            return (SalarioBase * 12) + pagoHorasExtras;
        }

        public override void MostrarInformacion()
        {
            Console.WriteLine("----- Contador -----");
            Console.WriteLine($"ID: {ID}");
            Console.WriteLine($"Nombre: {Nombre}");
            Console.WriteLine($"Salario Base: {SalarioBase:C}");
            Console.WriteLine($"Horas Extras: {HorasExtras}");
            Console.WriteLine($"Pago por Hora Extra: {PagoPorHoraExtra:C}");
            Console.WriteLine($"Salario Anual: {CalcularSalarioAnual():C}");
            Console.WriteLine();
        }
    }
}