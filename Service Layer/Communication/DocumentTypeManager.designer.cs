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
	public partial class DocumentTypeManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<DocumentType> GetDocumentTypeList()
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentTypeList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<DocumentType> GetDocumentTypeList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentTypeList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.DocumentType> Search(CommonLayer.Data.Filter.Communication.DocumentType filter)
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.Search(filter);
		}

		public DocumentType GetDocumentType(string soid)
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.GetDocumentType(soid);
		}

		public string SaveDocumentType(DocumentType documentType, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			return mgr.SaveDocumentType(documentType, userSoid, userName);
		}

		public void DeleteDocumentType(string soid)
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			mgr.DeleteDocumentType(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var documentType = GetDocumentType(soid);
			if (documentType == null)
				throw new Exception("Object not found for Soid [" + soid + "] in DocumentType");
			var update = documentType.Update(userName, userSoid, fieldName, data);
			SaveDocumentType(documentType);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_DocumentType.xml");
			var collection = new Collection();
			foreach (var record in GetDocumentTypeList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_DocumentType.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveDocumentType(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.DocumentTypeManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<DocumentType> Records = new List<DocumentType>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
