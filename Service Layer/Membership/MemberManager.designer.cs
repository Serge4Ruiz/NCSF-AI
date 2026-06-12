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
	public partial class MemberManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Member> GetMemberList()
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetMemberList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Member> GetMemberList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetMemberList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Member> Search(CommonLayer.Data.Filter.Membership.Member filter)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.Search(filter);
		}

		public Member GetMember(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.GetMember(soid);
		}

		public string SaveMember(Member member, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			return mgr.SaveMember(member, userSoid, userName);
		}

		public void DeleteMember(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			mgr.DeleteMember(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var member = GetMember(soid);
			if (member == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Member");
			var update = member.Update(userName, userSoid, fieldName, data);
			SaveMember(member);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_Member.xml");
			var collection = new Collection();
			foreach (var record in GetMemberList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_Member.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveMember(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.MemberManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Member> Records = new List<Member>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
