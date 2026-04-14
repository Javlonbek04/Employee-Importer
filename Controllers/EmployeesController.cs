using EmployeeImportTask.Models;
using EmployeeImportTask.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeImportTask.Controllers
{
    [Route("employees")]
    public class EmployeesController : Controller
    {
        private readonly EmployeeService _employeeService;
        private readonly CsvImportService _csvImportService;

        public EmployeesController(EmployeeService employeeService, CsvImportService csvImportService)
        {
            _employeeService = employeeService;
            _csvImportService = csvImportService;
        }

        [HttpGet("/")]  // GET /
        public IActionResult Index()
        {
            return View("~/Views/Home/Index.cshtml", new EmployeesPageViewModel());
        }

        [HttpPost("import")]
        public async Task<IActionResult> ImportAsync(IFormFile file, CancellationToken cancellationToken = default)
        {
            var vm = new EmployeesPageViewModel();
            Guid importBatchId = Guid.NewGuid();
            try
            {
                var importedCount = await _csvImportService.ImportAsync(importBatchId: importBatchId, file: file, cancellationToken: cancellationToken);
                vm.Message = $"{importedCount} employees imported successfully.";
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message });
            }
            vm.Employees = await _employeeService.GetEmployeesAsync(importBatchId:importBatchId, cancellationToken : cancellationToken);
            return Json(vm);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] Employees employee, CancellationToken cancellationToken = default)
        {
            if (employee is null)
            {
                return BadRequest(new { Error = "Employee data is required." });
            }

            if (id != employee.Id)
            {
                return BadRequest(new { Error = "Employee ID in the URL does not match the ID in the body." });
            }

            try
            {
                await _employeeService.UpdateEmployeeAsync(employee, cancellationToken);
                
                return Ok(new { Message = "Employee updated successfully." });
            }
            catch (Exception)
            {
                return StatusCode(500, new { Error = "An error occurred while updating the employee." });
            }
        }
    }
}
