using HardwareRental.Exceptions;

namespace HardwareRental.Models;

public class Rental(User rentedBy, Hardware rentedHardware, DateOnly rentalDate)
{
    private const int _rentalDays = 14;

    public User RentedBy { get; } = rentedBy;
    public Hardware RentedHardware { get; } = rentedHardware;
    public DateOnly RentalDate { get; } = rentalDate;
    public DateOnly ExpectedReturnDate => RentalDate.AddDays(_rentalDays);

    public DateOnly? RealReturnDate
    {
        get;
        set =>
            field = (!value.HasValue || RentalDate <= value.Value)
                ? value
                : throw new InvalidReturnDateException(RentedBy.Id, RentedHardware.Id, value.Value, RentalDate);
    }

    private int _daysLate(DateOnly today)
    {
        return Math.Max((RealReturnDate ?? today).DayNumber - ExpectedReturnDate.DayNumber, 0);        
    }

    public bool ReturnOverdue(DateOnly today)
    {
        return Active && _daysLate(today) > 0;
    }

    public decimal ReturnPenaltyInPln(DateOnly today)
    {
        return RentedHardware.ReturnPenaltyInPln(_daysLate(today));
    }

    public bool Active => RealReturnDate is null;
}