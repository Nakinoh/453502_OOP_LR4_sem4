using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_LR4
{
    public class Display
    {
        public void DisplayInfo(ITransport transport, double price, double time)
        {
            Console.WriteLine($"{transport.Name}: Price {price}; Time: {time:F2}");
        }
    }
    public class Calculator
    {
        public double CalculateTotalPrice(IConsignment consignment, ITransport transport, double r)
        {
            double result = consignment.GetTotalSum() + transport.Consumption * r;
            return result;
        }
        public double CalculateTotalTime(ITransport transport, double r)
        {
            return r / transport.Speed;
        }
    }
    internal class ServiceCargo
    {
        private Calculator _calculator = new Calculator();
        private Display _display = new Display();
        public void CalculateAndDisplay(IConsignment consignment, ITransportFactory method, double distance)
        {
            var results = method.CreateTransports()
                .Select(item => (item, _calculator.CalculateTotalPrice(consignment, item, distance), _calculator.CalculateTotalTime(item, distance)));

            foreach (var result in results)
            {
                _display.DisplayInfo(result.item, result.Item2, result.Item3);
            }
        }
    }
}
