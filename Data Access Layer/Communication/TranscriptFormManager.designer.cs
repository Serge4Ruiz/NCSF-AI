using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class TranscriptFormManager
	{
		public IEnumerable<TranscriptForm> GetTranscriptFormList()
		{
			var db = new TranscriptFormDB();
			foreach (var transcriptForm in db.GetDocuments())
				yield return transcriptForm.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new TranscriptFormDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<TranscriptForm> GetTranscriptFormList(int pageSize, int pageNumber)
		{
			var db = new TranscriptFormDB();
			foreach (var transcriptForm in db.GetDocuments(pageSize, pageNumber))
				yield return transcriptForm.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm> Search(CommonLayer.Data.Filter.Communication.TranscriptForm filter)
		{
			var db = new TranscriptFormDB();
			return db.Search(filter);
		}

		public TranscriptForm GetTranscriptForm(string soid)
		{
			var db = new TranscriptFormDB();
			return db.GetTranscriptForm(soid);
		}

		public string SaveTranscriptForm(TranscriptForm transcriptForm, string userSoid, string userName)
		{
			var db = new TranscriptFormDB();
			return db.SaveTranscriptForm(transcriptForm, userSoid, userName);
		}

		public void DeleteTranscriptForm(string soid)
		{
			var db = new TranscriptFormDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.TranscriptFormDB();
			mgr.Clear();
		}
	}
}
