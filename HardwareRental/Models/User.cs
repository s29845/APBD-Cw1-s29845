using HardwareRental.Enums;

namespace HardwareRental.Models;

public abstract class User(string fName, string lName)
{
    private static int _nextId = 1;
    public int Id { get; } = _nextId++;

    public string FName { get; set; } = fName;
    public string LName { get; set; } = lName;

    public abstract UserType UserType { get; }
    public abstract uint MaxConcurrentRentals { get; }
}

public class Student(string fName, string lName) : User(fName, lName)
{
    public override UserType UserType => UserType.Student;
    public override uint MaxConcurrentRentals => 2;
}

public class Employee(string fName, string lName) : User(fName, lName)
{
    public override UserType UserType => UserType.Employee;
    public override uint MaxConcurrentRentals => 5;
}