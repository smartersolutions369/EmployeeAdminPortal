namespace EmployeeAdminPortal.Models.Entities
{
    public class Employee
    {
        private decimal? salary;

        //Global unique identifier
        public Guid Id  { get; set; }
        public required string? Name { get; set; }
        public required string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal? Salary { get => salary; set => salary = value; }

    }
}
