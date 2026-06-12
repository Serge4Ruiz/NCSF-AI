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
	public partial class AccountUsageManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<AccountUsage> GetAccountUsageList()
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsageList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<AccountUsage> GetAccountUsageList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsageList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Analytics.AccountUsage> Search(CommonLayer.Data.Filter.Analytics.AccountUsage filter)
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.Search(filter);
		}

		public AccountUsage GetAccountUsage(string soid)
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.GetAccountUsage(soid);
		}

		public string SaveAccountUsage(AccountUsage accountUsage, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			return mgr.SaveAccountUsage(accountUsage, userSoid, userName);
		}

		public void DeleteAccountUsage(string soid)
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			mgr.DeleteAccountUsage(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var accountUsage = GetAccountUsage(soid);
			if (accountUsage == null)
				throw new Exception("Object not found for Soid [" + soid + "] in AccountUsage");
			var update = accountUsage.Update(userName, userSoid, fieldName, data);
			SaveAccountUsage(accountUsage);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Analytics_AccountUsage.xml");
			var collection = new Collection();
			foreach (var record in GetAccountUsageList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Analytics_AccountUsage.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveAccountUsage(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<AccountUsage> Records = new List<AccountUsage>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
