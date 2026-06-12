using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Admin
{
	[ApiController]
	[Route("api/Admin/Task")]
	public partial class TaskController : ControllerBase
	{
		/// <summary>
		/// Get list of Task with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Admin.Task>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var response = mgr.GetTaskList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Admin.Task>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Task
		/// </summary>
		[HttpGet("~/api/Admin/TaskList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var response = mgr.GetDocumentCount();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<long>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Search Task based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Admin/TaskList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Admin.Task>> Search(CommonLayer.Data.Filter.Admin.Task filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Admin.Task>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Task based on it's ID.
		/// </summary>
		[HttpGet("{taskSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Task> Get(string taskSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var response = mgr.GetTask(taskSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Task>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Task.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Admin.Task> Add(CommonLayer.Data.Model.Admin.Task task)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				task.CreatedOn = DateTime.UtcNow;
				task.CreatedBy = authentication.UserName;
				task.CreatedID = authentication.UserSoid;
				task.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Admin.TaskManager();
				task.Soid = mgr.SaveTask(task);
				var response = new CommonLayer.Data.API.Admin.Task(task);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Admin.Task>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Task.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Admin.Task> taskList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				foreach (var task in taskList)
				{
					task.CreatedOn = DateTime.UtcNow;
					task.CreatedBy = authentication.UserName;
					task.CreatedID = authentication.UserSoid;
					task.CreatedAt = authentication.IP;
					task.Soid = mgr.SaveTask(task);
				}
				var response = mgr.GetTaskList().Count();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Edits a single Task field.
		/// </summary>
		[HttpPost("{taskSoid}")]
		public ActionResult<UpdateResult> UpdateField(string taskSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var update = task.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveTask(task);
				var response = update;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Task
		/// </summary>
		[HttpPatch("{taskSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string taskSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.Task> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var resultList = mgr.Update(authentication.UserSoid, authentication.UserName, update);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<UpdateResult>>(resultList),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Task
		/// </summary>
		[HttpPatch("{taskSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Task> Update(string taskSoid, CommonLayer.Data.Model.Admin.Task item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Task>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Task
		/// </summary>
		[HttpDelete("{taskSoid}")]
		public ActionResult Delete(string taskSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				mgr.DeleteTask(taskSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region TaskComment
		/// <summary>
		/// Get list of Comments for Task
		/// </summary>);
		[HttpGet("{taskSoid}/Comments")]
		public ActionResult<List<CommonLayer.Data.Model.Admin.TaskComment>> GetCommentss(string taskSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.Comments;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Admin.TaskComment>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Comments for Task
		/// </summary>);
		[HttpGet("{taskSoid}/Comments/{taskCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskComment> GetComments(string taskSoid, string taskCommentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.Comments.FirstOrDefault(x => x.Soid == taskCommentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Comments for Task
		/// </summary>);
		[HttpPost("{taskSoid}/Comments")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskComment> AddComments(string taskSoid, CommonLayer.Data.Model.Admin.TaskComment taskComment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				taskComment.CreatedOn = DateTime.UtcNow;
				taskComment.CreatedBy = authentication.UserName;
				taskComment.CreatedID = authentication.UserSoid;
				taskComment.CreatedAt = authentication.IP;
				taskComment.AdjustData();
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				task.Comments.Add(taskComment);
				mgr.SaveTask(task);
				task = mgr.GetTask(taskSoid);
				var response = task.Comments.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Comments field for Task
		/// </summary>);
		[HttpPost("{taskSoid}/Comments/{taskCommentSoid}")]
		public ActionResult<UpdateResult> UpdateComments(string taskSoid, string taskCommentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskComment = task.Comments.FirstOrDefault(x => x.Soid == taskCommentSoid);
				if (taskComment == null)
					throw new Exception("TaskComment not found for ID " + taskCommentSoid);
				var update = taskComment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveTask(task);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Comments for Task
		/// </summary>);
		[HttpPatch("{taskSoid}/Comments/{taskCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskComment> UpdateComments(string taskSoid, string taskCommentSoid, CommonLayer.Data.Model.Admin.TaskComment updatedTaskComment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedTaskComment.Soid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskComment = task.Comments.FirstOrDefault(x => x.Soid == taskCommentSoid);
				List<string> fieldNames = new List<string>() { "AuthorSoid", "AuthorName", "Content" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedTaskComment.GetValue(fieldName));
					taskComment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveTask(task);
				var response = task.Comments.FirstOrDefault(x => x.Soid == taskComment.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Comments field for Task
		/// </summary>);
		[HttpDelete("{taskSoid}/Comments/{taskCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Task> DeleteComments(string taskSoid, string taskCommentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskComment = task.Comments.FirstOrDefault(x => x.Soid == taskCommentSoid);
				if (taskComment == null)
					throw new Exception("TaskComment not found for ID " + taskCommentSoid);
				task.Comments.Remove(taskComment);
				mgr.SaveTask(task);
				var response = task;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Task>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region TaskHistory
		/// <summary>
		/// Get list of History for Task
		/// </summary>);
		[HttpGet("{taskSoid}/History")]
		public ActionResult<List<CommonLayer.Data.Model.Admin.TaskHistory>> GetHistorys(string taskSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.History;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Admin.TaskHistory>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig History for Task
		/// </summary>);
		[HttpGet("{taskSoid}/History/{taskHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskHistory> GetHistory(string taskSoid, string taskHistorySoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.History.FirstOrDefault(x => x.Soid == taskHistorySoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new History for Task
		/// </summary>);
		[HttpPost("{taskSoid}/History")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskHistory> AddHistory(string taskSoid, CommonLayer.Data.Model.Admin.TaskHistory taskHistory)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				taskHistory.CreatedOn = DateTime.UtcNow;
				taskHistory.CreatedBy = authentication.UserName;
				taskHistory.CreatedID = authentication.UserSoid;
				taskHistory.CreatedAt = authentication.IP;
				taskHistory.AdjustData();
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				task.History.Add(taskHistory);
				mgr.SaveTask(task);
				task = mgr.GetTask(taskSoid);
				var response = task.History.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit History field for Task
		/// </summary>);
		[HttpPost("{taskSoid}/History/{taskHistorySoid}")]
		public ActionResult<UpdateResult> UpdateHistory(string taskSoid, string taskHistorySoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskHistory = task.History.FirstOrDefault(x => x.Soid == taskHistorySoid);
				if (taskHistory == null)
					throw new Exception("TaskHistory not found for ID " + taskHistorySoid);
				var update = taskHistory.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveTask(task);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire History for Task
		/// </summary>);
		[HttpPatch("{taskSoid}/History/{taskHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskHistory> UpdateHistory(string taskSoid, string taskHistorySoid, CommonLayer.Data.Model.Admin.TaskHistory updatedTaskHistory)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedTaskHistory.Soid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskHistory = task.History.FirstOrDefault(x => x.Soid == taskHistorySoid);
				List<string> fieldNames = new List<string>() { "FieldName", "OldValue", "NewValue", "ChangeBySoid", "ChangeByName" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedTaskHistory.GetValue(fieldName));
					taskHistory.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveTask(task);
				var response = task.History.FirstOrDefault(x => x.Soid == taskHistory.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes History field for Task
		/// </summary>);
		[HttpDelete("{taskSoid}/History/{taskHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Task> DeleteHistory(string taskSoid, string taskHistorySoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskHistory = task.History.FirstOrDefault(x => x.Soid == taskHistorySoid);
				if (taskHistory == null)
					throw new Exception("TaskHistory not found for ID " + taskHistorySoid);
				task.History.Remove(taskHistory);
				mgr.SaveTask(task);
				var response = task;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Task>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region TaskAttachment
		/// <summary>
		/// Get list of Attchments for Task
		/// </summary>);
		[HttpGet("{taskSoid}/Attchments")]
		public ActionResult<List<CommonLayer.Data.Model.Admin.TaskAttachment>> GetAttchmentss(string taskSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.Attchments;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Admin.TaskAttachment>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Attchments for Task
		/// </summary>);
		[HttpGet("{taskSoid}/Attchments/{taskAttachmentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskAttachment> GetAttchments(string taskSoid, string taskAttachmentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var response = task.Attchments.FirstOrDefault(x => x.Soid == taskAttachmentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskAttachment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Attchments for Task
		/// </summary>);
		[HttpPost("{taskSoid}/Attchments")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskAttachment> AddAttchments(string taskSoid, CommonLayer.Data.Model.Admin.TaskAttachment taskAttachment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				taskAttachment.CreatedOn = DateTime.UtcNow;
				taskAttachment.CreatedBy = authentication.UserName;
				taskAttachment.CreatedID = authentication.UserSoid;
				taskAttachment.CreatedAt = authentication.IP;
				taskAttachment.AdjustData();
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				task.Attchments.Add(taskAttachment);
				mgr.SaveTask(task);
				task = mgr.GetTask(taskSoid);
				var response = task.Attchments.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskAttachment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Attchments field for Task
		/// </summary>);
		[HttpPost("{taskSoid}/Attchments/{taskAttachmentSoid}")]
		public ActionResult<UpdateResult> UpdateAttchments(string taskSoid, string taskAttachmentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskAttachment = task.Attchments.FirstOrDefault(x => x.Soid == taskAttachmentSoid);
				if (taskAttachment == null)
					throw new Exception("TaskAttachment not found for ID " + taskAttachmentSoid);
				var update = taskAttachment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveTask(task);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Attchments for Task
		/// </summary>);
		[HttpPatch("{taskSoid}/Attchments/{taskAttachmentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.TaskAttachment> UpdateAttchments(string taskSoid, string taskAttachmentSoid, CommonLayer.Data.Model.Admin.TaskAttachment updatedTaskAttachment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedTaskAttachment.Soid;
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskAttachment = task.Attchments.FirstOrDefault(x => x.Soid == taskAttachmentSoid);
				List<string> fieldNames = new List<string>() { "FileName", "Size", "Reference", "PostedBySoid", "PostedByName" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedTaskAttachment.GetValue(fieldName));
					taskAttachment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveTask(task);
				var response = task.Attchments.FirstOrDefault(x => x.Soid == taskAttachment.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.TaskAttachment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Attchments field for Task
		/// </summary>);
		[HttpDelete("{taskSoid}/Attchments/{taskAttachmentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Task> DeleteAttchments(string taskSoid, string taskAttachmentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.TaskManager();
				var task = mgr.GetTask(taskSoid);
				var taskAttachment = task.Attchments.FirstOrDefault(x => x.Soid == taskAttachmentSoid);
				if (taskAttachment == null)
					throw new Exception("TaskAttachment not found for ID " + taskAttachmentSoid);
				task.Attchments.Remove(taskAttachment);
				mgr.SaveTask(task);
				var response = task;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Task>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion


	}
}