using System;

abstract class PowerSource
{
    private string sourceID;
    private double baseOutput;

    public string SourceID
    {
        get { return sourceID; }
    }

    public double BaseOutput
    {
        get { return baseOutput; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Base output cannot be negative.");
            baseOutput = value;
        }
    }

    public PowerSource(string id, double output)
    {
        sourceID = id;
        BaseOutput = output;
    }

    public virtual string GenerateReport()
    {
        return $"Power Source {SourceID} generating {BaseOutput} kW.";
    }

    public virtual string GenerateReport(bool detailed)
    {
        if (detailed)
            return $"[DETAILED REPORT]\nSource ID: {SourceID}\nBase Output: {BaseOutput} kW";
        else
            return GenerateReport();
    }
}

class SolarPanel : PowerSource
{
    private double sunlightPercentage;

    public double SunlightPercentage
    {
        get { return sunlightPercentage; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Sunlight percentage cannot be negative.");
            sunlightPercentage = value;
        }
    }

    public SolarPanel(string id, double output, double sunlight)
        : base(id, output)
    {
        SunlightPercentage = sunlight;
    }

    public override string GenerateReport()
    {
        double adjustedOutput = BaseOutput * (SunlightPercentage / 100);
        return $"Solar Panel {SourceID} generating {adjustedOutput:F2} kW based on sunlight.";
    }
}

class WindTurbine : PowerSource
{
    private double windSpeed;

    public double WindSpeed
    {
        get { return windSpeed; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Wind speed cannot be negative.");
            windSpeed = value;
        }
    }

    public WindTurbine(string id, double output, double speed)
        : base(id, output)
    {
        WindSpeed = speed;
    }

    public override string GenerateReport()
    {
        double adjustedOutput = BaseOutput * (WindSpeed / 25);
        return $"Wind Turbine {SourceID} generating {adjustedOutput:F2} kW based on wind speed.";
    }
}

class Program
{
    static void Main()
    {
        try
        {
            PowerSource solar = new SolarPanel("SP-01", 500, 80);
            PowerSource wind = new WindTurbine("WT-01", 700, 20);

            Console.WriteLine(solar.GenerateReport());
            Console.WriteLine(wind.GenerateReport());

            Console.WriteLine("\n--- Detailed Report ---");
            Console.WriteLine(solar.GenerateReport(true));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine("Input Error: " + ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine("Unexpected Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("\nSession Ended.");
        }
    }
}