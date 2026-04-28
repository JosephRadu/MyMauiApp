using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using MyMauiApp.Models;
using MyMauiApp.Views;

namespace MyMauiApp.ViewModels;
public class MainPageViewModel : INotifyPropertyChanged, IQueryAttributable
{
    public event PropertyChangedEventHandler? PropertyChanged;

    public ICommand? CreateOrEditPersonCommand {get; private set;}
    public ICommand? DeletePersonCommand {get; private set;}
    
    public ObservableCollection<PersonViewModel> Persons {get; set;}
    public MainPageViewModel()
    {
        Persons = new ObservableCollection<PersonViewModel>
        {
            new PersonViewModel(new Person { Name = "Joseph Radu", City = "Leicester"}),
        };

        CreateOrEditPersonCommand = new Command<Guid?>(
            execute: async (Guid? id) =>
            {

                List<Person> persons = new List<Person>();
                foreach( var personViewModel in Persons){
                    persons.Add(new Person(){
                        Name = personViewModel.Name,
                        City = personViewModel.City,
                        Id = personViewModel.Id    
                    });
                }


                var navigationParameter = new Dictionary<string, object>();
                navigationParameter.Add("existingPersons", persons.ToList());
                if (id != null) // Creating new site
                {
                    navigationParameter.Add("site", persons.First(s => s.Id == id));
                }
                await Shell.Current.GoToAsync($"//{nameof(PersonPage)}", navigationParameter);
            },
            canExecute: (Guid? id) =>
            {
                return true;
            }
        );

        DeletePersonCommand = new Command<Guid?>(
            execute: (Guid? id) =>
            {
                var personToRemove = Persons.FirstOrDefault(person => person.Id == id);
                if (personToRemove != null){
                    // TODO: A confirmation to delete the site
                    Persons.Remove(personToRemove);
                }
            },
            canExecute: (Guid? id) =>
            {
                return true;
            }
        );
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        throw new NotImplementedException();
    }

    void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}