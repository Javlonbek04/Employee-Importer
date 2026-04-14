using EmployeeImportTask.Data;
using EmployeeImportTask.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeImportTask.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
  protected readonly AppDbContext _context;
  public EmployeeRepository(AppDbContext context)
  {
    _context = context;
  }
  public async Task AddRangeAsync(List<Employees> employees, CancellationToken cancellationToken = default)
  {
    var incomingEmails = employees.Select(e => e.Email).ToHashSet();
    var existingEmails = await _context.Employees
        .Where(e => incomingEmails.Contains(e.Email))
        .Select(e => e.Email)
        .ToHashSetAsync(cancellationToken);

    var newEmployees = employees.Where(e => !existingEmails.Contains(e.Email)).ToList();
    if (newEmployees.Count > 0)
    {
        await _context.Employees.AddRangeAsync(newEmployees, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }
  }

  public async Task<List<Employees>> GetAllAsync(
    Guid importBatchId,
    CancellationToken cancellationToken = default
  )
  {
    return await _context.Employees
        .Where(e => e.ImportBatchId == importBatchId)
        .ToListAsync(cancellationToken);
  }

  public Task UpdateAsync(Employees employee, CancellationToken cancellationToken = default)
  {
    _context.Employees.Update(employee);
    return _context.SaveChangesAsync(cancellationToken);
  }
}

