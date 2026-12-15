using CommunityToolkit.Mvvm.ComponentModel;
using HaderaMauiApp.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HaderaMauiApp.ViewModels
{
    public partial class AppShellViewModel : ObservableObject
    {
		public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }
		public ICommand LogoutCommand { get; }
		public AppShellViewModel()
		{
			LogoutCommand = new Command(Logout);
		}
		private async void Logout(object obj)
		{
			(App.Current as App)!.CurrentUser = null;
			OnPropertyChanged(nameof(IsAdmin));
			Application.Current.Windows[0].Page = new NavigationPage(new SignInPage());
		}
	}
}
