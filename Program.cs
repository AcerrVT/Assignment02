namespace Assignment02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Creation of an object of Truck class and USING INTERFACE METHOD CREATED BELOW.

            Truck truck = new Truck();
            doITrackable(truck);

            Console.WriteLine();

            //Creation of an object of Bird class and utilization of 
            //all implemented methods in Bird class, USING INTERFACE METHOD CREATED BELOW.

            Bird bird = new Bird();
            doIFlightEnable(bird);
            doITrackable(bird);

            Console.WriteLine();

            //Creation of an object of Dragonfly class and utilization of all 
            //implemented methods in DragonFly class, USING INTERFACE METHOD CREATED BELOW.

            DragonFly dragonfly = new DragonFly("D1", "TypeA");
            doIFlightEnable(dragonfly);

            Console.WriteLine();

            //Creation of an object of Jet class and utilization of all 
            //implemented methods in Jet class, USING INTERFACE METHOD CREATED BELOW.

            Jet jet = new Jet();
            doIFlightEnable(jet);
            doITrackable(jet);

            Console.WriteLine();

            //Creation of an object of Satellite class and MANUALLY CALLING of all 
            //implemented methods in Satellite class.

            Satellite satellite = new Satellite();
            satellite.TakeOff();
            satellite.AchieveOrbit();
            satellite.Fly();
            satellite.Land();


            //Interface method to call all methods of IFlightEnable interface within any class that implements it.
            void doIFlightEnable(IFlightEnable IFlightEnable)
            {
                IFlightEnable.TakeOff();
                IFlightEnable.Fly();
                IFlightEnable.Land();

            }

            //Interface method to call all methods of ITrackable interface within any class that implements it.
            void doITrackable(ITrackable ITrackable)
            {
                ITrackable.Track();
            }

        }
    }
}
