using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TransportAppClasses
{
    // Every transport vehicle has to implement this interface
    public interface ITransportVehicle
    {
        int Capacity { get; set; }
        int RouteNo { get; set; }

        string TakePassenger();
        decimal CollectFare();
        string ShowInfo();
    }
}
