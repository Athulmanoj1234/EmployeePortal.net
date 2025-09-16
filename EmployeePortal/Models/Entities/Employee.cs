namespace EmployeePortal.Models.Entities
{
    public class Employee
    {
        public Guid Id { get; set; }  //Guid is considered as unique identifier column in database table
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public decimal? Salary { get; set; }
    } 
}
