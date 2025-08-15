using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabajador
{
    public abstract class Empleado
    {
        // Propiedades base
        public string Nombre { get; set; }
        public int ID { get; set; }
        public double SalarioBase { get; set; }

        // Métodos abstractos que las clases hijas deben implementar
        public abstract double CalcularSalarioAnual();
        public abstract void MostrarInformacion();
    }
}