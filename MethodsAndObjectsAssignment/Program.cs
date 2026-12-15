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
            // Refer to the Employee through the interface.
            IQuittable quittableEmployee = employee;
            // Call the Quit method through the interface reference.
            quittableEmployee.Quit();
        }
    }
}
