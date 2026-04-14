using CsvHelper;
using CsvHelper.Configuration;
using EmployeeImportTask.Models;
using System.Globalization;

namespace EmployeeImportTask.Services;

public class CsvImportService
{
  private readonly EmployeeService _employeeService;

    public CsvImportService(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public async Task<int> ImportAsync(Guid importBatchId, IFormFile file, CancellationToken cancellationToken = default)
    {
        if (file == null || file.Length == 0)
        {
            throw new ArgumentException("Please select a valid CSV file.");
        }

        using var stream = file.OpenReadStream();
        using var reader = new StreamReader(stream);

        var config = new CsvConfiguration(new System.Globalization.CultureInfo("en-GB"))
        {
            HasHeaderRecord = true,
            MissingFieldFound = null,
            HeaderValidated = null,
            TrimOptions = TrimOptions.Trim
        };

        using var csv = new CsvReader(reader, config);

        var records = csv.GetRecords<EmployeeCsvModel>().ToList();

        var employees = new List<Employees>();

        foreach (var record in records)
        {
            if (
              string.IsNullOrWhiteSpace(record.FirstName) 
              || string.IsNullOrWhiteSpace(record.EmailHome) 
              || string.IsNullOrWhiteSpace(record.PayrollNumber)
              || string.IsNullOrWhiteSpace(record.Address)
              || string.IsNullOrWhiteSpace(record.Postcode)
            )
            {
                continue;
            }

            employees.Add(new Employees
            {
                PayrollNumber = record.PayrollNumber.Trim(),
                FirstName = record.FirstName.Trim(),
                Surname = string.IsNullOrWhiteSpace(record.Surname) ? null : record.Surname.Trim(),
                DateOfBirth = record.DateOfBirth,
                TelephoneNumber = string.IsNullOrWhiteSpace(record.Telephone) ? null : record.Telephone.Trim(),
                MobileNumber = string.IsNullOrWhiteSpace(record.Mobile) ? null : record.Mobile.Trim(),
                Address = record.Address.Trim(),
                Address2 = string.IsNullOrWhiteSpace(record.Address2) ? null : record.Address2.Trim(),
                Postcode = record.Postcode.Trim(),
                Email = record.EmailHome.Trim(),
                StartDate = record.StartDate,
                ImportBatchId = importBatchId
            });
        }

        if (employees.Count > 0)
        {
            await _employeeService.AddEmployeesAsync(employees, cancellationToken);
        }

        return employees.Count;
    }
}