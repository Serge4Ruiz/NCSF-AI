using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.ServiceLayer.Admin
{
	public partial class TaskManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Task> GetTaskList()
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.GetTaskList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Task> GetTaskList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.GetTaskList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Task> Search(CommonLayer.Data.Filter.Admin.Task filter)
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.Search(filter);
		}

		public Task GetTask(string soid)
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.GetTask(soid);
		}

		public string SaveTask(Task task, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			return mgr.SaveTask(task, userSoid, userName);
		}

		public void DeleteTask(string soid)
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			mgr.DeleteTask(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var task = GetTask(soid);
			if (task == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Task");
			var update = task.Update(userName, userSoid, fieldName, data);
			SaveTask(task);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_Task.xml");
			var collection = new Collection();
			foreach (var record in GetTaskList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_Task.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveTask(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Admin.TaskManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Task> Records = new List<Task>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
