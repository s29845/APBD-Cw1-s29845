namespace HardwareRental.Exceptions;

public class InvalidReturnDateException(int hardwareId, int userId, DateOnly returnDate, DateOnly rentalDate) 
    : Exception($"Hardware with id {hardwareId} was rented by user with id {userId} on {rentalDate}, so it cannot be returned on {returnDate}, which would be before the rental date.");