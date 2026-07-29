public class Car : IVehicle
{
    private int n;

    public Car(int n)
    {
        this.n = n;
    }

    public void Drive()
    {
        if (n > 0)
        {
            Console.WriteLine("Driving");
        }
    }

    public bool Refuel(int s)
    {
        n += s;
        return true;
    }
}
