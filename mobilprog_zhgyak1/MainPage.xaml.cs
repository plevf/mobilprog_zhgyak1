using CommunityToolkit.Mvvm.Messaging;

namespace mobilprog_zhgyak1
{
    // ez köti össze a XAML-t a ViewModellel
    public partial class MainPage : ContentPage
    {
        // A MainPageViewModel-t automatikusan megkapjuk a MAUI rendszerétől (Dependency Injection)
        public MainPage(MainPageViewModel VM)
        {
            InitializeComponent();
            BindingContext = VM; // INNEN tudja a XAML, hogy hol keresse a Binding-okat!
            VM.LoadFromJson("students.json"); // Induláskor betöltjük a korábban mentett adatokat

            // felugro ablak:
            WeakReferenceMessenger.Default.Register<String>
            (
                this,
                async (r, m) => await Shell.Current.DisplayAlert("Warning", m, "OK")
            );
        }

        // lefut, ha elnavigálunk az oldalról vagy eltűnik
        protected override void OnDisappearing()
        {
            base.OnDisappearing();

            // A BindingContext object típusú, visszaalakítjuk MainPageViewModel-re és meghívjuk a mentést
            (BindingContext as MainPageViewModel).SaveToJson("students.json");
        }
    }
}
