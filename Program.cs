using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionEventos
{
    internal class Program
    {
        class Evento
        {
            private string nombreEvento;
            private DateTime fechaEvento;
            private string tipoEvento; 
            private int capacidadMaxima;
            private decimal costoBase;
            public Evento()
            {
                nombreEvento = "";
                fechaEvento = DateTime.Now;
                tipoEvento = "";
                capacidadMaxima = 0;
                costoBase = 0m;
            }
            public decimal CalcularCostoTotal()
            {
                decimal incremento = 0m;
                string tipo = (tipoEvento ?? "").Trim().ToLower();

                if (tipo == "congreso")
                    incremento = 0.30m;
                else if (tipo == "seminario")
                    incremento = 0.20m;
                else if (tipo == "conferencia")
                    incremento = 0.15m;
                else if (tipo == "taller")
                    incremento = 0.10m;
                else
                    incremento = 0m;

                return costoBase + (costoBase * incremento);
            }
            public void MostrarInformacion()
            {
                decimal costoTotal = CalcularCostoTotal();
                Console.WriteLine("Informacion del evento");
                Console.WriteLine($"Nombre del evento{nombreEvento}");
                Console.WriteLine($"Fecha del evento{fechaEvento:dd/MM/yyyy}");
                Console.WriteLine($"Tipo de evento{tipoEvento}");
                Console.WriteLine($"Capacidad máxima{capacidadMaxima} asistentes");
                Console.WriteLine($"Costo base${costoBase:F2}");
                Console.WriteLine($"Costo total${costoTotal:F2}");
            }
            public void LeerDatosEvento()
            {
                Console.Write("Ingresa el nombre del evento: ");
                nombreEvento = Console.ReadLine();
                while (true)
                {
                    Console.Write("Ingresa la fecha (dd/MM/yyyy): ");
                    string entradaFecha = Console.ReadLine();

                    if (DateTime.TryParseExact(
                            entradaFecha,
                            "dd/MM/yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out DateTime fecha))
                    {
                        fechaEvento = fecha;
                        break;
                    }

                    Console.WriteLine("Fecha inválida. Ejemplo válido: 12/02/2026");
                }
                Console.Write("Ingresa el tipo (Conferencia - Taller - Seminario - Congreso): ");
                tipoEvento = Console.ReadLine();
                while (true)
                {
                    Console.Write("Ingresa la capacidad máxima (número entero): ");
                    if (int.TryParse(Console.ReadLine(), out int cap) && cap > 0)
                    {
                        capacidadMaxima = cap;
                        break;
                    }
                    Console.WriteLine("Capacidad inválida. Debe ser un entero mayor a 0.");
                }
                while (true)
                {
                    Console.Write("Ingresa el costo base");
                    if (decimal.TryParse(Console.ReadLine(), out decimal costo) && costo >= 0)
                    {
                        costoBase = costo;
                        break;
                    }
                    Console.WriteLine("Costo inválido. Debe ser un número decimal válido.");
                }
            }
        }
        class App
        {
            static void Main(string[] args)
            {
                Console.WriteLine("Sistema basico de gestion de eventos");
                Evento miEvento = new Evento();
                miEvento.LeerDatosEvento();
                miEvento.MostrarInformacion();

                Console.WriteLine("Presiona cualquier tecla para salir...");
                Console.ReadKey();
            }
        }
    }
}

