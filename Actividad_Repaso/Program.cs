using System;

namespace CobroPasajeBus
{
    // Clase que representa el transporte (Auto Bus)
    public class AutoBus
    {
        // Atributos privados para encapsular la información [4]
        private string nombre;
        private int capacidadTotal;
        private double precioPasaje;
        private int numPasajeros;

        // Constructor para inicializar los datos básicos del bus [5, 6]
        public AutoBus(string nombre, int capacidad, double precio)
        {
            this.nombre = nombre;
            this.capacidadTotal = capacidad;
            this.precioPasaje = precio;
            this.numPasajeros = 0;
        }

        // Propiedad para obtener y establecer el número de pasajeros [7, 8]
        public int Pasajeros
        {
            get { return numPasajeros; }
            set { numPasajeros = value; }
        }

        // Propiedad calculada para las ventas totales
        public double VentasTotales
        {
            get { return numPasajeros * precioPasaje; }
        }

        // Propiedad calculada para los asientos que sobran
        public int AsientosDisponibles
        {
            get { return capacidadTotal - numPasajeros; }
        }

        // Método para mostrar el resultado con el formato solicitado [9]
        public void MostrarResultado()
        {
            Console.WriteLine($"Auto Bus {nombre} {Pasajeros} Pasajeros Ventas {VentasTotales:N0} quedan {AsientosDisponibles} asientos disponibles");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Datos relevantes de la ruta
            string ruta = "Expreso Interurbano";
            string distancia = "45 KM";

            Console.WriteLine($"Ruta: {ruta}");
            Console.WriteLine($"Distancia: {distancia}");
            Console.WriteLine("--------------------------------------------------");

            // Instanciación de los objetos (Buses) [10, 11]
            
            // Para "Plantinum": 5 pasajeros con venta de 5,000 implica un precio de 1,000.
            // Si quedan 17 asientos, la capacidad total es 22 (5+17).
            AutoBus platinum = new AutoBus("Plantinum", 22, 1000);
            platinum.Pasajeros = 5;

            // Para "Gold": 3 pasajeros con venta de 4,000 implica un precio de ~1333.33.
            // Si quedan 12 asientos, la capacidad total es 15 (3+12).
            AutoBus gold = new AutoBus("Gold", 15, 1333.33333);
            gold.Pasajeros = 3;

            // Mostrar los resultados finales
            platinum.MostrarResultado();
            gold.MostrarResultado();

            // Evitar que la consola se cierre inmediatamente [12]
            Console.ReadLine();
        }
    }
}