public class Program
{
    public static void Main()
    {
        var izaya = new Student("Izaya", 'A');
        izaya.Greet("Jaron");
    }
}

public class Student
{
    public string Name { get; set; } = string.Empty;
    public char Grade { get; set; }

    public Student(string name, char grade)
    {
        Name = name;
        Grade = grade;
    }

    public void Greet(string name)
    {
        Console.WriteLine($"Hello {name}! I am {Name} and I currently have a {Grade} in class");
    }
}