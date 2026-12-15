namespace MethodsAndObjectsAssignment
{
    // Inherit from Person and implement IQuittable.
    public class Employee : Person, IQuittable
    {
        // Store the employee's identification number.
        public int Id { get; set; }

        // Implement the interface's Quit method.
        public void Quit()
        {
            System.Console.WriteLine(
                $"{FirstName} {LastName} has quit the job.");
        }
    }
}