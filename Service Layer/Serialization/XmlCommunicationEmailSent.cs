using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationEmailSent : XmlCollection
	{
		public XmlCommunicationEmailSent()
			: base("Communication", "EmailSent")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			foreach (var record in mgr.GetEmailSentList())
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
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			foreach (var record in mgr.GetEmailSentList())
			{
				FileName = "EmailSent-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.EmailSent));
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
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			var record = mgr.GetEmailSent(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "EmailSent-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.EmailSent));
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
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveEmailSent(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.EmailSent));
			foreach (var file in Folder.GetFiles("EmailSent-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationEmailSent = (CommonLayer.Data.Model.Communication.EmailSent)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.EmailSentManager();
				mgr.SaveEmailSent(communicationEmailSent, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.EmailSent));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationEmailSent = (CommonLayer.Data.Model.Communication.EmailSent)serializer.Deserialize(reader);
			var mgrEmailSent = new DataAccessLayer.Communication.EmailSentManager();
			mgrEmailSent.SaveEmailSent(communicationEmailSent, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.EmailSent> Records = new List<CommonLayer.Data.Model.Communication.EmailSent>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
