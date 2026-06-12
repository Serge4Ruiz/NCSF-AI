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
	public partial class ReportManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Report> GetReportList()
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.GetReportList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Report> GetReportList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.GetReportList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Report> Search(CommonLayer.Data.Filter.Admin.Report filter)
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.Search(filter);
		}

		public Report GetReport(string soid)
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.GetReport(soid);
		}

		public string SaveReport(Report report, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			return mgr.SaveReport(report, userSoid, userName);
		}

		public void DeleteReport(string soid)
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			mgr.DeleteReport(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var report = GetReport(soid);
			if (report == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Report");
			var update = report.Update(userName, userSoid, fieldName, data);
			SaveReport(report);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_Report.xml");
			var collection = new Collection();
			foreach (var record in GetReportList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Admin_Report.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveReport(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Admin.ReportManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Report> Records = new List<Report>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
