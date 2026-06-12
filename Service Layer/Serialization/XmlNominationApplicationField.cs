using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlNominationApplicationField : XmlCollection
	{
		public XmlNominationApplicationField()
			: base("Nomination", "ApplicationField")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			foreach (var record in mgr.GetApplicationFieldList())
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
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			foreach (var record in mgr.GetApplicationFieldList())
			{
				FileName = "ApplicationField-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.ApplicationField));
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
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			var record = mgr.GetApplicationField(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "ApplicationField-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.ApplicationField));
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
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveApplicationField(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.ApplicationField));
			foreach (var file in Folder.GetFiles("ApplicationField-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var nominationApplicationField = (CommonLayer.Data.Model.Nomination.ApplicationField)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
				mgr.SaveApplicationField(nominationApplicationField, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.ApplicationField));
			StreamReader reader = new StreamReader(FileFullName);
			var nominationApplicationField = (CommonLayer.Data.Model.Nomination.ApplicationField)serializer.Deserialize(reader);
			var mgrAplicationField = new DataAccessLayer.Nomination.ApplicationFieldManager();
			mgrAplicationField.SaveApplicationField(nominationApplicationField, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Nomination.ApplicationField> Records = new List<CommonLayer.Data.Model.Nomination.ApplicationField>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
