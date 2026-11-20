using HaderaMauiApp.Helpers;
using HaderaMauiApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace HaderaMauiApp.ViewModels
{
	public class SignInPageViewModel : ViewModelBase
	{
		#region Properties
		private bool _debugMode => true;
		private string? _userName;
		private string? _password;
		private bool _entryAsPassword;
		private DBMokup? _db;
		private string? _messageText;
		private bool _isSignInMessageVisible;
		private Color? _messageColor;
		private string? _iconPasswordButton;

		public string IconPasswordButton
		{
			get { return _iconPasswordButton; }
			set
			{
				if (value != _iconPasswordButton)
				{
					_iconPasswordButton = value;
					OnPropertyChanged();
				}
			}
		}
		public string MessageText
		{
			get { return _messageText; }
			set
			{
				if (_messageText != value)
				{
					_messageText = value;
					OnPropertyChanged();
				}
			}
		}
		public bool IsSignInButtonEnabled
		{
			get => !(string.IsNullOrEmpty(UserName) ||
						string.IsNullOrEmpty(UserPassword));
		}
		public bool EntryAsPassword
		{
			get { return _entryAsPassword; }
			set
			{
				if (_entryAsPassword != value)
				{
					_entryAsPassword = value;
					OnPropertyChanged();
				}
			}
		}
		public string UserName
		{
			get { return _userName; }
			set
			{
				if (value != _userName)
				{
					_userName = value;
					OnPropertyChanged();
					OnPropertyChanged(nameof(IsSignInButtonEnabled));
				}
			}
		}
		public string UserPassword
		{
			get { return _password; }
			set
			{
				if (value != _password)
				{
					_password = value;
					OnPropertyChanged();
					OnPropertyChanged(nameof(IsSignInButtonEnabled));
				}
			}
		}
		public bool IsSignInMessageVisible
		{
			get { return _isSignInMessageVisible; }
			set
			{
				if (value != _isSignInMessageVisible)
				{
					_isSignInMessageVisible = value;
					OnPropertyChanged();
				}
			}
		}
		public Color MessageColor
		{
			get { return _messageColor; }
			set
			{
				if (value != _messageColor)
				{
					_messageColor = value;
					OnPropertyChanged();
				}
			}
		}

		public ICommand ShowPasswordCommand { get; }
		public ICommand SignInCommand { get; }

		#endregion

		public SignInPageViewModel()
		{
			EntryAsPassword = true;
			IsSignInMessageVisible = false;
			IconPasswordButton = FontHelper.OPEN_EYE_ICON;

			_db = new DBMokup();

			ShowPasswordCommand = new Command(TogglePasswordButtonClick);
			SignInCommand = new Command(OnSignInButtonClick);

			if (_debugMode)
			{
				UserName = "admin@mail.com";
				UserPassword = "admin";
			}
		}

		public void TogglePasswordButtonClick()
		{
			if (!EntryAsPassword)
				IconPasswordButton = FontHelper.OPEN_EYE_ICON;
			else
				IconPasswordButton = FontHelper.CLOSED_EYE_ICON;

			EntryAsPassword = !EntryAsPassword;
		}

		private void OnSignInButtonClick()
		{
			IsSignInMessageVisible = true;
			if (_db.isExist(UserName, UserPassword))
			{
				MessageColor = Colors.Green;
				MessageText = "התחברות הצליחה";

				//Navigate to MainPage
			}
			else
			{
				MessageColor = Colors.Red;
				MessageText = "שגיאת התחברות";
			}
		}

	}
}
