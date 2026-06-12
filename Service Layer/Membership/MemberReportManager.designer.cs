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
	public partial class MemberReportManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<MemberReport> GetMemberReportList()
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.GetMemberReportList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<MemberReport> GetMemberReportList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.GetMemberReportList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.MemberReport> Search(CommonLayer.Data.Filter.Membership.MemberReport filter)
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.Search(filter);
		}

		public MemberReport GetMemberReport(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.GetMemberReport(soid);
		}

		public string SaveMemberReport(MemberReport memberReport, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			return mgr.SaveMemberReport(memberReport, userSoid, userName);
		}

		public void DeleteMemberReport(string soid)
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			mgr.DeleteMemberReport(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var memberReport = GetMemberReport(soid);
			if (memberReport == null)
				throw new Exception("Object not found for Soid [" + soid + "] in MemberReport");
			var update = memberReport.Update(userName, userSoid, fieldName, data);
			SaveMemberReport(memberReport);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_MemberReport.xml");
			var collection = new Collection();
			foreach (var record in GetMemberReportList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_MemberReport.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveMemberReport(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.MemberReportManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<MemberReport> Records = new List<MemberReport>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
