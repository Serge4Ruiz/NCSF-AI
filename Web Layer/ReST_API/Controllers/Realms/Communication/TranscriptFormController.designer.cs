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
	[Route("api/Communication/TranscriptForm")]
	public partial class TranscriptFormController : ControllerBase
	{
		/// <summary>
		/// Get list of TranscriptForm with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.TranscriptForm>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				var response = mgr.GetTranscriptFormList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.TranscriptForm>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of TranscriptForm
		/// </summary>
		[HttpGet("~/api/Communication/TranscriptFormList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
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
		/// Search TranscriptForm based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Communication/TranscriptFormList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm>> Search(CommonLayer.Data.Filter.Communication.TranscriptForm filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Communication.TranscriptForm>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific TranscriptForm based on it's ID.
		/// </summary>
		[HttpGet("{transcriptFormSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.TranscriptForm> Get(string transcriptFormSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				var response = mgr.GetTranscriptForm(transcriptFormSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.TranscriptForm>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new TranscriptForm.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Communication.TranscriptForm> Add(CommonLayer.Data.Model.Communication.TranscriptForm transcriptForm)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				transcriptForm.CreatedOn = DateTime.UtcNow;
				transcriptForm.CreatedBy = authentication.UserName;
				transcriptForm.CreatedID = authentication.UserSoid;
				transcriptForm.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				transcriptForm.Soid = mgr.SaveTranscriptForm(transcriptForm);
				var response = new CommonLayer.Data.API.Communication.TranscriptForm(transcriptForm);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Communication.TranscriptForm>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new TranscriptForm.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Communication.TranscriptForm> transcriptFormList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				foreach (var transcriptForm in transcriptFormList)
				{
					transcriptForm.CreatedOn = DateTime.UtcNow;
					transcriptForm.CreatedBy = authentication.UserName;
					transcriptForm.CreatedID = authentication.UserSoid;
					transcriptForm.CreatedAt = authentication.IP;
					transcriptForm.Soid = mgr.SaveTranscriptForm(transcriptForm);
				}
				var response = mgr.GetTranscriptFormList().Count();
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
		/// Edits a single TranscriptForm field.
		/// </summary>
		[HttpPost("{transcriptFormSoid}")]
		public ActionResult<UpdateResult> UpdateField(string transcriptFormSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				var transcriptForm = mgr.GetTranscriptForm(transcriptFormSoid);
				var update = transcriptForm.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveTranscriptForm(transcriptForm);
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
		/// Updates all the flexible fields of TranscriptForm
		/// </summary>
		[HttpPatch("{transcriptFormSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string transcriptFormSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.TranscriptForm> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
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
		/// Updates all the flexible fields of TranscriptForm
		/// </summary>
		[HttpPatch("{transcriptFormSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.TranscriptForm> Update(string transcriptFormSoid, CommonLayer.Data.Model.Communication.TranscriptForm item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.TranscriptForm>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a TranscriptForm
		/// </summary>
		[HttpDelete("{transcriptFormSoid}")]
		public ActionResult Delete(string transcriptFormSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.TranscriptFormManager();
				mgr.DeleteTranscriptForm(transcriptFormSoid);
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