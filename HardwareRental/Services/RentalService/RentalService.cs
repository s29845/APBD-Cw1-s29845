using HardwareRental.Enums;
using HardwareRental.Exceptions;
using HardwareRental.Models;

namespace HardwareRental.Services.RentalService;

public class RentalService : IRentalService
{
    private readonly List<Rental> _rentals = [];

    public void Rent(User user, Hardware hardware, DateOnly rentalDate)
    {
        if (hardware.Status != Status.Available)
        {
            throw new HardwareUnavailableException(hardware.Id);
        }
        
        int activeRentalsCount = _rentals.Count(rental => rental.RentedBy.Id == user.Id && rental.Active);
        if (user.MaxConcurrentRentals <= activeRentalsCount)
        {
            throw new TooManyRentalsException(user.Id);
        }
        
        hardware.Status = Status.Rented;
        
        _rentals.Add(new Rental(user, hardware, rentalDate));
    }

    // Returns the penalty in PLN for overdue return.
    public decimal Return(int hardwareId, DateOnly returnDate)
    {
        var rental = _rentals.FirstOrDefault(rental => rental.RentedHardware.Id == hardwareId && rental.Active);

        if (rental is null)
        {
            throw new RentalNotFoundException(hardwareId);
        }

        rental.RealReturnDate = returnDate;
        rental.RentedHardware.Status = Status.Available;

        return rental.ReturnPenaltyInPln(returnDate);
    }

    public List<Rental> GetRentalsOfUser(User user)
    {
        return _rentals.Where(rental => rental.RentedBy.Id == user.Id && rental.Active).ToList();
    }

    public List<Rental> GetOverdueRentals(DateOnly today)
    {
        return _rentals.Where(rental => rental.ReturnOverdue(today)).ToList();
    }

    public List<Rental> GetActiveRentals()
    {
        return _rentals.Where(rental => rental.Active).ToList();
    }
}