using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class MemberCacheManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<MemberCache> GetMemberCacheList()
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCacheList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<MemberCache> GetMemberCacheList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCacheList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberCache> Search(CommonLayer.Data.Filter.Membership.MemberCache filter)
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.Search(filter);
		}

		public MemberCache GetMemberCache(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.GetMemberCache(soid);
		}

		public string SaveMemberCache(MemberCache memberCache, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			return mgr.SaveMemberCache(memberCache, userSoid, userName);
		}

		public void DeleteMemberCache(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			mgr.DeleteMemberCache(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var memberCache = GetMemberCache(soid);
			if (memberCache == null)
				throw new Exception("Object not found for Soid [" + soid + "] in MemberCache");
			var update = memberCache.Update(userName, userSoid, fieldName, data);
			SaveMemberCache(memberCache);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_MemberCache.xml");
			var collection = new Collection();
			foreach (var record in GetMemberCacheList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(fileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}


		public void DeserializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_MemberCache.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveMemberCache(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.MemberCacheManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<MemberCache> Records = new List<MemberCache>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
