using static System.Console;
using VehicleApp.Classes;
using VehicleApp.Interfaces;

namespace VehicleApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            IVehicle[] vehicle = new IVehicle[4];

            vehicle[0] = new Vehicle("Ford Raptor");
            vehicle[1] = new Vehicle("Mustang");
            vehicle[2] = new Vehicle("Stargazer");
            vehicle[3] = new Vehicle("BMW");

            for (int i = 0; i < 4; i++)
            {
                WriteLine("Name: " + vehicle[i].VehicleName());
                WriteLine(vehicle[i].VehicleName() + " | is stopping | " + vehicle[i].Start());
                WriteLine(vehicle[i].VehicleName() + " | is Driving  | " + vehicle[i].Drive());
                WriteLine(vehicle[i].VehicleName() + " | is starting | " + vehicle[i].Stop() + "\n");
            }
        }
    }
}