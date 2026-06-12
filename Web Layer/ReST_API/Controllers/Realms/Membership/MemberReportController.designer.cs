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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	[ApiController]
	[Route("api/Membership/MemberReport")]
	public partial class MemberReportController : ControllerBase
	{
		/// <summary>
		/// Get list of MemberReport with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberReport>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var response = mgr.GetMemberReportList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberReport>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of MemberReport
		/// </summary>
		[HttpGet("~/api/Membership/MemberReportList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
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
		/// Search MemberReport based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Membership/MemberReportList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Membership.MemberReport>> Search(CommonLayer.Data.Filter.Membership.MemberReport filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Membership.MemberReport>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific MemberReport based on it's ID.
		/// </summary>
		[HttpGet("{memberReportSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReport> Get(string memberReportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var response = mgr.GetMemberReport(memberReportSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReport>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new MemberReport.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Membership.MemberReport> Add(CommonLayer.Data.Model.Membership.MemberReport memberReport)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberReport.CreatedOn = DateTime.UtcNow;
				memberReport.CreatedBy = authentication.UserName;
				memberReport.CreatedID = authentication.UserSoid;
				memberReport.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				memberReport.Soid = mgr.SaveMemberReport(memberReport);
				var response = new CommonLayer.Data.API.Membership.MemberReport(memberReport);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Membership.MemberReport>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new MemberReport.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Membership.MemberReport> memberReportList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				foreach (var memberReport in memberReportList)
				{
					memberReport.CreatedOn = DateTime.UtcNow;
					memberReport.CreatedBy = authentication.UserName;
					memberReport.CreatedID = authentication.UserSoid;
					memberReport.CreatedAt = authentication.IP;
					memberReport.Soid = mgr.SaveMemberReport(memberReport);
				}
				var response = mgr.GetMemberReportList().Count();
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
		/// Edits a single MemberReport field.
		/// </summary>
		[HttpPost("{memberReportSoid}")]
		public ActionResult<UpdateResult> UpdateField(string memberReportSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var update = memberReport.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberReport(memberReport);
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
		/// Updates all the flexible fields of MemberReport
		/// </summary>
		[HttpPatch("{memberReportSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string memberReportSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.MemberReport> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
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
		/// Updates all the flexible fields of MemberReport
		/// </summary>
		[HttpPatch("{memberReportSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReport> Update(string memberReportSoid, CommonLayer.Data.Model.Membership.MemberReport item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReport>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a MemberReport
		/// </summary>
		[HttpDelete("{memberReportSoid}")]
		public ActionResult Delete(string memberReportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				mgr.DeleteMemberReport(memberReportSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region MemberReportFilter
		/// <summary>
		/// Get list of FilterFields for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterFields")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberReportFilter>> GetFilterFieldss(string memberReportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterFields;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberReportFilter>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig FilterFields for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterFields/{memberReportFilterSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportFilter> GetFilterFields(string memberReportSoid, string memberReportFilterSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterFields.FirstOrDefault(x => x.Soid == memberReportFilterSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportFilter>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new FilterFields for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterFields")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportFilter> AddFilterFields(string memberReportSoid, CommonLayer.Data.Model.Membership.MemberReportFilter memberReportFilter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberReportFilter.CreatedOn = DateTime.UtcNow;
				memberReportFilter.CreatedBy = authentication.UserName;
				memberReportFilter.CreatedID = authentication.UserSoid;
				memberReportFilter.CreatedAt = authentication.IP;
				memberReportFilter.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				memberReport.FilterFields.Add(memberReportFilter);
				mgr.SaveMemberReport(memberReport);
				memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterFields.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportFilter>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit FilterFields field for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterFields/{memberReportFilterSoid}")]
		public ActionResult<UpdateResult> UpdateFilterFields(string memberReportSoid, string memberReportFilterSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportFilter = memberReport.FilterFields.FirstOrDefault(x => x.Soid == memberReportFilterSoid);
				if (memberReportFilter == null)
					throw new Exception("MemberReportFilter not found for ID " + memberReportFilterSoid);
				var update = memberReportFilter.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberReport(memberReport);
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
		/// Edit entire FilterFields for MemberReport
		/// </summary>);
		[HttpPatch("{memberReportSoid}/FilterFields/{memberReportFilterSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportFilter> UpdateFilterFields(string memberReportSoid, string memberReportFilterSoid, CommonLayer.Data.Model.Membership.MemberReportFilter updatedMemberReportFilter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberReportFilter.Soid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportFilter = memberReport.FilterFields.FirstOrDefault(x => x.Soid == memberReportFilterSoid);
				List<string> fieldNames = new List<string>() { "FieldName", "FieldValue", "RanBy", "FileName" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberReportFilter.GetValue(fieldName));
					memberReportFilter.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMemberReport(memberReport);
				var response = memberReport.FilterFields.FirstOrDefault(x => x.Soid == memberReportFilter.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportFilter>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes FilterFields field for MemberReport
		/// </summary>);
		[HttpDelete("{memberReportSoid}/FilterFields/{memberReportFilterSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReport> DeleteFilterFields(string memberReportSoid, string memberReportFilterSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportFilter = memberReport.FilterFields.FirstOrDefault(x => x.Soid == memberReportFilterSoid);
				if (memberReportFilter == null)
					throw new Exception("MemberReportFilter not found for ID " + memberReportFilterSoid);
				memberReport.FilterFields.Remove(memberReportFilter);
				mgr.SaveMemberReport(memberReport);
				var response = memberReport;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReport>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberReportColumn
		/// <summary>
		/// Get list of FilterColumns for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterColumns")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberReportColumn>> GetFilterColumnss(string memberReportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterColumns;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberReportColumn>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig FilterColumns for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterColumns/{memberReportColumnSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportColumn> GetFilterColumns(string memberReportSoid, string memberReportColumnSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterColumns.FirstOrDefault(x => x.Soid == memberReportColumnSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportColumn>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new FilterColumns for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterColumns")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportColumn> AddFilterColumns(string memberReportSoid, CommonLayer.Data.Model.Membership.MemberReportColumn memberReportColumn)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberReportColumn.CreatedOn = DateTime.UtcNow;
				memberReportColumn.CreatedBy = authentication.UserName;
				memberReportColumn.CreatedID = authentication.UserSoid;
				memberReportColumn.CreatedAt = authentication.IP;
				memberReportColumn.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				memberReport.FilterColumns.Add(memberReportColumn);
				mgr.SaveMemberReport(memberReport);
				memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterColumns.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportColumn>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit FilterColumns field for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterColumns/{memberReportColumnSoid}")]
		public ActionResult<UpdateResult> UpdateFilterColumns(string memberReportSoid, string memberReportColumnSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportColumn = memberReport.FilterColumns.FirstOrDefault(x => x.Soid == memberReportColumnSoid);
				if (memberReportColumn == null)
					throw new Exception("MemberReportColumn not found for ID " + memberReportColumnSoid);
				var update = memberReportColumn.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberReport(memberReport);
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
		/// Edit entire FilterColumns for MemberReport
		/// </summary>);
		[HttpPatch("{memberReportSoid}/FilterColumns/{memberReportColumnSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportColumn> UpdateFilterColumns(string memberReportSoid, string memberReportColumnSoid, CommonLayer.Data.Model.Membership.MemberReportColumn updatedMemberReportColumn)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberReportColumn.Soid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportColumn = memberReport.FilterColumns.FirstOrDefault(x => x.Soid == memberReportColumnSoid);
				List<string> fieldNames = new List<string>() { "FieldName" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberReportColumn.GetValue(fieldName));
					memberReportColumn.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMemberReport(memberReport);
				var response = memberReport.FilterColumns.FirstOrDefault(x => x.Soid == memberReportColumn.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportColumn>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes FilterColumns field for MemberReport
		/// </summary>);
		[HttpDelete("{memberReportSoid}/FilterColumns/{memberReportColumnSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReport> DeleteFilterColumns(string memberReportSoid, string memberReportColumnSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportColumn = memberReport.FilterColumns.FirstOrDefault(x => x.Soid == memberReportColumnSoid);
				if (memberReportColumn == null)
					throw new Exception("MemberReportColumn not found for ID " + memberReportColumnSoid);
				memberReport.FilterColumns.Remove(memberReportColumn);
				mgr.SaveMemberReport(memberReport);
				var response = memberReport;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReport>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberReportRun
		/// <summary>
		/// Get list of FilterRuns for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterRuns")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberReportRun>> GetFilterRunss(string memberReportSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterRuns;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberReportRun>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig FilterRuns for MemberReport
		/// </summary>);
		[HttpGet("{memberReportSoid}/FilterRuns/{memberReportRunSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportRun> GetFilterRuns(string memberReportSoid, string memberReportRunSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterRuns.FirstOrDefault(x => x.Soid == memberReportRunSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportRun>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new FilterRuns for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterRuns")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportRun> AddFilterRuns(string memberReportSoid, CommonLayer.Data.Model.Membership.MemberReportRun memberReportRun)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberReportRun.CreatedOn = DateTime.UtcNow;
				memberReportRun.CreatedBy = authentication.UserName;
				memberReportRun.CreatedID = authentication.UserSoid;
				memberReportRun.CreatedAt = authentication.IP;
				memberReportRun.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				memberReport.FilterRuns.Add(memberReportRun);
				mgr.SaveMemberReport(memberReport);
				memberReport = mgr.GetMemberReport(memberReportSoid);
				var response = memberReport.FilterRuns.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportRun>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit FilterRuns field for MemberReport
		/// </summary>);
		[HttpPost("{memberReportSoid}/FilterRuns/{memberReportRunSoid}")]
		public ActionResult<UpdateResult> UpdateFilterRuns(string memberReportSoid, string memberReportRunSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportRun = memberReport.FilterRuns.FirstOrDefault(x => x.Soid == memberReportRunSoid);
				if (memberReportRun == null)
					throw new Exception("MemberReportRun not found for ID " + memberReportRunSoid);
				var update = memberReportRun.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberReport(memberReport);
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
		/// Edit entire FilterRuns for MemberReport
		/// </summary>);
		[HttpPatch("{memberReportSoid}/FilterRuns/{memberReportRunSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReportRun> UpdateFilterRuns(string memberReportSoid, string memberReportRunSoid, CommonLayer.Data.Model.Membership.MemberReportRun updatedMemberReportRun)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberReportRun.Soid;
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportRun = memberReport.FilterRuns.FirstOrDefault(x => x.Soid == memberReportRunSoid);
				List<string> fieldNames = new List<string>() {  };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberReportRun.GetValue(fieldName));
					memberReportRun.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMemberReport(memberReport);
				var response = memberReport.FilterRuns.FirstOrDefault(x => x.Soid == memberReportRun.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReportRun>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes FilterRuns field for MemberReport
		/// </summary>);
		[HttpDelete("{memberReportSoid}/FilterRuns/{memberReportRunSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberReport> DeleteFilterRuns(string memberReportSoid, string memberReportRunSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberReportManager();
				var memberReport = mgr.GetMemberReport(memberReportSoid);
				var memberReportRun = memberReport.FilterRuns.FirstOrDefault(x => x.Soid == memberReportRunSoid);
				if (memberReportRun == null)
					throw new Exception("MemberReportRun not found for ID " + memberReportRunSoid);
				memberReport.FilterRuns.Remove(memberReportRun);
				mgr.SaveMemberReport(memberReport);
				var response = memberReport;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberReport>(response),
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