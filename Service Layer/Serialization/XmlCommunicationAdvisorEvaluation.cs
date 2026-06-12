using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationAdvisorEvaluation : XmlCollection
	{
		public XmlCommunicationAdvisorEvaluation()
			: base("Communication", "AdvisorEvaluation")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			foreach (var record in mgr.GetAdvisorEvaluationList())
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
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			foreach (var record in mgr.GetAdvisorEvaluationList())
			{
				FileName = "AdvisorEvaluation-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.AdvisorEvaluation));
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
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			var record = mgr.GetAdvisorEvaluation(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "AdvisorEvaluation-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.AdvisorEvaluation));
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
			var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveAdvisorEvaluation(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.AdvisorEvaluation));
			foreach (var file in Folder.GetFiles("AdvisorEvaluation-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationAdvisorEvaluation = (CommonLayer.Data.Model.Communication.AdvisorEvaluation)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.AdvisorEvaluationManager();
				mgr.SaveAdvisorEvaluation(communicationAdvisorEvaluation, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.AdvisorEvaluation));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationAdvisorEvaluation = (CommonLayer.Data.Model.Communication.BlogPost)serializer.Deserialize(reader);
			var mgrAdvisorEvaluation = new DataAccessLayer.Communication.BlogPostManager();
			mgrAdvisorEvaluation.SaveBlogPost(communicationAdvisorEvaluation, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.AdvisorEvaluation> Records = new List<CommonLayer.Data.Model.Communication.AdvisorEvaluation>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
