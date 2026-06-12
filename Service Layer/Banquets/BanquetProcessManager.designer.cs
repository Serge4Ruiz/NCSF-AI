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
	public partial class BanquetProcessManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<BanquetProcess> GetBanquetProcessList()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcessList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<BanquetProcess> GetBanquetProcessList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcessList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess> Search(CommonLayer.Data.Filter.Banquets.BanquetProcess filter)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.Search(filter);
		}

		public BanquetProcess GetBanquetProcess(string soid)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.GetBanquetProcess(soid);
		}

		public string SaveBanquetProcess(BanquetProcess banquetProcess, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			return mgr.SaveBanquetProcess(banquetProcess, userSoid, userName);
		}

		public void DeleteBanquetProcess(string soid)
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			mgr.DeleteBanquetProcess(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var banquetProcess = GetBanquetProcess(soid);
			if (banquetProcess == null)
				throw new Exception("Object not found for Soid [" + soid + "] in BanquetProcess");
			var update = banquetProcess.Update(userName, userSoid, fieldName, data);
			SaveBanquetProcess(banquetProcess);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Banquets_BanquetProcess.xml");
			var collection = new Collection();
			foreach (var record in GetBanquetProcessList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Banquets_BanquetProcess.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveBanquetProcess(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Banquets.BanquetProcessManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<BanquetProcess> Records = new List<BanquetProcess>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
