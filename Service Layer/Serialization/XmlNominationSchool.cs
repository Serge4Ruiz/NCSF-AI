using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlNominationSchool : XmlCollection
	{
		public XmlNominationSchool()
			: base("Nomination", "School")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Nomination.SchoolManager();
			foreach (var record in mgr.GetSchoolList())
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
			var mgr = new DataAccessLayer.Nomination.SchoolManager();
			foreach (var record in mgr.GetSchoolList())
			{
				FileName = "School-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.School));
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
			var mgr = new DataAccessLayer.Nomination.SchoolManager();
			var record = mgr.GetSchool(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "School-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.School));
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
			var mgr = new DataAccessLayer.Nomination.SchoolManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveSchool(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.School));
			foreach (var file in Folder.GetFiles("School-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var nominationSchool = (CommonLayer.Data.Model.Nomination.School)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Nomination.SchoolManager();
				mgr.SaveSchool(nominationSchool, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.School));
			StreamReader reader = new StreamReader(FileFullName);
			var nominationSchool = (CommonLayer.Data.Model.Nomination.School)serializer.Deserialize(reader);
			var mgrSchool = new DataAccessLayer.Nomination.SchoolManager();
			mgrSchool.SaveSchool(nominationSchool, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Nomination.School> Records = new List<CommonLayer.Data.Model.Nomination.School>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
