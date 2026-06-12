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
	public partial class YearlyProcessManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<YearlyProcess> GetYearlyProcessList()
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<YearlyProcess> GetYearlyProcessList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcessList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.NominationProcess.YearlyProcess> Search(CommonLayer.Data.Filter.NominationProcess.YearlyProcess filter)
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.Search(filter);
		}

		public YearlyProcess GetYearlyProcess(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.GetYearlyProcess(soid);
		}

		public string SaveYearlyProcess(YearlyProcess yearlyProcess, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			return mgr.SaveYearlyProcess(yearlyProcess, userSoid, userName);
		}

		public void DeleteYearlyProcess(string soid)
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			mgr.DeleteYearlyProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var yearlyProcess = GetYearlyProcess(soid);
			if (yearlyProcess == null)
				throw new Exception("Object not found for Soid [" + soid + "] in YearlyProcess");
			var update = yearlyProcess.Update(userName, userSoid, fieldName, data);
			SaveYearlyProcess(yearlyProcess);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_YearlyProcess.xml");
			var collection = new Collection();
			foreach (var record in GetYearlyProcessList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_NominationProcess_YearlyProcess.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveYearlyProcess(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.NominationProcess.YearlyProcessManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<YearlyProcess> Records = new List<YearlyProcess>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
