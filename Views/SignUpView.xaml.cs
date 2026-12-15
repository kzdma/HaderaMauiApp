using HaderaMauiApp.ViewModels;

namespace HaderaMauiApp.Views;

public partial class SignUpView : ContentPage
{
	public SignUpView()
	{
		InitializeComponent();
		BindingContext = new SignUpViewModel();
	}
}