using System;

public class TemperatureChangedEventArgs : EventArgs
{
    public double OldTemperature { get; }
    public double NewTemperature { get; }

    // Calculated from the other two values.
    public double Difference => NewTemperature - OldTemperature;

    public TemperatureChangedEventArgs( double oldTemperature, double newTemperature)
    {
        OldTemperature = oldTemperature;
        NewTemperature = newTemperature;
    }
}

public class Thermostat
{
    public event EventHandler<TemperatureChangedEventArgs> TemperatureChanged;

    private double _currentTemperature;

    public Thermostat(double initialTemperature)
    {
        _currentTemperature = initialTemperature;
    }

    public void SetTemperature(double newTemperature)
    {
        if (newTemperature == _currentTemperature)
            return;

        double oldTemperature = _currentTemperature;
        _currentTemperature = newTemperature;

        var eventArgs = new TemperatureChangedEventArgs(  oldTemperature, newTemperature);

        OnTemperatureChanged(eventArgs);
    }

    protected virtual void OnTemperatureChanged(TemperatureChangedEventArgs e)
    {
        TemperatureChanged?.Invoke(this, e);
    }
}

public class Display
{
    public void Subscribe(Thermostat thermostat)
    {
        thermostat.TemperatureChanged += HandleTemperatureChanged;
    }

    private void HandleTemperatureChanged(
        object sender,
        TemperatureChangedEventArgs e)
    {
        Console.WriteLine("Temperature changed:");
        Console.WriteLine($"  Old:        {e.OldTemperature} °C");
        Console.WriteLine($"  New:        {e.NewTemperature} °C");
        Console.WriteLine($"  Difference: {e.Difference} °C");
        Console.WriteLine();
    }
}

public class Program
{
    public static void Main()
    {
        var thermostat = new Thermostat(18);
        var display = new Display();

        display.Subscribe(thermostat);

        thermostat.SetTemperature(20);
        thermostat.SetTemperature(29);

        Console.ReadLine();
    }
}