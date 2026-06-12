using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlBanquetProcess : XmlCollection
	{
		public XmlBanquetProcess()
			: base("Banquet", "Process")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			foreach (var record in mgr.GetBanquetProcessList())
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
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			foreach (var record in mgr.GetBanquetProcessList())
			{
				FileName = "BanquetProcess-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetProcess));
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
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			var record = mgr.GetBanquetProcess(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "BanquetProcess-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetProcess));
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
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveBanquetProcess(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetProcess));
			foreach (var file in Folder.GetFiles("BanquetProcess-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var banquetProcess = (CommonLayer.Data.Model.Banquets.BanquetProcess)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
				mgr.SaveBanquetProcess(banquetProcess, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetProcess));
			StreamReader reader = new StreamReader(FileFullName);
			var banquetProcess = (CommonLayer.Data.Model.Banquets.BanquetProcess)serializer.Deserialize(reader);
			var mgrBanquetProcesss = new DataAccessLayer.Banquets.BanquetProcessManager();
			mgrBanquetProcesss.SaveBanquetProcess(banquetProcess, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Banquets.BanquetProcess> Records = new List<CommonLayer.Data.Model.Banquets.BanquetProcess>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
