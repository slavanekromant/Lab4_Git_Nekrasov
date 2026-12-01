namespace Lab3_OopClasses;

public abstract class Person(string fullName)
{
    public string FullName { get; } = fullName;
    public abstract string GetInfo();
}

public class Student(string fullName, string group, double averageGrade) : Person(fullName)
{
    public string Group { get; } = group;
    public double AverageGrade { get; } = averageGrade;

    public override string GetInfo() =>
        $"Студент: {FullName}, группа {Group}, средний балл: {AverageGrade:F2}";
}
