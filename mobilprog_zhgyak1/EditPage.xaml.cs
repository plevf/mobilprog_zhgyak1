namespace mobilprog_zhgyak1;

public partial class EditPage : ContentPage
{
	public EditPage(EditPageViewModel VM)
	{
		InitializeComponent();
		BindingContext = VM;
	}
}