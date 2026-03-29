using HardwareRental.Enums;
using HardwareRental.Exceptions;
using HardwareRental.Models;

namespace HardwareRental.Services.HardwareService;

public class HardwareService : IHardwareService
{
    private readonly List<Hardware> _hardware = [];

    public void AddHardware(Hardware hardware)
    {
        _hardware.Add(hardware);
    }

    public Hardware GetHardwareById(int hardwareId)
    {
        return _hardware.FirstOrDefault(hw => hw.Id == hardwareId) 
               ?? throw new RentalNotFoundException(hardwareId);
    }

    public List<Hardware> GetAllHardware()
    {
        return _hardware;
    }

    public List<Hardware> GetAvailableHardware()
    {
        return _hardware.Where(hw => hw.Status == Status.Available).ToList();
    }

    public void SetUnavailable(int hardwareId)
    {
        GetHardwareById(hardwareId).Status = Status.Unavailable;
    }
}