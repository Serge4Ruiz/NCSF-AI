using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAnalyticsAccountLogin : XmlCollection
	{
		public XmlAnalyticsAccountLogin()
			: base("Analytics", "AccountLogin")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			foreach (var record in mgr.GetAccountLoginList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeRecords()
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			foreach (var record in mgr.GetAccountLoginList())
			{
				FileName = "AccountLogin-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountLogin));
				TextWriter wtr = new StreamWriter(FileFullName);
				xml.Serialize(wtr, record);
				wtr.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public override void SerializeRecord(string soid)
		{
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			var record = mgr.GetAccountLogin(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "AccountLogin-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountLogin));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, record);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public override void DeserializeCollection(bool clearExisting)
		{
			FileName = "Collection";
			var file = new FileInfo(FileFullName);
			if (!file.Exists)
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(FileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveAccountLogin(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountLogin));
			foreach (var file in Folder.GetFiles("AccountLogin-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var analyticsAccountLogin = (CommonLayer.Data.Model.Analytics.AccountLogin)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Analytics.AccountLoginManager();
				mgr.SaveAccountLogin(analyticsAccountLogin, null, null);
				reader.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		public override void DeserializeRecord(string fileName)
		{
			FileName = fileName;
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountLogin));
			StreamReader reader = new StreamReader(FileFullName);
			var analyticsAccountLogin = (CommonLayer.Data.Model.Analytics.AccountLogin)serializer.Deserialize(reader);
			var mgrAnalyticsAccountLogin = new DataAccessLayer.Analytics.AccountLoginManager();
			mgrAnalyticsAccountLogin.SaveAccountLogin(analyticsAccountLogin, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Analytics.AccountLogin> Records = new List<CommonLayer.Data.Model.Analytics.AccountLogin>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
