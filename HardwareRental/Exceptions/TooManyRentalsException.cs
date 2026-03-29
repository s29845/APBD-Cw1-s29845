namespace HardwareRental.Exceptions;

public class TooManyRentalsException(int userId) 
    : Exception($"There are too many active rentals for user with id {userId}.");