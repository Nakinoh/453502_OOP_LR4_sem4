using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LR4
{
    public interface ICargoFactotory
    {
        ICargo CreateCargo();
    }
    public class ElectronicsCargoFactory : ICargoFactotory
    {
        public ICargo CreateCargo()
        {
            return new ElectronicsCargo();
        }
    }
    public class PerishableProductsCargoFactory : ICargoFactotory
    {
        public ICargo CreateCargo()
        {
            return new PerishableProductsCargo();
        }
    }
    public class ClothesCargoFactory : ICargoFactotory
    {
        public ICargo CreateCargo()
        {
            return new ClothesCargo();
        }
    }
    public class EquipmentCargoFactory : ICargoFactotory
    {
        public ICargo CreateCargo()
        {
            return new EquipmentCargo();
        }
    }
    public interface ITransportFactory
    {
        IEnumerable<ITransport> CreateTransports();
    }
    public class GroundTransportFactory : ITransportFactory
    {
        public IEnumerable<ITransport> CreateTransports()
        {
            yield return new Truck();
            yield return new Train();
        }
    }
    public class AirTransportFactory : ITransportFactory
    {
        public IEnumerable<ITransport> CreateTransports()
        {
            yield return new Airplane();
            yield return new Helicopter();
        }
    }
    public class WaterTransportFactory : ITransportFactory
    {
        public IEnumerable<ITransport> CreateTransports()
        {
            yield return new Tanker();
        }
    }
}
