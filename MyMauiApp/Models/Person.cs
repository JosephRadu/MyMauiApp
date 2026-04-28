namespace MyMauiApp.Models;

public class Person
{
    public Guid? Id;
    public string? Name;
    public string? City;

    public Person()
    {
        Id = Guid.NewGuid();
    }
}