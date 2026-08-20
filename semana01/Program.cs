using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Crear vehículos
        Automovil auto1 = new Automovil(
            "Toyota",
            "Corolla",
            2022,
            "Gasolina"
        );

        Camion camion1 = new Camion(
            "Volvo",
            "FH",
            2020,
            20.5
        );

        // Crear lista de vehículos
        List<Vehiculo> vehiculos = new List<Vehiculo>();

        vehiculos.Add(auto1);
        vehiculos.Add(camion1);

        // Crear flota
        Flota flota = new Flota();

        flota.AgregarVehiculo(auto1);
        flota.AgregarVehiculo(camion1);

        int opcion;

        do
        {
            Console.Clear();

            Console.WriteLine("==============================");
            Console.WriteLine("       MENÚ PRINCIPAL");
            Console.WriteLine("==============================");
            Console.WriteLine("1. Mostrar información");
            Console.WriteLine("2. Calcular costo de viaje");
            Console.WriteLine("3. Salir");
            Console.WriteLine("==============================");
            Console.Write("Seleccione una opción: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.Clear();
                Console.WriteLine("Opción inválida.");
                Console.WriteLine("Presione ENTER para continuar...");
                Console.ReadLine();
                continue;
            }

            switch (opcion)
            {
                // ====================================
                // OPCIÓN 1
                // ====================================
                case 1:

                    Console.Clear();

                    Console.WriteLine("================================");
                    Console.WriteLine("   INFORMACIÓN DE VEHÍCULOS");
                    Console.WriteLine("================================");

                    flota.MostrarFlota();

                    Console.WriteLine("\nPresione ENTER para volver al menú...");
                    Console.ReadLine();

                    break;


                // ====================================
                // OPCIÓN 2
                // ====================================
                case 2:

                    Console.Clear();

                    CalcularCosto(vehiculos);

                    Console.WriteLine("\nPresione ENTER para volver al menú...");
                    Console.ReadLine();

                    break;


                // ====================================
                // OPCIÓN 3
                // ====================================
                case 3:

                    Console.Clear();

                    Console.WriteLine("==============================");
                    Console.WriteLine("       PROGRAMA FINALIZADO");
                    Console.WriteLine("==============================");

                    break;


                // ====================================
                // OPCIÓN INCORRECTA
                // ====================================
                default:

                    Console.Clear();

                    Console.WriteLine("Opción incorrecta.");
                    Console.WriteLine("Presione ENTER para continuar...");
                    Console.ReadLine();

                    break;
            }

        } while (opcion != 3);
    }


    // ==========================================
    // MÉTODO PARA CALCULAR COSTO
    // ==========================================

    static void CalcularCosto(List<Vehiculo> vehiculos)
    {
        Console.WriteLine("================================");
        Console.WriteLine("      COSTO DE VIAJE");
        Console.WriteLine("================================");

        Console.WriteLine("\nVehículos disponibles:");

        for (int i = 0; i < vehiculos.Count; i++)
        {
            Console.WriteLine(
                (i + 1) + ". " +
                vehiculos[i].GetMarca() + " " +
                vehiculos[i].GetModelo()
            );
        }

        Console.Write("\nSeleccione un vehículo: ");

        if (!int.TryParse(Console.ReadLine(), out int seleccion))
        {
            Console.WriteLine("Selección inválida.");
            return;
        }

        if (seleccion < 1 || seleccion > vehiculos.Count)
        {
            Console.WriteLine("El vehículo seleccionado no existe.");
            return;
        }

        Console.Write("\nIngrese la distancia del viaje en km: ");

        if (!double.TryParse(Console.ReadLine(), out double distancia))
        {
            Console.WriteLine("Distancia inválida.");
            return;
        }

        if (distancia <= 0)
        {
            Console.WriteLine("La distancia debe ser mayor que cero.");
            return;
        }

        // Obtener vehículo seleccionado
        Vehiculo vehiculoSeleccionado = vehiculos[seleccion - 1];

        // Polimorfismo
        double costo =
            vehiculoSeleccionado.CalcularCostoViaje(distancia);

        Console.WriteLine("\n================================");
        Console.WriteLine("       RESULTADO DEL VIAJE");
        Console.WriteLine("================================");

        Console.WriteLine(
            "Vehículo: " +
            vehiculoSeleccionado.GetMarca() + " " +
            vehiculoSeleccionado.GetModelo()
        );

        Console.WriteLine(
            "Distancia: " +
            distancia.ToString("0.00") +
            " km"
        );

        Console.WriteLine(
            "Costo del viaje: S/ " +
            costo.ToString("0.00")
        );
    }
}