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
	public partial class ApplicationManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Application> GetApplicationList()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplicationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Application> GetApplicationList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplicationList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.Application> Search(CommonLayer.Data.Filter.NominationProcess.Application filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.Search(filter);
		}

		public Application GetApplication(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.GetApplication(soid);
		}

		public string SaveApplication(Application application, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			return mgr.SaveApplication(application, userSoid, userName);
		}

		public void DeleteApplication(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			mgr.DeleteApplication(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var application = GetApplication(soid);
			if (application == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Application");
			var update = application.Update(userName, userSoid, fieldName, data);
			SaveApplication(application);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Application.xml");
			var collection = new Collection();
			foreach (var record in GetApplicationList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_Application.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveApplication(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.ApplicationManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Application> Records = new List<Application>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
