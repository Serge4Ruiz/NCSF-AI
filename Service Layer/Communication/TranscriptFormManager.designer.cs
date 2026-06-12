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
	public partial class TranscriptFormManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<TranscriptForm> GetTranscriptFormList()
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptFormList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<TranscriptForm> GetTranscriptFormList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptFormList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm> Search(CommonLayer.Data.Filter.Communication.TranscriptForm filter)
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.Search(filter);
		}

		public TranscriptForm GetTranscriptForm(string soid)
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.GetTranscriptForm(soid);
		}

		public string SaveTranscriptForm(TranscriptForm transcriptForm, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			return mgr.SaveTranscriptForm(transcriptForm, userSoid, userName);
		}

		public void DeleteTranscriptForm(string soid)
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			mgr.DeleteTranscriptForm(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var transcriptForm = GetTranscriptForm(soid);
			if (transcriptForm == null)
				throw new Exception("Object not found for Soid [" + soid + "] in TranscriptForm");
			var update = transcriptForm.Update(userName, userSoid, fieldName, data);
			SaveTranscriptForm(transcriptForm);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_TranscriptForm.xml");
			var collection = new Collection();
			foreach (var record in GetTranscriptFormList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_TranscriptForm.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveTranscriptForm(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<TranscriptForm> Records = new List<TranscriptForm>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
