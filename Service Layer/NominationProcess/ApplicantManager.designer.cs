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
	public partial class ApplicantManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Applicant> GetApplicantList()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicantList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Applicant> GetApplicantList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicantList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant> Search(CommonLayer.Data.Filter.NominationProcess.Applicant filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.Search(filter);
		}

		public Applicant GetApplicant(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.GetApplicant(soid);
		}

		public string SaveApplicant(Applicant applicant, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			return mgr.SaveApplicant(applicant, userSoid, userName);
		}

		public void DeleteApplicant(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			mgr.DeleteApplicant(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var applicant = GetApplicant(soid);
			if (applicant == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Applicant");
			var update = applicant.Update(userName, userSoid, fieldName, data);
			SaveApplicant(applicant);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Applicant.xml");
			var collection = new Collection();
			foreach (var record in GetApplicantList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Applicant.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveApplicant(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicantManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Applicant> Records = new List<Applicant>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
