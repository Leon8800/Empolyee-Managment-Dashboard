namespace Empolyee_Managment_Dashboard.Services
{
    public class Employee
    {
        private static int _nextId = 1;

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string Department { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        public Employee()
        {
            Id = _nextId++;
        }
    }
}