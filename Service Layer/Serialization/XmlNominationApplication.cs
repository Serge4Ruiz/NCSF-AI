using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlNominationApplication : XmlCollection
	{
		public XmlNominationApplication()
			: base("Nomination", "Application")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Nomination.ApplicationManager();
			foreach (var record in mgr.GetApplicationList())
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
			var mgr = new DataAccessLayer.Nomination.ApplicationManager();
			foreach (var record in mgr.GetApplicationList())
			{
				FileName = "Application-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Application));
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
			var mgr = new DataAccessLayer.Nomination.ApplicationManager();
			var record = mgr.GetApplication(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Application-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Application));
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
			var mgr = new DataAccessLayer.Nomination.ApplicationManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveApplication(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Application));
			foreach (var file in Folder.GetFiles("Application-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var nominationApplication = (CommonLayer.Data.Model.Nomination.Application)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Nomination.ApplicationManager();
				mgr.SaveApplication(nominationApplication, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Application));
			StreamReader reader = new StreamReader(FileFullName);
			var nominationApplication = (CommonLayer.Data.Model.Nomination.Application)serializer.Deserialize(reader);
			var mgrApplication = new DataAccessLayer.Nomination.ApplicationManager();
			mgrApplication.SaveApplication(nominationApplication, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Nomination.Application> Records = new List<CommonLayer.Data.Model.Nomination.Application>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
