using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Banquets;

namespace NCSF.Portal.ServiceLayer.Banquets
{
	public partial class BanquetAreaManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<BanquetArea> GetBanquetAreaList()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetAreaList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<BanquetArea> GetBanquetAreaList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetAreaList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea> Search(CommonLayer.Data.Filter.Banquets.BanquetArea filter)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.Search(filter);
		}

		public BanquetArea GetBanquetArea(string soid)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.GetBanquetArea(soid);
		}

		public string SaveBanquetArea(BanquetArea banquetArea, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			return mgr.SaveBanquetArea(banquetArea, userSoid, userName);
		}

		public void DeleteBanquetArea(string soid)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			mgr.DeleteBanquetArea(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var banquetArea = GetBanquetArea(soid);
			if (banquetArea == null)
				throw new Exception("Object not found for Soid [" + soid + "] in BanquetArea");
			var update = banquetArea.Update(userName, userSoid, fieldName, data);
			SaveBanquetArea(banquetArea);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Banquets_BanquetArea.xml");
			var collection = new Collection();
			foreach (var record in GetBanquetAreaList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Banquets_BanquetArea.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveBanquetArea(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetAreaManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<BanquetArea> Records = new List<BanquetArea>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
