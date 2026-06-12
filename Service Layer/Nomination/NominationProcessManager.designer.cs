using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class NominationProcessManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<NominationProcess> GetNominationProcessList()
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<NominationProcess> GetNominationProcessList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcessList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess> Search(CommonLayer.Data.Filter.Nomination.NominationProcess filter)
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.Search(filter);
		}

		public NominationProcess GetNominationProcess(string soid)
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.GetNominationProcess(soid);
		}

		public string SaveNominationProcess(NominationProcess nominationProcess, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			return mgr.SaveNominationProcess(nominationProcess, userSoid, userName);
		}

		public void DeleteNominationProcess(string soid)
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			mgr.DeleteNominationProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var nominationProcess = GetNominationProcess(soid);
			if (nominationProcess == null)
				throw new Exception("Object not found for Soid [" + soid + "] in NominationProcess");
			var update = nominationProcess.Update(userName, userSoid, fieldName, data);
			SaveNominationProcess(nominationProcess);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Nomination_NominationProcess.xml");
			var collection = new Collection();
			foreach (var record in GetNominationProcessList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Nomination_NominationProcess.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveNominationProcess(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<NominationProcess> Records = new List<NominationProcess>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
