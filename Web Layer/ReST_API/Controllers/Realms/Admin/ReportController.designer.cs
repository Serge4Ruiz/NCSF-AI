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
	[Route("api/Admin/Report")]
	public partial class ReportController : ControllerBase
	{
		/// <summary>
		/// Get list of Report with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Admin.Report>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var response = mgr.GetReportList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Admin.Report>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Report
		/// </summary>
		[HttpGet("~/api/Admin/ReportList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var response = mgr.GetDocumentCount();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<long>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Search Report based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Admin/ReportList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Admin.Report>> Search(CommonLayer.Data.Filter.Admin.Report filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Admin.Report>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Report based on it's ID.
		/// </summary>
		[HttpGet("{reportSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Report> Get(string reportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var response = mgr.GetReport(reportSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Report>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Report.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Admin.Report> Add(CommonLayer.Data.Model.Admin.Report report)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				report.CreatedOn = DateTime.UtcNow;
				report.CreatedBy = authentication.UserName;
				report.CreatedID = authentication.UserSoid;
				report.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Admin.ReportManager();
				report.Soid = mgr.SaveReport(report);
				var response = new CommonLayer.Data.API.Admin.Report(report);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Admin.Report>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Report.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Admin.Report> reportList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				foreach (var report in reportList)
				{
					report.CreatedOn = DateTime.UtcNow;
					report.CreatedBy = authentication.UserName;
					report.CreatedID = authentication.UserSoid;
					report.CreatedAt = authentication.IP;
					report.Soid = mgr.SaveReport(report);
				}
				var response = mgr.GetReportList().Count();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Edits a single Report field.
		/// </summary>
		[HttpPost("{reportSoid}")]
		public ActionResult<UpdateResult> UpdateField(string reportSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Admin.ReportManager();
				var report = mgr.GetReport(reportSoid);
				var update = report.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveReport(report);
				var response = update;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Report
		/// </summary>
		[HttpPatch("{reportSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string reportSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Admin.Report> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var resultList = mgr.Update(authentication.UserSoid, authentication.UserName, update);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<UpdateResult>>(resultList),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Report
		/// </summary>
		[HttpPatch("{reportSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.Report> Update(string reportSoid, CommonLayer.Data.Model.Admin.Report item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.Report>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Report
		/// </summary>
		[HttpDelete("{reportSoid}")]
		public ActionResult Delete(string reportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportManager();
				mgr.DeleteReport(reportSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}


	}
}