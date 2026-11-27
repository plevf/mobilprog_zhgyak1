using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace mobilprog_zhgyak1
{
    // A [QueryProperty] mondja meg a MAUI navigációnak:
    // "Ha navigációkor érkezik egy 'student' nevű csomag, tedd bele az EditedStudent tulajdonságba!"
    [QueryProperty(nameof(EditedStudent), "student")]
    public partial class EditPageViewModel : ObservableObject
    {
        [ObservableProperty]
        Student editedStudent;

        // FIGYELEM! Ha a metódus neve Async-re végződik (SaveAsync), a [RelayCommand] levágja róla az "Async"-et, tehát a XAML-ben "SaveCommand" néven érjük el!
        [RelayCommand]
        async Task SaveAsync()
        {
            // A ".." azt jelenti: menj vissza egy oldalt (vissza a MainPage-re).
            // Közben egy csomagban (ShellNavigationQueryParameters) visszaküldjük a szerkesztett hallgatót
            // "editedStudent" kulcsnévvel!
            await Shell.Current.GoToAsync("..", new ShellNavigationQueryParameters()
            {
                {"editedStudent", EditedStudent}
            }); // )!!
        }
    }
}