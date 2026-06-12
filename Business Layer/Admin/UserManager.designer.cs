using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class UserManager
	{
		public IEnumerable<User> GetUserList()
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.GetUserList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.GetDocumentCount();
		}

		public List<User> GetUserList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetUserList().ToList();
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.GetUserList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> Search(CommonLayer.Data.Filter.Admin.User filter)
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.Search(filter);
		}

		public User GetUser(string soid)
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.GetUser(soid);
		}

		public string SaveUser(User user)
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			return mgr.SaveUser(user);
		}

		public void DeleteUser(string soid)
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			mgr.DeleteUser(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "User", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.User> update)
		{
			var resultList = new List<UpdateResult>();
			var dbUser = GetUser(update.Item.Soid);
			var fieldNames = new List<string>() { "UserName", "Password", "ScreenName", "EmailAddress", "ExpiresOn", "Role", "Reference", "IsNew", "Reset" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbUser.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveUser(dbUser);
			return resultList;
		}

		public CommonLayer.Data.Model.Admin.User Update(string userSoid, string userName, CommonLayer.Data.Model.Admin.User item)
		{
			var dbUser = GetUser(item.Soid);
			var fieldNames = new List<string>() { "UserName", "Password", "ScreenName", "EmailAddress", "ExpiresOn", "Role", "Reference", "IsNew", "Reset" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbUser.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveUser(dbUser);
			return GetUser(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Admin.UserManager();
			mgr.Clear();
		}
	}
}
