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
        }
    }
}
