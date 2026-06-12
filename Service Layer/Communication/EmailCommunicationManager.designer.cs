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
	public partial class EmailCommunicationManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<EmailCommunication> GetEmailCommunicationList()
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunicationList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<EmailCommunication> GetEmailCommunicationList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunicationList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailCommunication> Search(CommonLayer.Data.Filter.Communication.EmailCommunication filter)
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.Search(filter);
		}

		public EmailCommunication GetEmailCommunication(string soid)
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.GetEmailCommunication(soid);
		}

		public string SaveEmailCommunication(EmailCommunication emailCommunication, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			return mgr.SaveEmailCommunication(emailCommunication, userSoid, userName);
		}

		public void DeleteEmailCommunication(string soid)
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			mgr.DeleteEmailCommunication(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var emailCommunication = GetEmailCommunication(soid);
			if (emailCommunication == null)
				throw new Exception("Object not found for Soid [" + soid + "] in EmailCommunication");
			var update = emailCommunication.Update(userName, userSoid, fieldName, data);
			SaveEmailCommunication(emailCommunication);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_EmailCommunication.xml");
			var collection = new Collection();
			foreach (var record in GetEmailCommunicationList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_EmailCommunication.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveEmailCommunication(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.EmailCommunicationManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<EmailCommunication> Records = new List<EmailCommunication>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
