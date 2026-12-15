namespace ExerciseOne;

public record Employee
{
    public Employee(string name, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name cannot be blank.", nameof(name));

        if (salary < 0)
            throw new ArgumentOutOfRangeException(nameof(salary), "Salary cannot be negative.");

        Name = name.Trim();
        Salary = salary;
    }

    public string Name { get; init; }
    public decimal Salary { get; init; }

    public override string ToString() => $"{Name} (Salary: {Salary})";
}

