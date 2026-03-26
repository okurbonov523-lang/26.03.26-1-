public class Person
{
    public string Name { get; set; }
    public Person(string name)
    {
        Name = name;
    }
    public override string ToString()
    {
        return $"The name of the person is {Name}.";
    }
}

public class Student : Person
{
    public Student(string name) : base(name){}
    public void Study()
    {
        System.Console.WriteLine($"The {Name} is studying.");
    }
}

public class Teacher : Person
{
    public Teacher(string name) : base(name){}
    public void Explain()
    {
        System.Console.WriteLine($"The {Name} is explaining.    ");
    }
}