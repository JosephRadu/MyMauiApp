using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Views;

namespace MyMauiApp.ViewModels;
public class PersonPageViewModel : INotifyPropertyChanged, IQueryAttributable
{    
    private Person? person; //TODO: CHANGE THIS TO VIEWMODEL
    public Person? Person
    {
        set{
            person = value;
            OnPropertyChanged("Name"); 
            OnPropertyChanged("MainContact"); 
        }
        get{
            return person;
        }
    }

    private List<Person>? ExistingPersons;

    private string? personId;
    public string? PersonId {
        set
        {
            LoadSite(value);
            personId = value;
            OnPropertyChanged("PersonId"); 
        }
        get
        {
            return personId;
        }

    }
    private string? errorMessage;
    public string? ErrorMessage {
        set
        {
            errorMessage = value;
            OnPropertyChanged("ErrorMessage"); 
            HasError = !string.IsNullOrEmpty(value);
            OnPropertyChanged("HasError"); 
        }
        get{
            return errorMessage;
        }
    }

    public bool HasError { get; set;}
    public bool HasNoError { get {return !HasError;} set;}
    public string Title {
        get {
            if (string.IsNullOrEmpty(personId)){
                return "Add Person";
            }else{
                return "Edit Person";
            }
        }
    }

    public bool ExistingPerson {
        get {
            return !string.IsNullOrEmpty(personId);
        } 
    }

    public bool NewPerson {
        get {
            return string.IsNullOrEmpty(personId);
        } 
    }

    private string? name;
    public string? Name {

        get{
            return name;
        }
        set{
            name = value;
            Validate(true);
            OnPropertyChanged("Name"); 
        }
    }
    private string? city;
    public string? City {
        get{
            return city;
        }
        set{
            city = value;
            Validate(true);
            OnPropertyChanged("City"); 
        }
    }

    public ICommand? SubmitCommand {get; private set;}
    public ICommand? CancelCommand {get; private set;}

    public bool Validate(bool updateButtons = false)
    {
        string errorMessage = string.Empty;

        if (string.IsNullOrEmpty(Name)){
            errorMessage = "Name is required.";
        }
        if (string.IsNullOrEmpty(City)){
            errorMessage = "City is required.";
        }

        if (ExistingPersons != null){
            if (ExistingPersons.Any(person => string.Equals(person.Name, Name, StringComparison.OrdinalIgnoreCase) && person.Id.ToString() != PersonId)){
                errorMessage = "A person with that name already exists.";
            }
        }

        ErrorMessage = errorMessage;
        if (updateButtons){
            (SubmitCommand as Command).ChangeCanExecute();
        }
        return string.IsNullOrEmpty(errorMessage);
    }

    void IQueryAttributable.ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("site", out var site))
        {
            Person = (Person)site;
            PersonId = Person.Id.ToString();
        }else{
            Person = new Person();
            PersonId = string.Empty;
        }

        if (query.TryGetValue("existingSites", out var sites))
        {
            ExistingPersons = (List<Person>)sites;
        }
    }
    public PersonPageViewModel()
    {

        SubmitCommand = new Command(
            execute: async () =>
            {

                Person person = new(){ Name = Name, City = City, Id = Guid.NewGuid()};
                if (ExistingPerson && PersonId != null){
                    person.Id = new Guid(PersonId); // retain site id, we updated the record
                }

                var navigationParameter = new Dictionary<string, object> {{ "person", person}};
                await Shell.Current.GoToAsync($"//{nameof(MainPage)}", navigationParameter);
            },
            canExecute: () =>
            {
                return Validate();
            }
        );

        CancelCommand = new Command(
            execute: async () =>
            {
                 await Shell.Current.GoToAsync($"//{nameof(MainPage)}");
            }
        );

    }
    public event PropertyChangedEventHandler? PropertyChanged;

    void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    void LoadSite(string id)
    {
        Console.WriteLine(id);
    }
}