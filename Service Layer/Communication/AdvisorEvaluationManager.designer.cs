using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.ServiceLayer.Communication
{
	public partial class AdvisorEvaluationManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<AdvisorEvaluation> GetAdvisorEvaluationList()
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<AdvisorEvaluation> GetAdvisorEvaluationList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluationList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.AdvisorEvaluation> Search(CommonLayer.Data.Filter.Communication.AdvisorEvaluation filter)
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.Search(filter);
		}

		public AdvisorEvaluation GetAdvisorEvaluation(string soid)
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.GetAdvisorEvaluation(soid);
		}

		public string SaveAdvisorEvaluation(AdvisorEvaluation advisorEvaluation, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			return mgr.SaveAdvisorEvaluation(advisorEvaluation, userSoid, userName);
		}

		public void DeleteAdvisorEvaluation(string soid)
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			mgr.DeleteAdvisorEvaluation(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var advisorEvaluation = GetAdvisorEvaluation(soid);
			if (advisorEvaluation == null)
				throw new Exception("Object not found for Soid [" + soid + "] in AdvisorEvaluation");
			var update = advisorEvaluation.Update(userName, userSoid, fieldName, data);
			SaveAdvisorEvaluation(advisorEvaluation);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_AdvisorEvaluation.xml");
			var collection = new Collection();
			foreach (var record in GetAdvisorEvaluationList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_AdvisorEvaluation.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveAdvisorEvaluation(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<AdvisorEvaluation> Records = new List<AdvisorEvaluation>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
