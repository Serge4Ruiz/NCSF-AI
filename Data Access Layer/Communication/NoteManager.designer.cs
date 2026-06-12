using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class NoteManager
	{
		public IEnumerable<Note> GetNoteList()
		{
			var db = new NoteDB();
			foreach (var note in db.GetDocuments())
				yield return note.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new NoteDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Note> GetNoteList(int pageSize, int pageNumber)
		{
			var db = new NoteDB();
			foreach (var note in db.GetDocuments(pageSize, pageNumber))
				yield return note.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.Note> Search(CommonLayer.Data.Filter.Communication.Note filter)
		{
			var db = new NoteDB();
			return db.Search(filter);
		}

		public Note GetNote(string soid)
		{
			var db = new NoteDB();
			return db.GetNote(soid);
		}

		public string SaveNote(Note note, string userSoid, string userName)
		{
			var db = new NoteDB();
			return db.SaveNote(note, userSoid, userName);
		}

		public void DeleteNote(string soid)
		{
			var db = new NoteDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.NoteDB();
			mgr.Clear();
		}
	}
}
