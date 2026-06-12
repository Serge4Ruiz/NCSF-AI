using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.ServiceLayer.Membership
{
	public partial class CheckManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Check> GetCheckList()
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.GetCheckList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Check> GetCheckList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.GetCheckList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Check> Search(CommonLayer.Data.Filter.Membership.Check filter)
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.Search(filter);
		}

		public Check GetCheck(string soid)
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.GetCheck(soid);
		}

		public string SaveCheck(Check check, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			return mgr.SaveCheck(check, userSoid, userName);
		}

		public void DeleteCheck(string soid)
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			mgr.DeleteCheck(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var check = GetCheck(soid);
			if (check == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Check");
			var update = check.Update(userName, userSoid, fieldName, data);
			SaveCheck(check);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_Check.xml");
			var collection = new Collection();
			foreach (var record in GetCheckList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_Check.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveCheck(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.CheckManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Check> Records = new List<Check>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
