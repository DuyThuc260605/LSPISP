using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSPISP
{
    public class AirPlane: IDriveable, IFlyable
    {
        public void Drive()
        {
            Console.WriteLine("The airplane is taxiing on the runway.");
        }
        public void Fly()
        {
            Console.WriteLine("The airplane is flying.");
        }
    }
}
