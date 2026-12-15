using HaderaMauiApp.ViewModels;
using HaderaMauiApp.Views;

namespace HaderaMauiApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

			BindingContext = new AppShellViewModel();
			Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
			Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
		}
    }
}
