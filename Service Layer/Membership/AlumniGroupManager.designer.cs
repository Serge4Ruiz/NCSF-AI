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
	public partial class AlumniGroupManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<AlumniGroup> GetAlumniGroupList()
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroupList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<AlumniGroup> GetAlumniGroupList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroupList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup> Search(CommonLayer.Data.Filter.Membership.AlumniGroup filter)
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.Search(filter);
		}

		public AlumniGroup GetAlumniGroup(string soid)
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.GetAlumniGroup(soid);
		}

		public string SaveAlumniGroup(AlumniGroup alumniGroup, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			return mgr.SaveAlumniGroup(alumniGroup, userSoid, userName);
		}

		public void DeleteAlumniGroup(string soid)
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			mgr.DeleteAlumniGroup(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var alumniGroup = GetAlumniGroup(soid);
			if (alumniGroup == null)
				throw new Exception("Object not found for Soid [" + soid + "] in AlumniGroup");
			var update = alumniGroup.Update(userName, userSoid, fieldName, data);
			SaveAlumniGroup(alumniGroup);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_AlumniGroup.xml");
			var collection = new Collection();
			foreach (var record in GetAlumniGroupList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Membership_AlumniGroup.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveAlumniGroup(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Membership.AlumniGroupManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<AlumniGroup> Records = new List<AlumniGroup>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
