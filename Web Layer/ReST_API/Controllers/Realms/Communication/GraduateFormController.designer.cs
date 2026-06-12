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
	[Route("api/Communication/GraduateForm")]
	public partial class GraduateFormController : ControllerBase
	{
		/// <summary>
		/// Get list of GraduateForm with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.GraduateForm>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				var response = mgr.GetGraduateFormList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.GraduateForm>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of GraduateForm
		/// </summary>
		[HttpGet("~/api/Communication/GraduateFormList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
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
		/// Search GraduateForm based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Communication/GraduateFormList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Communication.GraduateForm>> Search(CommonLayer.Data.Filter.Communication.GraduateForm filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Communication.GraduateForm>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific GraduateForm based on it's ID.
		/// </summary>
		[HttpGet("{graduateFormSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.GraduateForm> Get(string graduateFormSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				var response = mgr.GetGraduateForm(graduateFormSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.GraduateForm>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new GraduateForm.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Communication.GraduateForm> Add(CommonLayer.Data.Model.Communication.GraduateForm graduateForm)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				graduateForm.CreatedOn = DateTime.UtcNow;
				graduateForm.CreatedBy = authentication.UserName;
				graduateForm.CreatedID = authentication.UserSoid;
				graduateForm.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				graduateForm.Soid = mgr.SaveGraduateForm(graduateForm);
				var response = new CommonLayer.Data.API.Communication.GraduateForm(graduateForm);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Communication.GraduateForm>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new GraduateForm.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Communication.GraduateForm> graduateFormList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				foreach (var graduateForm in graduateFormList)
				{
					graduateForm.CreatedOn = DateTime.UtcNow;
					graduateForm.CreatedBy = authentication.UserName;
					graduateForm.CreatedID = authentication.UserSoid;
					graduateForm.CreatedAt = authentication.IP;
					graduateForm.Soid = mgr.SaveGraduateForm(graduateForm);
				}
				var response = mgr.GetGraduateFormList().Count();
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
		/// Edits a single GraduateForm field.
		/// </summary>
		[HttpPost("{graduateFormSoid}")]
		public ActionResult<UpdateResult> UpdateField(string graduateFormSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				var graduateForm = mgr.GetGraduateForm(graduateFormSoid);
				var update = graduateForm.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveGraduateForm(graduateForm);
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
		/// Updates all the flexible fields of GraduateForm
		/// </summary>
		[HttpPatch("{graduateFormSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string graduateFormSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.GraduateForm> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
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
		/// Updates all the flexible fields of GraduateForm
		/// </summary>
		[HttpPatch("{graduateFormSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.GraduateForm> Update(string graduateFormSoid, CommonLayer.Data.Model.Communication.GraduateForm item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.GraduateForm>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a GraduateForm
		/// </summary>
		[HttpDelete("{graduateFormSoid}")]
		public ActionResult Delete(string graduateFormSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.GraduateFormManager();
				mgr.DeleteGraduateForm(graduateFormSoid);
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