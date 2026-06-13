using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class UserManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		public CommonLayer.Data.API.Admin.LoginUser Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			var mgrSchools = new ServiceLayer.Nomination.SchoolManager();
			var mgrApplications = new ServiceLayer.Nomination.ApplicationManager();
			switch (credentials.Source)
			{
				case "localhost:27005":
				case "ncsfscholarships.org":
				case "www.ncsfscholarships.org":
				case "staging.ncsfscholarships.org":
					credentials.Source = "Member";
					return mgrUsers.Login(credentials);
				case "localhost:27025":
				case "nomination.ncsfscholarships.org":
				case "nomination-staging.ncsfscholarships.org":
					var user = mgrSchools.Login(credentials);
					if (user != null)
						return user;
					user = mgrApplications.Login(credentials);
					if (user != null)
						return user;
					break;
				case "localhost:27015":
				case "staff.ncsfscholarships.org":
				case "staff-staging.ncsfscholarships.org":
					credentials.Source = "Staff";
					return mgrUsers.Login(credentials);
			}
			throw new Exception("Invalid user");
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="username"></param>
		/// <param name="password"></param>
		/// <returns></returns>
		public void SaveCredentials(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.SaveCredentials(memberSoid, credentials);
		}

		public void CreateUser(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.CreateUser(memberSoid, credentials);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="b64Password"></param>
		public void ChangePassword(string userSoid, string b64Password)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.ChangePassword(userSoid, b64Password);
		}

		/// <summary>
		/// 
		/// </summary>
		public void CreateDefaults()
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.CreateDefaults();
		}

		/// <summary>
		/// 
		/// </summary>
		public void AdjustUsers()
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			mgrUsers.AdjustUsers();
		}

		/// <summary>
		/// 
		/// </summary>
		public void Backup()
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminUser();
			serializer.SerializeCollection();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public void Restore(bool clearExisting)
		{
			var serializer = new ServiceLayer.Serialization.XmlAdminUser();
			serializer.DeserializeCollection(clearExisting);
		}

		#region Backup & Restore
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public CommonLayer.Data.Model.Admin.AdminPackage BackupPackage()
		{
			var package = new CommonLayer.Data.Model.Admin.AdminPackage();
			package.Timestamp = DateTime.UtcNow;
			foreach (var user in GetUserList())
				package.UserList.Add(user);
			return package;
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string DownloadBackup()
		{
			var package = BackupPackage();
			string fileName = $"Package_Admin_{DateTime.UtcNow:yyyy-MM-dd_HH-mm}";
			var exporter = new ServiceLayer.Exporters.JsonDocument(fileName, "Packages");
			exporter.CreateDocument(package);
			return exporter.FileFullName;
		}

		/// <summary>
		/// 
		/// </summary>
		public void ClearAdmin()
		{
			Clear();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="package"></param>
		public void Restore(CommonLayer.Data.Model.Admin.AdminPackage package)
		{
			ClearAdmin();
			foreach (var user in package.UserList)
				SaveUser(user);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		public void ImportPackage(string fileFullName)
		{
			FileInfo file = new FileInfo(fileFullName);
			string json = "{}";
			using (TextReader rdr = file.OpenText())
				json = rdr.ReadToEnd();
			var package = JsonConvert.DeserializeObject<CommonLayer.Data.Model.Admin.AdminPackage>(json);
			Restore(package);
		}

		public List<CommonLayer.Data.API.Admin.User> FindDuplicateUsernames(string username)
		{
			var mgrUsers = new ServiceLayer.Admin.UserManager();
			return mgrUsers.FindDuplicateUsernames(username).ToList();
		}
		#endregion
	}
}
