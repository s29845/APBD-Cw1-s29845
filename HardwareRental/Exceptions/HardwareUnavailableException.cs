namespace HardwareRental.Exceptions;

public class HardwareUnavailableException(int hardwareId) 
    : Exception($"Hardware with id {hardwareId} is unavailable.");