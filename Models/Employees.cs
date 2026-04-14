using System.ComponentModel.DataAnnotations;

namespace EmployeeImportTask.Models;

public class Employees
{
  public int Id { get; set; }
  [Required]
  public required string PayrollNumber { get; set; }
  [Required]
  public required string FirstName { get; set; }
  public string? Surname { get; set; }
  public DateOnly DateOfBirth { get; set; }
  public string? TelephoneNumber { get; set; } 
  public string? MobileNumber { get; set; } 
  [Required]
  public required string Address { get; set; }
  public string? Address2 { get; set; }
  [Required]
  public required string Postcode { get; set; }
  [Required]
  [EmailAddress]
  public required string Email { get; set; }
  public DateOnly StartDate { get; set; }
  public Guid ImportBatchId { get; set; }
}
