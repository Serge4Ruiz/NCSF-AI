using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Analytics;

namespace NCSF.Portal.ServiceLayer.Analytics
{
	public partial class AccountLoginManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<AccountLogin> GetAccountLoginList()
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLoginList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<AccountLogin> GetAccountLoginList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLoginList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountLogin> Search(CommonLayer.Data.Filter.Analytics.AccountLogin filter)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.Search(filter);
		}

		public AccountLogin GetAccountLogin(string soid)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.GetAccountLogin(soid);
		}

		public string SaveAccountLogin(AccountLogin accountLogin, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			return mgr.SaveAccountLogin(accountLogin, userSoid, userName);
		}

		public void DeleteAccountLogin(string soid)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			mgr.DeleteAccountLogin(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var accountLogin = GetAccountLogin(soid);
			if (accountLogin == null)
				throw new Exception("Object not found for Soid [" + soid + "] in AccountLogin");
			var update = accountLogin.Update(userName, userSoid, fieldName, data);
			SaveAccountLogin(accountLogin);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Analytics_AccountLogin.xml");
			var collection = new Collection();
			foreach (var record in GetAccountLoginList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Analytics_AccountLogin.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveAccountLogin(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<AccountLogin> Records = new List<AccountLogin>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
