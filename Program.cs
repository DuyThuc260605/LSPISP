namespace LSPISP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDriveable myCar = new Car();
            myCar.Drive();
            IDriveable myAirplane = new AirPlane();
            myAirplane.Drive();
            IFlyable myFlyingAirplane = new AirPlane();
            myFlyingAirplane.Fly();
        }
    }
}
