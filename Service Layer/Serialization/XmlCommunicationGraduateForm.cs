using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationGraduateForm : XmlCollection
	{
		public XmlCommunicationGraduateForm()
			: base("Communication", "GraduateForm")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			foreach (var record in mgr.GetGraduateFormList())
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
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			foreach (var record in mgr.GetGraduateFormList())
			{
				FileName = "GraduateForm-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.GraduateForm));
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
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			var record = mgr.GetGraduateForm(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "GraduateForm-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.GraduateForm));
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
			var mgr = new DataAccessLayer.Communication.GraduateFormManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveGraduateForm(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.GraduateForm));
			foreach (var file in Folder.GetFiles("BanquetArea-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationGraduateForm = (CommonLayer.Data.Model.Communication.GraduateForm)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.GraduateFormManager();
				mgr.SaveGraduateForm(communicationGraduateForm, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.GraduateForm));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationGraduateForm = (CommonLayer.Data.Model.Communication.GraduateForm)serializer.Deserialize(reader);
			var mgrGraduateForm = new DataAccessLayer.Communication.GraduateFormManager();
			mgrGraduateForm.SaveGraduateForm(communicationGraduateForm, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.GraduateForm> Records = new List<CommonLayer.Data.Model.Communication.GraduateForm>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
