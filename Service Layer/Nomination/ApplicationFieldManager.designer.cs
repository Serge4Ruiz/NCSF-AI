using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.ServiceLayer.Nomination
{
	public partial class ApplicationFieldManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<ApplicationField> GetApplicationFieldList()
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationFieldList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<ApplicationField> GetApplicationFieldList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationFieldList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Nomination.ApplicationField> Search(CommonLayer.Data.Filter.Nomination.ApplicationField filter)
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.Search(filter);
		}

		public ApplicationField GetApplicationField(string soid)
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.GetApplicationField(soid);
		}

		public string SaveApplicationField(ApplicationField applicationField, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			return mgr.SaveApplicationField(applicationField, userSoid, userName);
		}

		public void DeleteApplicationField(string soid)
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			mgr.DeleteApplicationField(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var applicationField = GetApplicationField(soid);
			if (applicationField == null)
				throw new Exception("Object not found for Soid [" + soid + "] in ApplicationField");
			var update = applicationField.Update(userName, userSoid, fieldName, data);
			SaveApplicationField(applicationField);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Nomination_ApplicationField.xml");
			var collection = new Collection();
			foreach (var record in GetApplicationFieldList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Nomination_ApplicationField.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveApplicationField(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Nomination.ApplicationFieldManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<ApplicationField> Records = new List<ApplicationField>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
