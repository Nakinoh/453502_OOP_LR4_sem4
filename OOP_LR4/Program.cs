using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LR4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Consignment consignment = new Consignment();
            consignment.AddItem(new ClothesCargoFactory());
            consignment.AddItem(new ElectronicsCargoFactory());
            consignment.AddItem(new EquipmentCargoFactory());
            consignment.AddItem(new PerishableProductsCargoFactory());

            var service = new ServiceCargo();

            ITransportFactory factory;
            Console.WriteLine("By ground:");
            factory = new GroundTransportFactory();
            service.CalculateAndDisplay(consignment, factory, 1000);
            Console.WriteLine("By water:");
            factory = new WaterTransportFactory();
            service.CalculateAndDisplay(consignment, factory, 1000);
            Console.WriteLine("By air:");
            factory = new AirTransportFactory();
            service.CalculateAndDisplay(consignment, factory, 1000);
        }
    }
}
