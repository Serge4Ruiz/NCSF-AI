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
	public partial class GraduateFormManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<GraduateForm> GetGraduateFormList()
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateFormList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<GraduateForm> GetGraduateFormList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateFormList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.GraduateForm> Search(CommonLayer.Data.Filter.Communication.GraduateForm filter)
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.Search(filter);
		}

		public GraduateForm GetGraduateForm(string soid)
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.GetGraduateForm(soid);
		}

		public string SaveGraduateForm(GraduateForm graduateForm, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			return mgr.SaveGraduateForm(graduateForm, userSoid, userName);
		}

		public void DeleteGraduateForm(string soid)
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			mgr.DeleteGraduateForm(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var graduateForm = GetGraduateForm(soid);
			if (graduateForm == null)
				throw new Exception("Object not found for Soid [" + soid + "] in GraduateForm");
			var update = graduateForm.Update(userName, userSoid, fieldName, data);
			SaveGraduateForm(graduateForm);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_GraduateForm.xml");
			var collection = new Collection();
			foreach (var record in GetGraduateFormList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_GraduateForm.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveGraduateForm(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<GraduateForm> Records = new List<GraduateForm>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
