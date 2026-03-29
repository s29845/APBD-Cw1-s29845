using HardwareRental.Models;

namespace HardwareRental.Services.RentalService;

public interface IRentalService
{
    public void Rent(User user, Hardware hardware, DateOnly rentalDate);
    // Returns the penalty for overdue return.
    public decimal Return(int hardwareId, DateOnly returnDate);
    public List<Rental> GetRentalsOfUser(User user);
    public List<Rental> GetOverdueRentals(DateOnly today);
    public List<Rental> GetActiveRentals();
}