using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.ServiceLayer.Admin
{
	public partial class UserManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<User> GetUserList()
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.GetUserList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<User> GetUserList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.GetUserList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Admin.User> Search(CommonLayer.Data.Filter.Admin.User filter)
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.Search(filter);
		}

		public User GetUser(string soid)
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.GetUser(soid);
		}

		public string SaveUser(User user, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			return mgr.SaveUser(user, userSoid, userName);
		}

		public void DeleteUser(string soid)
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			mgr.DeleteUser(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var user = GetUser(soid);
			if (user == null)
				throw new Exception("Object not found for Soid [" + soid + "] in User");
			var update = user.Update(userName, userSoid, fieldName, data);
			SaveUser(user);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_User.xml");
			var collection = new Collection();
			foreach (var record in GetUserList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(fileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}


		public void DeserializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_User.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveUser(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Admin.UserManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<User> Records = new List<User>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
