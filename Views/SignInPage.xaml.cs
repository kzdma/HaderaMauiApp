using HaderaMauiApp.Helpers;
using HaderaMauiApp.Services;
using HaderaMauiApp.ViewModels;

namespace HaderaMauiApp.Views;

public partial class SignInPage : ContentPage
{	
	public SignInPage()
	{
		InitializeComponent();
		BindingContext = new SignInPageViewModel();		
	}

}