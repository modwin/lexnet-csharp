namespace ExerciseOne
{
    public record Employee(string? Name, decimal? Salary)
    {
        public override string ToString() => $"{Name} (Salary: {Salary})";
    }
}

