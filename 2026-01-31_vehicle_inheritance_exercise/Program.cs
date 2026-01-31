
using App.Classes;

internal class Program
{
    static void Main()
    {
        Car car = new Car();
        Truck truck = new Truck();
        Motorcycle motorcycle = new Motorcycle();

        car.StartEngine();
        car.PlayRadio();

        truck.LoadCargo();
        truck.StartEngine();
        truck.StartEngine();

        motorcycle.StopEngine();
        motorcycle.StartEngine();
        motorcycle.PopWheelie();
    }
}