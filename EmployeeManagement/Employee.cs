using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement;

public class Employee
{
    [Key]
    public int EnmployeeId { get; set; }
    public string EnmployeeName { get; set; }
}