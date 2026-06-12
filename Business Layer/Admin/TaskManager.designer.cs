using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Admin;

namespace NCSF.Portal.BusinessLayer.Admin
{
	public partial class TaskManager
	{
		public IEnumerable<Task> GetTaskList()
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.GetTaskList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.GetDocumentCount();
		}

		public List<Task> GetTaskList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetTaskList().ToList();
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.GetTaskList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Admin.Task> Search(CommonLayer.Data.Filter.Admin.Task filter)
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.Search(filter);
		}

		public Task GetTask(string soid)
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.GetTask(soid);
		}

		public string SaveTask(Task task)
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			return mgr.SaveTask(task);
		}

		public void DeleteTask(string soid)
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			mgr.DeleteTask(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "Task", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.Task> update)
		{
			var resultList = new List<UpdateResult>();
			var dbTask = GetTask(update.Item.Soid);
			var fieldNames = new List<string>() { "OriginatorSoid", "OriginatorName", "AssigneeSoid", "AssigneeName", "Status", "Priority", "UpdatedOn", "DueOn", "Category", "Tags", "Subject", "Description", "Resolution", "VersionFound", "VersionFixed" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbTask.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveTask(dbTask);
			return resultList;
		}

		public CommonLayer.Data.Model.Admin.Task Update(string userSoid, string userName, CommonLayer.Data.Model.Admin.Task item)
		{
			var dbTask = GetTask(item.Soid);
			var fieldNames = new List<string>() { "OriginatorSoid", "OriginatorName", "AssigneeSoid", "AssigneeName", "Status", "Priority", "UpdatedOn", "DueOn", "Category", "Tags", "Subject", "Description", "Resolution", "VersionFound", "VersionFixed" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbTask.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveTask(dbTask);
			return GetTask(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Admin.TaskManager();
			mgr.Clear();
		}
	}
}
