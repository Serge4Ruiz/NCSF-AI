using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.NominationProcess;

namespace NCSF.Portal.ServiceLayer.NominationProcess
{
	public partial class SchoolManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<School> GetSchoolList()
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.GetSchoolList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<School> GetSchoolList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.GetSchoolList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.School> Search(CommonLayer.Data.Filter.NominationProcess.School filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.Search(filter);
		}

		public School GetSchool(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.GetSchool(soid);
		}

		public string SaveSchool(School school, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			return mgr.SaveSchool(school, userSoid, userName);
		}

		public void DeleteSchool(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			mgr.DeleteSchool(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var school = GetSchool(soid);
			if (school == null)
				throw new Exception("Object not found for Soid [" + soid + "] in School");
			var update = school.Update(userName, userSoid, fieldName, data);
			SaveSchool(school);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_School.xml");
			var collection = new Collection();
			foreach (var record in GetSchoolList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_School.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveSchool(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.SchoolManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<School> Records = new List<School>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
