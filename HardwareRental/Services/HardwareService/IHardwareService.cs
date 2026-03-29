using HardwareRental.Models;

namespace HardwareRental.Services.HardwareService;

public interface IHardwareService
{
    public void AddHardware(Hardware hardware);
    public Hardware GetHardwareById(int hardwareId);
    public List<Hardware> GetAllHardware();
    public List<Hardware> GetAvailableHardware();
    public void SetUnavailable(int hardwareId);
}