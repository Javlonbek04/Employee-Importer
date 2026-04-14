using CsvHelper.Configuration.Attributes;

namespace EmployeeImportTask.Models;

public class EmployeeCsvModel
{
  [Name("Personnel_Records.Payroll_Number")]
  public string PayrollNumber { get; set; } = string.Empty;

  [Name("Personnel_Records.Forenames")]
  public string FirstName { get; set; } = string.Empty;

  [Name("Personnel_Records.Surname")]
  public string Surname { get; set; } = string.Empty;

  [Name("Personnel_Records.Date_of_Birth")]
  public DateOnly DateOfBirth { get; set; }

  [Name("Personnel_Records.Telephone")]
  public string Telephone { get; set; } = string.Empty;

  [Name("Personnel_Records.Mobile")]
  public string Mobile { get; set; } = string.Empty;

  [Name("Personnel_Records.Address")]
  public string Address { get; set; } = string.Empty;

  [Name("Personnel_Records.Address_2")]
  public string Address2 { get; set; } = string.Empty;

  [Name("Personnel_Records.Postcode")]
  public string Postcode { get; set; } = string.Empty;

  [Name("Personnel_Records.EMail_Home")]
  public string EmailHome { get; set; } = string.Empty;

  [Name("Personnel_Records.Start_Date")]
  public DateOnly StartDate { get; set; }
}
