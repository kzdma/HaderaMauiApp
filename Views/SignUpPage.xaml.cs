using HaderaMauiApp.ViewModels;

namespace HaderaMauiApp.Views;

public partial class SignUpPage : ContentPage
{
	public SignUpPage()
	{
		InitializeComponent();
		BindingContext = new SignUpPageViewModel(this.Navigation);
	}
}