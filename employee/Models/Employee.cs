namespace employee.Models;

public class Employee
{
    public int EmployeeId { get; set; }
    public string? EmployeeName { get; set; }
    public string? Designation { get; set; }
    public string? Department { get; set; }
    public decimal Salary { get; set; }
}