using System;
using Desarrollo;
using Contaduria;
using Encargado;

namespace Empresa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Crear objetos de cada clase concreta
            Gerente gerente = new Gerente
            {
                ID = 1,
                Nombre = "Carlos López",
                SalarioBase = 5000,
                BonoAnual = 20000
            };

            Desarrollador desarrollador = new Desarrollador
            {
                ID = 2,
                Nombre = "Ana Martínez",
                SalarioBase = 4000,
                LenguajePrincipal = "C#"
            };

            Contador contador = new Contador
            {
                ID = 3,
                Nombre = "Luis Fernández",
                SalarioBase = 3500,
                HorasExtras = 50,
                PagoPorHoraExtra = 150
            };

            // Mostrar información
            gerente.MostrarInformacion();
            desarrollador.MostrarInformacion();
            contador.MostrarInformacion();

        }
    }
}