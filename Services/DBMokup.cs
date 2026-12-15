
using HaderaMauiApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HaderaMauiApp.Services
{
	public class DBMokup
	{
		private List<AppUser> _users = new List<AppUser>();

		public DBMokup()
		{
			_users.Add(new AppUser { UserEmail = "admin@mail.com", UserPassword = "admin", IsAdmin=true });
			_users.Add(new AppUser { UserEmail = "user1@mail.com", UserPassword = "12345" });
			_users.Add(new AppUser { UserEmail = "user2@mail.com", UserPassword = "12345" });
		}
		public bool isExist(string uEmail, string uPass)
		{
			return _users.Any(u => u.UserEmail == uEmail && u.UserPassword == uPass);
		}

		public AppUser? GetUser(string userName, string userPassword)
		{
			return _users.FirstOrDefault(u => u.UserEmail == userName &&
											  u.UserPassword == userPassword);
		}
	}
}
