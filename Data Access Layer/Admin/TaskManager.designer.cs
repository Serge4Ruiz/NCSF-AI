using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Admin;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.DataAccessLayer.Admin
{
	public partial class TaskManager
	{
		public IEnumerable<Task> GetTaskList()
		{
			var db = new TaskDB();
			foreach (var task in db.GetDocuments())
				yield return task.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new TaskDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<Task> GetTaskList(int pageSize, int pageNumber)
		{
			var db = new TaskDB();
			foreach (var task in db.GetDocuments(pageSize, pageNumber))
				yield return task.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Task> Search(CommonLayer.Data.Filter.Admin.Task filter)
		{
			var db = new TaskDB();
			return db.Search(filter);
		}

		public Task GetTask(string soid)
		{
			var db = new TaskDB();
			return db.GetTask(soid);
		}

		public string SaveTask(Task task, string userSoid, string userName)
		{
			var db = new TaskDB();
			return db.SaveTask(task, userSoid, userName);
		}

		public void DeleteTask(string soid)
		{
			var db = new TaskDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Admin.TaskDB();
			mgr.Clear();
		}
	}
}
