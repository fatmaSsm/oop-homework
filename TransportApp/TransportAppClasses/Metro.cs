using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportAppClasses
{
    public class Metro : ITransportVehicle
    {
        public int Capacity { get; set; }
        public int RouteNo { get; set; }

        public Metro(int routeNo, int capacity)
        {
            RouteNo = routeNo;
            Capacity = capacity;
        }

        // metro uses turnstile
        public string TakePassenger()
        {
            return $"Metro line {RouteNo} arrived at the station. Passengers are passing through the turnstiles.";
        }

        public decimal CollectFare()
        {
            return 9.25m;
        }

        public string ShowInfo()
        {
            return $"Metro - Line No: {RouteNo}, Capacity: {Capacity}";
        }
    }
}
