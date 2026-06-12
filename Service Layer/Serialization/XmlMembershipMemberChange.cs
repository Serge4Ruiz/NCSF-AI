using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipMemberChange : XmlCollection
	{
		public XmlMembershipMemberChange()
			: base("Membership", "MemberChange")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			foreach (var record in mgr.GetMemberChangeList())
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
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			foreach (var record in mgr.GetMemberChangeList())
			{
				FileName = "MemberChange-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberChange));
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
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			var record = mgr.GetMemberChange(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "MemberChange-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberChange));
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
			var mgr = new DataAccessLayer.Membership.MemberChangeManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveMemberChange(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberChange));
			foreach (var file in Folder.GetFiles("MemberChange-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var membershipMemberChange = (CommonLayer.Data.Model.Membership.MemberChange)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.MemberChangeManager();
				mgr.SaveMemberChange(membershipMemberChange, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberChange));
			StreamReader reader = new StreamReader(FileFullName);
			var membershipMemberChange = (CommonLayer.Data.Model.Membership.MemberChange)serializer.Deserialize(reader);
			var mgrMemberChange = new DataAccessLayer.Membership.MemberChangeManager();
			mgrMemberChange.SaveMemberChange(membershipMemberChange, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.MemberChange> Records = new List<CommonLayer.Data.Model.Membership.MemberChange>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
