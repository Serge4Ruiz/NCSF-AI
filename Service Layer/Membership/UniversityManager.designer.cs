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
	public partial class UniversityManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<University> GetUniversityList()
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.GetUniversityList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<University> GetUniversityList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.GetUniversityList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.University> Search(CommonLayer.Data.Filter.Membership.University filter)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.Search(filter);
		}

		public University GetUniversity(string soid)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.GetUniversity(soid);
		}

		public string SaveUniversity(University university, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			return mgr.SaveUniversity(university, userSoid, userName);
		}

		public void DeleteUniversity(string soid)
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			mgr.DeleteUniversity(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var university = GetUniversity(soid);
			if (university == null)
				throw new Exception("Object not found for Soid [" + soid + "] in University");
			var update = university.Update(userName, userSoid, fieldName, data);
			SaveUniversity(university);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_University.xml");
			var collection = new Collection();
			foreach (var record in GetUniversityList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_University.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveUniversity(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.UniversityManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<University> Records = new List<University>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
