using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportAppClasses
{
    public class Bus : ITransportVehicle
    {
        public int Capacity { get; set; }
        public int RouteNo { get; set; }

        public Bus(int routeNo, int capacity)
        {
            RouteNo = routeNo;
            Capacity = capacity;
        }

        // bus uses card reader
        public string TakePassenger()
        {
            return $"Bus {RouteNo} stopped at the station. Passengers are getting on by scanning their cards.";
        }

        public decimal CollectFare()
        {
            return 7.50m;
        }

        public string ShowInfo()
        {
            return $"Bus - Route No: {RouteNo}, Capacity: {Capacity}";
        }
    }
}
