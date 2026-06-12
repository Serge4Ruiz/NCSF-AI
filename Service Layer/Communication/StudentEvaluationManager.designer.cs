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
	public partial class StudentEvaluationManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<StudentEvaluation> GetStudentEvaluationList()
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<StudentEvaluation> GetStudentEvaluationList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluationList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation> Search(CommonLayer.Data.Filter.Communication.StudentEvaluation filter)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.Search(filter);
		}

		public StudentEvaluation GetStudentEvaluation(string soid)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.GetStudentEvaluation(soid);
		}

		public string SaveStudentEvaluation(StudentEvaluation studentEvaluation, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			return mgr.SaveStudentEvaluation(studentEvaluation, userSoid, userName);
		}

		public void DeleteStudentEvaluation(string soid)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			mgr.DeleteStudentEvaluation(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var studentEvaluation = GetStudentEvaluation(soid);
			if (studentEvaluation == null)
				throw new Exception("Object not found for Soid [" + soid + "] in StudentEvaluation");
			var update = studentEvaluation.Update(userName, userSoid, fieldName, data);
			SaveStudentEvaluation(studentEvaluation);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_StudentEvaluation.xml");
			var collection = new Collection();
			foreach (var record in GetStudentEvaluationList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_StudentEvaluation.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveStudentEvaluation(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<StudentEvaluation> Records = new List<StudentEvaluation>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
