namespace ExerciseOne;

public class EmployeeRegistry
{
    public readonly HashSet<Employee> Employees = [];
    public int Count => Employees.Count;

    public bool Add(Employee employee)
    {
        return Employees.Add(employee);
    }

    public List<Employee> GetEmployees()
    {
        return [.. Employees];
    }
    
    public bool Remove(Employee employee)
    { 
        return Employees.Contains(employee) && Employees.Remove(employee);
    }
    
    public void Print()
    {
        if (Employees.Count > 0)
        {
            foreach (var employee in Employees)
            {
                Console.WriteLine(employee);
            }
        }
        else Console.WriteLine("The Employee registry is empty.");
    }

    public void Print(StringWriter writer)
    {
        if (Employees.Count > 0)
        {
            foreach (var employee in Employees)
            {
                writer.WriteLine(employee);
            }
        }
        else writer.WriteLine("The Employee registry is empty.");
    }
    
}