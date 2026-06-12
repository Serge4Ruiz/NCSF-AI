using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAdminReport : XmlCollection
	{
		public XmlAdminReport()
			: base("Admin", "Report")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Admin.ReportManager();
			foreach (var record in mgr.GetReportList())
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
			var mgr = new DataAccessLayer.Admin.ReportManager();
			foreach (var record in mgr.GetReportList())
			{
				FileName = "Report-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Report));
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
			var mgr = new DataAccessLayer.Admin.ReportManager();
			var record = mgr.GetReport(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Report-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Report));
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
			var mgr = new DataAccessLayer.Admin.ReportManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveReport(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Report));
			foreach (var file in Folder.GetFiles("Report-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var adminReport = (CommonLayer.Data.Model.Admin.Report)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Admin.ReportManager();
				mgr.SaveReport(adminReport, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.Report));
			StreamReader reader = new StreamReader(FileFullName);
			var adminReport = (CommonLayer.Data.Model.Admin.Report)serializer.Deserialize(reader);
			var mgrAdminReport = new DataAccessLayer.Admin.ReportManager();
			mgrAdminReport.SaveReport(adminReport, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Admin.Report> Records = new List<CommonLayer.Data.Model.Admin.Report>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
