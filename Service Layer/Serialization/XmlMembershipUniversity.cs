using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipUniversity : XmlCollection
	{
		public XmlMembershipUniversity()
			: base("Membership", "University")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			foreach (var record in mgr.GetUniversityList())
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
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			foreach (var record in mgr.GetUniversityList())
			{
				FileName = "University-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.University));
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
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			var record = mgr.GetUniversity(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "University-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.University));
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
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveUniversity(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.University));
			foreach (var file in Folder.GetFiles("University-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var membershipUniversity = (CommonLayer.Data.Model.Membership.University)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.UniversityManager();
				mgr.SaveUniversity(membershipUniversity, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.University));
			StreamReader reader = new StreamReader(FileFullName);
			var membershipUniversity = (CommonLayer.Data.Model.Membership.University)serializer.Deserialize(reader);
			var mgrUniversity = new DataAccessLayer.Membership.UniversityManager();
			mgrUniversity.SaveUniversity(membershipUniversity, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.University> Records = new List<CommonLayer.Data.Model.Membership.University>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
