using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationTranscriptForm : XmlCollection
	{
		public XmlCommunicationTranscriptForm()
			: base("Communication", "TranscriptForm")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			foreach (var record in mgr.GetTranscriptFormList())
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
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			foreach (var record in mgr.GetTranscriptFormList())
			{
				FileName = "TranscriptForm-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.TranscriptForm));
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
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			var record = mgr.GetTranscriptForm(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "TranscriptForm-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.TranscriptForm));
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
			var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveTranscriptForm(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.TranscriptForm));
			foreach (var file in Folder.GetFiles("TranscriptForm-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationTranscriptForm = (CommonLayer.Data.Model.Communication.TranscriptForm)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.TranscriptFormManager();
				mgr.SaveTranscriptForm(communicationTranscriptForm, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.TranscriptForm));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationTranscriptForm = (CommonLayer.Data.Model.Communication.TranscriptForm)serializer.Deserialize(reader);
			var mgrTranscriptForm = new DataAccessLayer.Communication.TranscriptFormManager();
			mgrTranscriptForm.SaveTranscriptForm(communicationTranscriptForm, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.TranscriptForm> Records = new List<CommonLayer.Data.Model.Communication.TranscriptForm>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
