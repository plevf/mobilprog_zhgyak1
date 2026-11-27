namespace mobilprog_zhgyak1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // ha valaki az "edit" címre navigál, nyissa meg az EditPage-et!
            Routing.RegisterRoute("edit", typeof(EditPage));
        }
    }
}
