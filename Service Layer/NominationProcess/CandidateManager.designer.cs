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
	public partial class CandidateManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Candidate> GetCandidateList()
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.GetCandidateList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Candidate> GetCandidateList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.GetCandidateList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Candidate> Search(CommonLayer.Data.Filter.NominationProcess.Candidate filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.Search(filter);
		}

		public Candidate GetCandidate(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.GetCandidate(soid);
		}

		public string SaveCandidate(Candidate candidate, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			return mgr.SaveCandidate(candidate, userSoid, userName);
		}

		public void DeleteCandidate(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			mgr.DeleteCandidate(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var candidate = GetCandidate(soid);
			if (candidate == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Candidate");
			var update = candidate.Update(userName, userSoid, fieldName, data);
			SaveCandidate(candidate);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Candidate.xml");
			var collection = new Collection();
			foreach (var record in GetCandidateList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Candidate.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveCandidate(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.CandidateManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Candidate> Records = new List<Candidate>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
