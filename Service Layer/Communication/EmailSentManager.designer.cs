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
	public partial class EmailSentManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<EmailSent> GetEmailSentList()
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.GetEmailSentList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<EmailSent> GetEmailSentList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.GetEmailSentList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.EmailSent> Search(CommonLayer.Data.Filter.Communication.EmailSent filter)
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.Search(filter);
		}

		public EmailSent GetEmailSent(string soid)
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.GetEmailSent(soid);
		}

		public string SaveEmailSent(EmailSent emailSent, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			return mgr.SaveEmailSent(emailSent, userSoid, userName);
		}

		public void DeleteEmailSent(string soid)
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			mgr.DeleteEmailSent(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var emailSent = GetEmailSent(soid);
			if (emailSent == null)
				throw new Exception("Object not found for Soid [" + soid + "] in EmailSent");
			var update = emailSent.Update(userName, userSoid, fieldName, data);
			SaveEmailSent(emailSent);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_EmailSent.xml");
			var collection = new Collection();
			foreach (var record in GetEmailSentList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_EmailSent.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveEmailSent(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.EmailSentManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<EmailSent> Records = new List<EmailSent>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
