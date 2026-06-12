using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipAlumniGroup : XmlCollection
	{
		public XmlMembershipAlumniGroup()
			: base("Membership", "AlumniGroup")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			foreach (var record in mgr.GetAlumniGroupList())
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
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			foreach (var record in mgr.GetAlumniGroupList())
			{
				FileName = "AlumniGroup-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.AlumniGroup));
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
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			var record = mgr.GetAlumniGroup(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "AlumniGroup-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.AlumniGroup));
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
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveAlumniGroup(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.AlumniGroup));
			foreach (var file in Folder.GetFiles("AlumniGroup-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var membershipAlumniGroup = (CommonLayer.Data.Model.Membership.AlumniGroup)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
				mgr.SaveAlumniGroup(membershipAlumniGroup, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.AlumniGroup));
			StreamReader reader = new StreamReader(FileFullName);
			var membershipAlumniGroup = (CommonLayer.Data.Model.Membership.AlumniGroup)serializer.Deserialize(reader);
			var mgrAlumniGroup = new DataAccessLayer.Membership.AlumniGroupManager();
			mgrAlumniGroup.SaveAlumniGroup(membershipAlumniGroup, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.AlumniGroup> Records = new List<CommonLayer.Data.Model.Membership.AlumniGroup>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
