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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Communication
{
	[ApiController]
	[Route("api/Communication/StudentEvaluation")]
	public partial class StudentEvaluationController : ControllerBase
	{
		/// <summary>
		/// Get list of StudentEvaluation with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.StudentEvaluation>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				var response = mgr.GetStudentEvaluationList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.StudentEvaluation>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of StudentEvaluation
		/// </summary>
		[HttpGet("~/api/Communication/StudentEvaluationList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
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
		/// Search StudentEvaluation based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Communication/StudentEvaluationList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation>> Search(CommonLayer.Data.Filter.Communication.StudentEvaluation filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Communication.StudentEvaluation>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific StudentEvaluation based on it's ID.
		/// </summary>
		[HttpGet("{studentEvaluationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.StudentEvaluation> Get(string studentEvaluationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				var response = mgr.GetStudentEvaluation(studentEvaluationSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.StudentEvaluation>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new StudentEvaluation.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Communication.StudentEvaluation> Add(CommonLayer.Data.Model.Communication.StudentEvaluation studentEvaluation)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				studentEvaluation.CreatedOn = DateTime.UtcNow;
				studentEvaluation.CreatedBy = authentication.UserName;
				studentEvaluation.CreatedID = authentication.UserSoid;
				studentEvaluation.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				studentEvaluation.Soid = mgr.SaveStudentEvaluation(studentEvaluation);
				var response = new CommonLayer.Data.API.Communication.StudentEvaluation(studentEvaluation);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Communication.StudentEvaluation>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new StudentEvaluation.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Communication.StudentEvaluation> studentEvaluationList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				foreach (var studentEvaluation in studentEvaluationList)
				{
					studentEvaluation.CreatedOn = DateTime.UtcNow;
					studentEvaluation.CreatedBy = authentication.UserName;
					studentEvaluation.CreatedID = authentication.UserSoid;
					studentEvaluation.CreatedAt = authentication.IP;
					studentEvaluation.Soid = mgr.SaveStudentEvaluation(studentEvaluation);
				}
				var response = mgr.GetStudentEvaluationList().Count();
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
		/// Edits a single StudentEvaluation field.
		/// </summary>
		[HttpPost("{studentEvaluationSoid}")]
		public ActionResult<UpdateResult> UpdateField(string studentEvaluationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				var studentEvaluation = mgr.GetStudentEvaluation(studentEvaluationSoid);
				var update = studentEvaluation.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveStudentEvaluation(studentEvaluation);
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
		/// Updates all the flexible fields of StudentEvaluation
		/// </summary>
		[HttpPatch("{studentEvaluationSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string studentEvaluationSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.StudentEvaluation> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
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
		/// Updates all the flexible fields of StudentEvaluation
		/// </summary>
		[HttpPatch("{studentEvaluationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.StudentEvaluation> Update(string studentEvaluationSoid, CommonLayer.Data.Model.Communication.StudentEvaluation item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.StudentEvaluation>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a StudentEvaluation
		/// </summary>
		[HttpDelete("{studentEvaluationSoid}")]
		public ActionResult Delete(string studentEvaluationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.StudentEvaluationManager();
				mgr.DeleteStudentEvaluation(studentEvaluationSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}


	}
}