using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAdminTask : XmlCollection
	{
		public XmlAdminTask()
			: base("Admin", "Task")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Admin.TaskManager();
			foreach (var record in mgr.GetTaskList())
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
			var mgr = new DataAccessLayer.Admin.TaskManager();
			foreach (var record in mgr.GetTaskList())
			{
				FileName = "Task-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Task));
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
			var mgr = new DataAccessLayer.Admin.TaskManager();
			var record = mgr.GetTask(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Task-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Task));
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
			var mgr = new DataAccessLayer.Admin.TaskManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveTask(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Task));
			foreach (var file in Folder.GetFiles("Task-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var adminTask = (CommonLayer.Data.Model.Admin.Task)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Admin.TaskManager();
				mgr.SaveTask(adminTask, null, null);
				reader.Close();
			}
		}

		//
		public override void DeserializeRecord(string fileName)
		{
			FileName = fileName;
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Task));
			StreamReader reader = new StreamReader(FileFullName);
			var adminTask = (CommonLayer.Data.Model.Admin.Task)serializer.Deserialize(reader);
			var mgrAdminTask = new DataAccessLayer.Admin.TaskManager();
			mgrAdminTask.SaveTask(adminTask, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Admin.Task> Records = new List<CommonLayer.Data.Model.Admin.Task>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
