using static System.Console;
using VehicleApp.Interfaces;

namespace VehicleApp.Classes
{
    class Vehicle : IVehicle
    {
        private string _name;

        public Vehicle(string name)
        {
            _name = name;
        }
        public string VehicleName()
        {
            return this._name;
        }

        public string Start()
        {
            return "Initiate starting: Engine Start";
        }

        public string Drive()
        {
            return "Gear 1: Moving Forward";
        }

        public string Stop()
        {
            return "Turning off: Engine Off";
        }

    }
}