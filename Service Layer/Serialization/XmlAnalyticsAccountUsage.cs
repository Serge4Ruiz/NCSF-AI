using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAnalyticsAccountUsage : XmlCollection
	{
		public XmlAnalyticsAccountUsage()
			: base("Analytics", "AccountUsage")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			foreach (var record in mgr.GetAccountUsageList())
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
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			foreach (var record in mgr.GetAccountUsageList())
			{
				FileName = "AccountUsage-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountUsage));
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
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			var record = mgr.GetAccountUsage(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "AccountUsage-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountUsage));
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
			var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveAccountUsage(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountUsage));
			foreach (var file in Folder.GetFiles("AccountUsage-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var analyticsAccountUsage = (CommonLayer.Data.Model.Analytics.AccountUsage)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Analytics.AccountUsageManager();
				mgr.SaveAccountUsage(analyticsAccountUsage, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Analytics.AccountUsage));
			StreamReader reader = new StreamReader(FileFullName);
			var analyticsAccountUsage = (CommonLayer.Data.Model.Analytics.AccountUsage)serializer.Deserialize(reader);
			var mgrAccountUsage = new DataAccessLayer.Analytics.AccountUsageManager();
			mgrAccountUsage.SaveAccountUsage(analyticsAccountUsage, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Analytics.AccountUsage> Records = new List<CommonLayer.Data.Model.Analytics.AccountUsage>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
