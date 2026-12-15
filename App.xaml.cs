using HaderaMauiApp.Models;
using HaderaMauiApp.Views;

namespace HaderaMauiApp
{
    public partial class App : Application
    {
		public AppUser? CurrentUser { get; set; } = null;
		public bool DebugMode { get; set; } = true; // Set to false for production

		public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
			var navPage = new NavigationPage(new SignInPage());
			return new Window(navPage);
		}
    }
} 