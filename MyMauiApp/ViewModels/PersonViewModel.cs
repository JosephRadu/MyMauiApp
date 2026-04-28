using System.ComponentModel;
using System.Runtime.CompilerServices;
using MyMauiApp.Models;

namespace MyMauiApp.ViewModels;

public class PersonViewModel : INotifyPropertyChanged
{
    private Person _person;

    public Person Person {
        get {
            return _person;
        }
    }

    public Guid? Id {
        get{
            return _person.Id;
        }
    }

    public string? Name {
        get{
            return _person.Name;
        }
    }

    public string? City {
        get{
            return _person.City;
        }
    }


    public PersonViewModel(Person person)
    {
        _person = person;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}