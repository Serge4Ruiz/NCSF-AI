using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Admin;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.DataAccessLayer.Admin
{
	public partial class UserManager
	{
		public IEnumerable<User> GetUserList()
		{
			var db = new UserDB();
			foreach (var user in db.GetDocuments())
				yield return user.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new UserDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<User> GetUserList(int pageSize, int pageNumber)
		{
			var db = new UserDB();
			foreach (var user in db.GetDocuments(pageSize, pageNumber))
				yield return user.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> Search(CommonLayer.Data.Filter.Admin.User filter)
		{
			var db = new UserDB();
			return db.Search(filter);
		}

		public User GetUser(string soid)
		{
			var db = new UserDB();
			return db.GetUser(soid);
		}

		public string SaveUser(User user, string userSoid, string userName)
		{
			var db = new UserDB();
			return db.SaveUser(user, userSoid, userName);
		}

		public void DeleteUser(string soid)
		{
			var db = new UserDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Admin.UserDB();
			mgr.Clear();
		}
	}
}
