using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlBanquetArea : XmlCollection
	{
		public XmlBanquetArea()
			: base("Banquet", "Area")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			foreach (var record in mgr.GetBanquetAreaList())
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
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			foreach (var record in mgr.GetBanquetAreaList())
			{
				FileName = "BanquetArea-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetArea));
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
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			var record = mgr.GetBanquetArea(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "BanquetArea-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetArea));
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
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveBanquetArea(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetArea));
			foreach (var file in Folder.GetFiles("BanquetArea-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var banquetArea = (CommonLayer.Data.Model.Banquets.BanquetArea)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
				mgr.SaveBanquetArea(banquetArea, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Banquets.BanquetArea));
			StreamReader reader = new StreamReader(FileFullName);
			var banquetArea = (CommonLayer.Data.Model.Banquets.BanquetArea)serializer.Deserialize(reader);
			var mgrBanquetAreas = new DataAccessLayer.Banquets.BanquetAreaManager();
			mgrBanquetAreas.SaveBanquetArea(banquetArea, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Banquets.BanquetArea> Records = new List<CommonLayer.Data.Model.Banquets.BanquetArea>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
