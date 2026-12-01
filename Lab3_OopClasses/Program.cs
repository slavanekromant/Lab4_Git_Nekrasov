namespace Lab3_OopClasses;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Лабораторная работа №3: ООП и наследование (Некрасов) ===");
        Person[] people =
        [
            new Student("Некрасов", "ИС-21", 4.85),
            new Student("Долгополов Владислав", "ИС-21", 4.70),
            new Teacher("Иванов И.И.", "Системы контроля версий")
        ];

        foreach (var person in people)
        {
            Console.WriteLine(person.GetInfo());
        }
    }
}
