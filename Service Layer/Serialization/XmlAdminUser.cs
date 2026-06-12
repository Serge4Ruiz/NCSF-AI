using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAdminUser : XmlCollection
	{
		public XmlAdminUser()
			: base("Admin", "User")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Admin.UserManager();
			foreach (var record in mgr.GetUserList())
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
			var mgr = new DataAccessLayer.Admin.UserManager();
			foreach (var record in mgr.GetUserList())
			{
				FileName = "User-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.User));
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
			var mgr = new DataAccessLayer.Admin.UserManager();
			var record = mgr.GetUser(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "User-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.User));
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
			var mgr = new DataAccessLayer.Admin.UserManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveUser(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.User));
			foreach (var file in Folder.GetFiles("User-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var adminUser = (CommonLayer.Data.Model.Admin.User)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Admin.UserManager();
				mgr.SaveUser(adminUser, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.User));
			StreamReader reader = new StreamReader(FileFullName);
			var adminUser = (CommonLayer.Data.Model.Admin.User)serializer.Deserialize(reader);
			var mgrAdminUser = new DataAccessLayer.Admin.UserManager();
			mgrAdminUser.SaveUser(adminUser, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Admin.User> Records = new List<CommonLayer.Data.Model.Admin.User>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
