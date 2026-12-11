namespace MethodsAndObjectsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create an employee and initialize its properties.
            Employee employee = new Employee
            {
                FirstName = "Sample",
                LastName = "Student",
                Id = 1
            };

            // Call the method inherited from Person.
            employee.SayName();
        }
    }
}
