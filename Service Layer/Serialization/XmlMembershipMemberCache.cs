using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlMembershipMemberCache : XmlCollection
	{
		public XmlMembershipMemberCache()
			: base("Membership", "MemberCache")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			foreach (var record in mgr.GetMemberCacheList())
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
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			foreach (var record in mgr.GetMemberCacheList())
			{
				FileName = "MemberCache-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberCache));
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
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			var record = mgr.GetMemberCache(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "MemberCache-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberCache));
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
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveMemberCache(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberCache));
			foreach (var file in Folder.GetFiles("MemberCache-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var banquetArea = (CommonLayer.Data.Model.Membership.MemberCache)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Membership.MemberCacheManager();
				mgr.SaveMemberCache(banquetArea, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Membership.MemberCache));
			StreamReader reader = new StreamReader(FileFullName);
			var banquetArea = (CommonLayer.Data.Model.Membership.MemberCache)serializer.Deserialize(reader);
			var mgrMemberCaches = new DataAccessLayer.Membership.MemberCacheManager();
			mgrMemberCaches.SaveMemberCache(banquetArea, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Membership.MemberCache> Records = new List<CommonLayer.Data.Model.Membership.MemberCache>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
