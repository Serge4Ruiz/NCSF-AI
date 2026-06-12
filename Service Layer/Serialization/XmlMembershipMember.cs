using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipMember : XmlCollection
	{
		public XmlMembershipMember()
			: base("Membership", "Member")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.MemberManager();
			foreach (var record in mgr.GetMemberList())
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
			var mgr = new DataAccessLayer.Membership.MemberManager();
			foreach (var record in mgr.GetMemberList())
			{
				FileName = "Member-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Member));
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
			var mgr = new DataAccessLayer.Membership.MemberManager();
			var record = mgr.GetMember(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Member-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Member));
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
			var mgr = new DataAccessLayer.Membership.MemberManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveMember(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Member));
			foreach (var file in Folder.GetFiles("Member-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var banquetArea = (CommonLayer.Data.Model.Membership.Member)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.MemberManager();
				mgr.SaveMember(banquetArea, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.Member));
			StreamReader reader = new StreamReader(FileFullName);
			var banquetArea = (CommonLayer.Data.Model.Membership.Member)serializer.Deserialize(reader);
			var mgrMembers = new DataAccessLayer.Membership.MemberManager();
			mgrMembers.SaveMember(banquetArea, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.Member> Records = new List<CommonLayer.Data.Model.Membership.Member>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
