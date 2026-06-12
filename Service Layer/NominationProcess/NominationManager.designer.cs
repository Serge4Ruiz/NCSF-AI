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
	public partial class NominationManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Nomination> GetNominationList()
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.GetNominationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Nomination> GetNominationList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.GetNominationList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Nomination> Search(CommonLayer.Data.Filter.NominationProcess.Nomination filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.Search(filter);
		}

		public Nomination GetNomination(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.GetNomination(soid);
		}

		public string SaveNomination(Nomination nomination, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			return mgr.SaveNomination(nomination, userSoid, userName);
		}

		public void DeleteNomination(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			mgr.DeleteNomination(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var nomination = GetNomination(soid);
			if (nomination == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Nomination");
			var update = nomination.Update(userName, userSoid, fieldName, data);
			SaveNomination(nomination);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Nomination.xml");
			var collection = new Collection();
			foreach (var record in GetNominationList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Nomination.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveNomination(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.NominationManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Nomination> Records = new List<Nomination>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
