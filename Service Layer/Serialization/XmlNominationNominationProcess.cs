using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlNominationNominationProcess : XmlCollection
	{
		public XmlNominationNominationProcess()
			: base("Nomination", "NominationProcess")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			foreach (var record in mgr.GetNominationProcessList())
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
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			foreach (var record in mgr.GetNominationProcessList())
			{
				FileName = "NominationProcess-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.NominationProcess));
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
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			var record = mgr.GetNominationProcess(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "NominationProcess-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.NominationProcess));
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
			var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveNominationProcess(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.NominationProcess));
			foreach (var file in Folder.GetFiles("NominationProcess-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var nominationNominationProcess = (CommonLayer.Data.Model.Nomination.NominationProcess)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Nomination.NominationProcessManager();
				mgr.SaveNominationProcess(nominationNominationProcess, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.NominationProcess));
			StreamReader reader = new StreamReader(FileFullName);
			var nominationNominationProcess = (CommonLayer.Data.Model.Nomination.NominationProcess)serializer.Deserialize(reader);
			var mgrNominationProcess = new DataAccessLayer.Nomination.NominationProcessManager();
			mgrNominationProcess.SaveNominationProcess(nominationNominationProcess, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Nomination.NominationProcess> Records = new List<CommonLayer.Data.Model.Nomination.NominationProcess>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
