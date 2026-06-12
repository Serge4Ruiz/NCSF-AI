using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationDocumentType : XmlCollection
	{
		public XmlCommunicationDocumentType()
			: base("Communication", "DocumentType")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			foreach (var record in mgr.GetDocumentTypeList())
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
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			foreach (var record in mgr.GetDocumentTypeList())
			{
				FileName = "DocumentType-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.DocumentType));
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
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			var record = mgr.GetDocumentType(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "DocumentType-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.DocumentType));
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
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveDocumentType(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.DocumentType));
			foreach (var file in Folder.GetFiles("DocumentType-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationDocumentType = (CommonLayer.Data.Model.Communication.DocumentType)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
				mgr.SaveDocumentType(communicationDocumentType, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.DocumentType));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationDocumentType = (CommonLayer.Data.Model.Communication.DocumentType)serializer.Deserialize(reader);
			var mgrDocumentType = new DataAccessLayer.Communication.DocumentTypeManager();
			mgrDocumentType.SaveDocumentType(communicationDocumentType, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.DocumentType> Records = new List<CommonLayer.Data.Model.Communication.DocumentType>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
