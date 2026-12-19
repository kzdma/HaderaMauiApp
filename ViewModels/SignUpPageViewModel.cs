using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using HaderaMauiApp.Helpers;
using HaderaMauiApp.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HaderaMauiApp.ViewModels
{
	public partial class SignUpPageViewModel : ObservableObject
	{
		#region Fields
		private string? _firstName;
		private string? _lastName;
		private string? _email;
		private string? _password;
		private string? _mobile;

		[ObservableProperty] private string? _mobilePrefDefault;
		[ObservableProperty] private bool _entryAsPassword;
		[ObservableProperty] private bool _errorMessageVisible;
		[ObservableProperty] private string? _passwordIconCode;
		[ObservableProperty] private string? _errorSignUpMessage;

		private AppUser? _user;
		private readonly INavigation _navigation;
		public ObservableCollection<string> MPrefs { get; } = ["051", "052", "053", "054", "055", "057", "058"];
		#endregion

		#region Properties		
		public string? FirstName
		{
			get => _firstName;
			set
			{
				if (_firstName != value)
				{
					_firstName = value;
					OnPropertyChanged();
					(SignUpCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		public string? LastName
		{
			get => _lastName;
			set
			{
				if (_lastName != value)
				{
					_lastName = value;
					OnPropertyChanged();
					(SignUpCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		public string? UserEmail
		{
			get => _email;
			set
			{
				if (_email != value)
				{
					_email = value;
					OnPropertyChanged();
					(SignUpCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		public string? UserPassword
		{
			get => _password;
			set
			{
				if (_password != value)
				{
					_password = value;
					OnPropertyChanged();
					(SignUpCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		public string? UserMobile
		{
			get => _mobile;
			set
			{
				if (_mobile != value)
				{
					_mobile = value;
					OnPropertyChanged();
					(SignUpCommand as Command)!.ChangeCanExecute();
				}
			}
		}
		#endregion

		#region Commands	
		public ICommand SignUpCommand { get; }
		public ICommand GoToSignInCommand { get; }

		#endregion

		public SignUpPageViewModel(INavigation navigation)
		{
			_navigation = navigation;
			EntryAsPassword = true;
			PasswordIconCode = FontHelper.OPEN_EYE_ICON;
			MobilePrefDefault = "052";

			GoToSignInCommand = new Command(NavigateToSignIn);
			SignUpCommand = new Command(SignUpClicked, IsEmptyValidate);
		}

		private async void NavigateToSignIn()
		{
			await _navigation.PopAsync();
		}		

		private async void SignUpClicked()
		{

			//_user = new AppUser
			//{
			//	Id = 0,
			//	FirstName = FirstName,
			//	LastName = LastName,
			//	UEmail = UserEmail,
			//	UPassword = UserPassword,
			//	UMobile = Mobile,
			//	UBDate = DateTime.Now, // Assuming current date for birthdate
			//	RegDate = DateTime.Now,
			//	ImageBase64 = UserImageBase64, // Use the base64 string of the user image
			//	IsAdmin = false, // Default to false for regular users
			//	Gradients = new List<UGradient>()
			//};

			await Toast.Make($"Register new user!", ToastDuration.Short, 14).Show();

			//Go to main page after successful registration

		}

		[RelayCommand]
		private void ShowPassword()
		{
			if (EntryAsPassword)
				PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
			else
				PasswordIconCode = FontHelper.OPEN_EYE_ICON;

			EntryAsPassword = !EntryAsPassword;
		}

		#region Validation Methods
		private bool IsEmptyValidate()
		{		
			// Check if any of the required fields are empty
			return !(string.IsNullOrWhiteSpace(FirstName) ||
				   string.IsNullOrWhiteSpace(LastName) ||
				   string.IsNullOrWhiteSpace(UserEmail) ||
				   string.IsNullOrWhiteSpace(UserPassword) ||
				   string.IsNullOrWhiteSpace(UserMobile));
		}
		//private async Task<bool> Validate()
		//{
		//	var firstNameValid = ValidUserFirstName();
		//	var lastNameValid = ValidUserLastName();
		//	var emailValid = ValidUserEmail();
		//	var passwordValid = ValidPassword();
		//	var mobileValid = ValidMobile();

		//	return firstNameValid && lastNameValid && emailValid && passwordValid && mobileValid;
		//}
		//private bool ValidUserFirstName()
		//{
		//	if (FirstName!.Length < 2)
		//	{
		//		ErrorSignUpMessage = "First name must be at list 2 characters long";
		//		return false;
		//	}
		//	return true;
		//}
		//private bool ValidUserLastName()
		//{
		//	if (LastName!.Length < 2)
		//	{
		//		ErrorSignUpMessage = "Last name must be at list 2 characters long";
		//		return false;
		//	}
		//	return true;
		//}
		//private bool ValidUserEmail()
		//{
		//	string[] validTlds = { "com", "net", "org", "edu", "gov", "co", "io", "ai" };
		//	var domainParts = UserEmail!.Split('@').Last().Split('.');
		//	var tld = domainParts.Last().ToLower();

		//	var pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$";

		//	return Regex.IsMatch(UserEmail, pattern, RegexOptions.IgnoreCase) && validTlds.Contains(tld);
		//}
		//private bool ValidPassword()
		//{
		//	if (UserPassword!.Length < 6)
		//	{
		//		ErrorSignUpMessage = "Password must be at least 6 characters long";
		//		return false;
		//	}
		//	return true;
		//}
		//private bool ValidMobile()
		//{
		//	if (UserMobile!.Length != 10)
		//	{
		//		ErrorSignUpMessage = "Mobile must be 10 characters long";
		//		return false;
		//	}
		//	return true;
		//}
		#endregion
	}
}
