using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlAdminReportDefinition : XmlCollection
	{
		public XmlAdminReportDefinition()
			: base("Admin", "ReportDefinition")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			foreach (var record in mgr.GetReportDefinitionList())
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
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			foreach (var record in mgr.GetReportDefinitionList())
			{
				FileName = "ReportDefinition-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.ReportDefinition));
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
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			var record = mgr.GetReportDefinition(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "ReportDefinition-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.ReportDefinition));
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
			var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveReportDefinition(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.ReportDefinition));
			foreach (var file in Folder.GetFiles("ReportDefinition-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var adminReportDefinition = (CommonLayer.Data.Model.Admin.ReportDefinition)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Admin.ReportDefinitionManager();
				mgr.SaveReportDefinition(adminReportDefinition, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Admin.ReportDefinition));
			StreamReader reader = new StreamReader(FileFullName);
			var adminReportDefinition = (CommonLayer.Data.Model.Admin.ReportDefinition)serializer.Deserialize(reader);
			var mgrAdminReportDefinition = new DataAccessLayer.Admin.ReportDefinitionManager();
			mgrAdminReportDefinition.SaveReportDefinition(adminReportDefinition, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Admin.ReportDefinition> Records = new List<CommonLayer.Data.Model.Admin.ReportDefinition>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
