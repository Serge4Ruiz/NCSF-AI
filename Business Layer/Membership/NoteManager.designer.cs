using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Membership;

namespace NCSF.Portal.BusinessLayer.Membership
{
	public partial class NoteManager
	{
		public IEnumerable<Note> GetNoteList()
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.GetNoteList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.GetDocumentCount();
		}

		public List<Note> GetNoteList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetNoteList().ToList();
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.GetNoteList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Membership.Note> Search(CommonLayer.Data.Filter.Membership.Note filter)
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.Search(filter);
		}

		public Note GetNote(string soid)
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.GetNote(soid);
		}

		public string SaveNote(Note note)
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			return mgr.SaveNote(note);
		}

		public void DeleteNote(string soid)
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			mgr.DeleteNote(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Note", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.Note> update)
		{
			var resultList = new List<UpdateResult>();
			var dbNote = GetNote(update.Item.Soid);
			var fieldNames = new List<string>() { "StudentSoid", "StudentName", "AdvisorSoid", "AdvisorName", "Content", "Reviewed", "ReviewedBy", "ReviewedOn", "Comments" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbNote.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveNote(dbNote);
			return resultList;
		}

		public CommonLayer.Data.Model.Membership.Note Update(string userSoid, string userName, CommonLayer.Data.Model.Membership.Note item)
		{
			var dbNote = GetNote(item.Soid);
			var fieldNames = new List<string>() { "StudentSoid", "StudentName", "AdvisorSoid", "AdvisorName", "Content", "Reviewed", "ReviewedBy", "ReviewedOn", "Comments" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbNote.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveNote(dbNote);
			return GetNote(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Membership.NoteManager();
			mgr.Clear();
		}
	}
}
