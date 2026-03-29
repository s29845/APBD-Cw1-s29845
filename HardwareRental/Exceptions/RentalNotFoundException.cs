namespace HardwareRental.Exceptions;

public class RentalNotFoundException(int hardwareId) 
    : Exception($"Rental of hardware with id {hardwareId} not found.");