using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.ServiceLayer.Communication
{
	public partial class NoteManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<Note> GetNoteList()
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.GetNoteList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<Note> GetNoteList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.GetNoteList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.Note> Search(CommonLayer.Data.Filter.Communication.Note filter)
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.Search(filter);
		}

		public Note GetNote(string soid)
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.GetNote(soid);
		}

		public string SaveNote(Note note, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			return mgr.SaveNote(note, userSoid, userName);
		}

		public void DeleteNote(string soid)
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			mgr.DeleteNote(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var note = GetNote(soid);
			if (note == null)
				throw new Exception("Object not found for Soid [" + soid + "] in Note");
			var update = note.Update(userName, userSoid, fieldName, data);
			SaveNote(note);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_Note.xml");
			var collection = new Collection();
			foreach (var record in GetNoteList())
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
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_Note.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveNote(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.NoteManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<Note> Records = new List<Note>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
