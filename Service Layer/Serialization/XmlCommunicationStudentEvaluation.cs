using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationStudentEvaluation : XmlCollection
	{
		public XmlCommunicationStudentEvaluation()
			: base("Communication", "StudentEvaluation")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			foreach (var record in mgr.GetStudentEvaluationList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeRecords()
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			foreach (var record in mgr.GetStudentEvaluationList())
			{
				FileName = "StudentEvaluation-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.StudentEvaluation));
				TextWriter wtr = new StreamWriter(FileFullName);
				xml.Serialize(wtr, record);
				wtr.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public override void SerializeRecord(string soid)
		{
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			var record = mgr.GetStudentEvaluation(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "StudentEvaluation-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.StudentEvaluation));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, record);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public override void DeserializeCollection(bool clearExisting)
		{
			FileName = "Collection";
			var file = new FileInfo(FileFullName);
			if (!file.Exists)
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(FileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveStudentEvaluation(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.StudentEvaluation));
			foreach (var file in Folder.GetFiles("StudentEvaluation-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationStudentEvaluation = (CommonLayer.Data.Model.Communication.StudentEvaluation)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.StudentEvaluationManager();
				mgr.SaveStudentEvaluation(communicationStudentEvaluation, null, null);
				reader.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		public override void DeserializeRecord(string fileName)
		{
			FileName = fileName;
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.StudentEvaluation));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationStudentEvaluation = (CommonLayer.Data.Model.Communication.StudentEvaluation)serializer.Deserialize(reader);
			var mgrStudentEvaluation = new DataAccessLayer.Communication.StudentEvaluationManager();
			mgrStudentEvaluation.SaveStudentEvaluation(communicationStudentEvaluation, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.StudentEvaluation> Records = new List<CommonLayer.Data.Model.Communication.StudentEvaluation>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
