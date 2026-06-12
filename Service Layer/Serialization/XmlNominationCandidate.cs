using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlNominationCandidate : XmlCollection
	{
		public XmlNominationCandidate()
			: base("Nomination", "Candidate")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Nomination.CandidateManager();
			foreach (var record in mgr.GetCandidateList().Where(c => c.Year == DateTime.Today.Year))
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
			var mgr = new DataAccessLayer.Nomination.CandidateManager();
			foreach (var record in mgr.GetCandidateList().Where(c => c.Year == DateTime.Today.Year))
			{
				FileName = "Candidate-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Candidate));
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
			var mgr = new DataAccessLayer.Nomination.CandidateManager();
			var record = mgr.GetCandidate(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "Candidate-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Candidate));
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
			var mgr = new DataAccessLayer.Nomination.CandidateManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveCandidate(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Candidate));
			foreach (var file in Folder.GetFiles("Candidate-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var nominationCandidate = (CommonLayer.Data.Model.Nomination.Candidate)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Nomination.CandidateManager();
				mgr.SaveCandidate(nominationCandidate, null, null);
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
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Nomination.Candidate));
			StreamReader reader = new StreamReader(FileFullName);
			var nominationCandidate = (CommonLayer.Data.Model.Nomination.Candidate)serializer.Deserialize(reader);
			var mgrCandidate = new DataAccessLayer.Nomination.CandidateManager();
			mgrCandidate.SaveCandidate(nominationCandidate, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Nomination.Candidate> Records = new List<CommonLayer.Data.Model.Nomination.Candidate>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
