class Employee
{
    public int Id { get; set;}
    public string Name {get; set;}
    public int Age {get; set;}
    public decimal Salary {get; set;}

    public Employee(int id, string name, int age, decimal salary)
    {
        Id = id;
        Name = name;
        Age = age;
        Salary = salary;
    }

    public void ShowInformation()
    {
        Console.WriteLine($"ID: {Id}");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Age: {Age}");
        Console.WriteLine($"Salary: {Salary}");
    }
}
