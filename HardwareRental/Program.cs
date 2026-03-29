using System.Diagnostics;
using HardwareRental.Enums;
using HardwareRental.Models;
using HardwareRental.Services.HardwareService;
using HardwareRental.Services.RentalService;
using HardwareRental.Services.UserService;

var laptop1 = new Laptop("Lenovo", "Carbon X1 Gen 14", "Debian 13", KeyboardLayout.ANSI);
var laptop2 = new Laptop("Apple", "Macbook Air 2026", "macOS 26", KeyboardLayout.ANSI);

var projector1 = new Projector("Samsung", "The Freestyle Gen 2", new Resolution(1920, 1080), 230);
var projector2 = new Projector("Epson", "EH-TW840", new Resolution(1920, 1080), 4000);

var camera1 = new Camera("Nikon", "Z8", 3231, LensMount.NikonZ);
var camera2 = new Camera("Canon", "EOS 5D Mark IV", 5670, LensMount.CanonEf);

var employee1 = new Employee("Joseph", "Fourier");
var employee2 = new Employee("Carl", "Gauss");

var student1 = new Student("Johann", "Dirichlet");
var student2 = new Student("Richard", "Dedekind");

IUserService userService = new UserService();
IHardwareService hardwareService = new HardwareService();
IRentalService rentalService = new RentalService();

hardwareService.AddHardware(laptop1);
hardwareService.AddHardware(laptop2);
hardwareService.AddHardware(projector1);
hardwareService.AddHardware(projector2);
hardwareService.AddHardware(camera1);
hardwareService.AddHardware(camera2);

userService.AddUser(employee1);
userService.AddUser(employee2);
userService.AddUser(student1);
userService.AddUser(student2);

var today = DateOnly.FromDateTime(DateTime.Now);

rentalService.Rent(student1, laptop1, today);
rentalService.Rent(student1, camera1, today);
rentalService.Rent(employee1, laptop2, today);

// Attempt to rent hardware that is already rented.
try
{
    rentalService.Rent(employee2, laptop1, today);
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

// Attempt to rent over the limit.
try
{
    rentalService.Rent(student1, projector1, today);
}
catch (Exception e)
{
    Console.WriteLine(e.Message);
}

decimal penalty = rentalService.Return(camera1.Id, today.AddDays(1));
Console.WriteLine($"Returned on time. Penalty: {penalty} PLN.");

penalty = rentalService.Return(laptop1.Id, today.AddDays(30));
Console.WriteLine($"Returned after due date. Penalty: {penalty} PLN.");

Console.WriteLine();
Console.WriteLine("End summary:");
Console.WriteLine($"Total count of hardware: {hardwareService.GetAllHardware().Count}");
Console.WriteLine($"Total count of available hardware: {hardwareService.GetAvailableHardware().Count}");
Console.WriteLine($"Active rentals: {rentalService.GetActiveRentals().Count}");
Console.WriteLine($"Rentals overdue: {rentalService.GetOverdueRentals(today.AddDays(30)).Count}");
Console.WriteLine($"Users: {userService.GetUsers().Count}");
