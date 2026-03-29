using HardwareRental.Enums;

namespace HardwareRental.Models;

public abstract class Hardware(string vendor, string model)
{
    private static int _nextId = 1;
    public int Id { get; } = _nextId++;
    public string Vendor { get; }= vendor;
    public string Model { get; } = model;

    public Status Status { get; set; } = Status.Available;
    
    public abstract decimal LateReturnPenaltyInPlnPerDay { get; }

    public decimal ReturnPenaltyInPln(int daysLate) {
        return daysLate * LateReturnPenaltyInPlnPerDay;
    }
}

public class Laptop(string vendor, string model, string operatingSystem, KeyboardLayout keyboardLayout) : Hardware(vendor, model)
{
    public override decimal LateReturnPenaltyInPlnPerDay => 15;
    public string OperatingSystem { get; }= operatingSystem;
    public KeyboardLayout KeyboardLayout { get; } = keyboardLayout;
}

public class Projector(string vendor, string model, Resolution resolution, uint brightnessInLm) : Hardware(vendor, model)
{
    public override decimal LateReturnPenaltyInPlnPerDay => 10;
    
    public Resolution Resolution { get; } = resolution;
    public uint BrightnessInLm { get; } = brightnessInLm;
}

public readonly struct Resolution(uint width, uint height)
{
    public uint Width { get; } = width;
    public uint Height { get; } = height;
}

public class Camera(string vendor, string model, uint shutterCount, LensMount lensMount) : Hardware(vendor, model)
{
    public override decimal LateReturnPenaltyInPlnPerDay => 100;

    public uint ShutterCount
    {
        get;
        set =>
            field = (field <= value)
                ? value
                : throw new ArgumentOutOfRangeException(nameof(ShutterCount));
    } = shutterCount;
    
    public LensMount LensMount { get; } = lensMount;
}