using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using employee.Data;
using employee.Models;

namespace EmployeeCrudApi.Controllers;

[ApiController]
[Route("api/Empolyee")]
public class EmployeesController : ControllerBase
{
    private readonly AppDbContext _context;

    public EmployeesController(AppDbContext context)
    {
        _context = context;
    }

    // GET ALL
    [HttpGet]
    public async Task<IActionResult> GetEmployees()
    {
        var employees = await _context.employees.ToListAsync();
        return Ok(employees);
    }

    // GET BY ID
    [HttpGet("{id}")]
    public async Task<IActionResult> GetEmployee(int id)
    {
        var employee = await _context.employees.FindAsync(id);

        if (employee == null)
            return NotFound();

        return Ok(employee);
    }

    // CREATE
    [HttpPost]
    public async Task<IActionResult> CreateEmployee(Employee employee)
    {
        
        _context.employees.Add(employee);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetEmployee),
            new { id = employee.EmployeeId },
            employee);
    }

    // UPDATE
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateEmployee(
        int id,
        Employee updatedEmployee)
    {
        var employee = await _context.employees.FindAsync(id);

        if (employee == null)
            return NotFound();

        employee.EmployeeName = updatedEmployee.EmployeeName;
        employee.Designation = updatedEmployee.Designation;
        employee.Department = updatedEmployee.Department;
        employee.Salary = updatedEmployee.Salary;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteEmployee(int id)
    {
        var employee = await _context.employees.FindAsync(id);

        if (employee == null)
            return NotFound();

        _context.employees.Remove(employee);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}