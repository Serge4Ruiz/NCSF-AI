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
	public partial class ReportDefinitionManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<ReportDefinition> GetReportDefinitionList()
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinitionList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<ReportDefinition> GetReportDefinitionList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinitionList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Admin.ReportDefinition> Search(CommonLayer.Data.Filter.Admin.ReportDefinition filter)
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.Search(filter);
		}

		public ReportDefinition GetReportDefinition(string soid)
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.GetReportDefinition(soid);
		}

		public string SaveReportDefinition(ReportDefinition reportDefinition, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			return mgr.SaveReportDefinition(reportDefinition, userSoid, userName);
		}

		public void DeleteReportDefinition(string soid)
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			mgr.DeleteReportDefinition(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var reportDefinition = GetReportDefinition(soid);
			if (reportDefinition == null)
				throw new Exception("Object not found for Soid [" + soid + "] in ReportDefinition");
			var update = reportDefinition.Update(userName, userSoid, fieldName, data);
			SaveReportDefinition(reportDefinition);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_ReportDefinition.xml");
			var collection = new Collection();
			foreach (var record in GetReportDefinitionList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_ReportDefinition.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveReportDefinition(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<ReportDefinition> Records = new List<ReportDefinition>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
