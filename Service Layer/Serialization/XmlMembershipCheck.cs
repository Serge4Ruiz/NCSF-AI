using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipCheck : XmlCollection
	{
		public XmlMembershipCheck()
			: base("Membership", "Check")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.CheckManager();
			foreach (var record in mgr.GetCheckList())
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
			var mgr = new DataAccessLayer.Membership.CheckManager();
			foreach (var record in mgr.GetCheckList())
			{
				FileName = "Check-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Check));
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
			var mgr = new DataAccessLayer.Membership.CheckManager();
			var record = mgr.GetCheck(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Check-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Check));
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
			var mgr = new DataAccessLayer.Membership.CheckManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveCheck(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Check));
			foreach (var file in Folder.GetFiles("Check-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var banquetArea = (CommonLayer.Data.Model.Membership.Check)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.CheckManager();
				mgr.SaveCheck(banquetArea, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Check));
			StreamReader reader = new StreamReader(FileFullName);
			var banquetArea = (CommonLayer.Data.Model.Membership.Check)serializer.Deserialize(reader);
			var mgrChecks = new DataAccessLayer.Membership.CheckManager();
			mgrChecks.SaveCheck(banquetArea, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.Check> Records = new List<CommonLayer.Data.Model.Membership.Check>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
