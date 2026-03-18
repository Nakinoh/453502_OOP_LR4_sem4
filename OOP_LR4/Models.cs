using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LR4
{
    //public enum DeliveryMethod
    //{
    //    Water,
    //    Ground,
    //    Air
    //}
    public enum CargoType
    {
        Electronics,
        Clothes,
        Equipment,
        PerishableProducts
    }
    public interface ICargo
    {
        string Name { get; }
        double Weight { get; }
        double CostPerKg { get; }
    }
    public class ElectronicsCargo : ICargo
    {
        public string Name { get; private set; } = "Electronics";
        public double Weight { get; private set; } = 1.5;
        public double CostPerKg { get; private set; } = 50;
    }

    public class ClothesCargo : ICargo
    {
        public string Name { get; private set; } = "Clothes";
        public double Weight { get; private set; } = 0.8;
        public double CostPerKg { get; private set; } = 20;
    }

    public class EquipmentCargo : ICargo
    {
        public string Name { get; private set; } = "Equipment";
        public double Weight { get; private set; } = 120;
        public double CostPerKg { get; private set; } = 15;
    }
    public class PerishableProductsCargo : ICargo
    {
        public string Name { get; private set; } = "PerishableProducts";
        public double Weight { get; private set; } = 10;
        public double CostPerKg { get; private set; } = 100;
    }
    public interface IConsignment
    {
        double GetTotalSum();
    }
    public class Consignment : IConsignment
    {
        public List<ICargo> Cargos { get; private set; } = new List<ICargo>();
        public void AddItem(ICargoFactotory factotory)
        {
            ICargo newItem = factotory.CreateCargo();
            Cargos.Add(newItem);
        }
        public double GetTotalSum()
        {
            return Cargos.Sum(item => item.Weight * item.CostPerKg);
        }
    }

    public interface ITransport
    {
        string Name { get; }
        double Speed { get; }
        double Consumption { get; }
    }
    public interface IAirTransport : ITransport
    {
        void Fly();
    }
    public interface IWaterTransport : ITransport
    {
        void Swim();
    }
    public interface IGroundTransport : ITransport
    {
        void Drive();
    }
    public class Airplane : IAirTransport
    {
        public string Name { get; private set; } = "Самолёт";
        public double Speed { get; private set; } = 850;
        public double Consumption { get; private set; } = 150;
        public void Fly()
        {
            Console.WriteLine("Airplane is flying");
        }
    }

    public class Helicopter : IAirTransport
    {
        public string Name { get; private set; } = "Вертолёт";
        public double Speed { get; private set; } = 250;
        public double Consumption { get; private set; } = 200;
        public void Fly()
        {
            Console.WriteLine("Helicopter is flying");
        }
    }
    public class Tanker : IWaterTransport
    {
        public string Name { get; private set; } = "Танкер";
        public double Speed { get; private set; } = 35;
        public double Consumption { get; private set; } = 2;
        public void Swim()
        {
            Console.WriteLine("Tanker is swimming");
        }
    }
    public class Truck : IGroundTransport
    {
        public string Name { get; private set; } = "Грузовик";
        public double Speed { get; private set; } = 80;
        public double Consumption { get; private set; } = 15;
        public void Drive()
        {
            Console.WriteLine("Truck is driving");
        }
    }

    public class Train : IGroundTransport
    {
        public string Name { get; private set; } = "Поезд";
        public double Speed { get; private set; } = 60;
        public double Consumption { get; private set; } = 5;
        public void Drive()
        {
            Console.WriteLine("Train is driving");
        }
    }

}
