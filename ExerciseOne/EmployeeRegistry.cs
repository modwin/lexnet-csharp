namespace ExerciseOne;

public class EmployeeRegistry
{
    private readonly List<Employee> _employees = [];

    public IReadOnlyList<Employee> Employees => _employees;
    public int Count => _employees.Count;

    public void Add(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        _employees.Add(employee);
    }

    public List<Employee> GetEmployees()
    {
        return [.. _employees];
    }

    public bool Remove(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee);
        return _employees.Remove(employee);
    }

    public void Print()
    {
        Print(Console.Out);
    }

    public void Print(TextWriter writer)
    {
        ArgumentNullException.ThrowIfNull(writer);

        if (_employees.Count == 0)
        {
            writer.WriteLine("The employee registry is empty.");
            return;
        }

        foreach (var employee in _employees)
        {
            writer.WriteLine(employee);
        }
    }
}