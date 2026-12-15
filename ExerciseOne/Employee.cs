namespace ExerciseOne
{
    public class Employee(decimal salary, string name)
    {
        public decimal Salary { get; } = salary;
        public string Name { get; } = name;

        public override string ToString() => $"{Name} (Salary: {Salary})";

    }
}

