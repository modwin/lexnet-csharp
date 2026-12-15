namespace ExerciseOne;

internal class Program
{
    private static void Main()
    {
        var registry = new EmployeeRegistry();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Add employee");
            Console.WriteLine("2. Print employees");
            Console.WriteLine("3. Exit");
            Console.Write("Choose: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    AddEmployee(registry);
                    break;
                case "2":
                    registry.Print();
                    break;
                case "3":
                    return;
                default:
                    Console.WriteLine("Please choose 1, 2 or 3.");
                    break;
            }
        }
    }

    private static void AddEmployee(EmployeeRegistry registry)
    {
        Console.Write("Name: ");
        var name = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Name cannot be empty.");
            return;
        }

        Console.Write("Salary: ");
        var salaryInput = Console.ReadLine();

        if (!decimal.TryParse(salaryInput, out var salary) || salary < 0)
        {
            Console.WriteLine("Please enter a valid, non-negative salary.");
            return;
        }

        registry.Add(new Employee(name, salary));
        Console.WriteLine("Employee added.");
    }
}