using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Nomination;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Nomination
{
	public partial class CandidateController : ControllerBase
	{
		[HttpPost("~/api/Nomination/Candidates/CreateCandidates")]
		public ActionResult CreateCandidates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.CreateCandidates();
				return NoContent();
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/FixMissingFields")]
		public ActionResult FixMissingFields()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.FixMissingFields();
				return new ContentResult { StatusCode = (int)HttpStatusCode.NoContent };
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/Current")]
		public ActionResult<List<Candidate>> GetCurrentCandidates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var candidates = mgr.GetCurrentCandidates();
				return Ok(JsonSerializer.Serialize<List<Candidate>>(candidates));
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/Members")]
		public ActionResult<List<Candidate>> GetMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var candidates = mgr.GetMembers();
				return Ok(JsonSerializer.Serialize<List<Candidate>>(candidates));
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/ResetCandidates")]
		public ActionResult ResetCandidates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.ResetCandidates();
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/RefreshStatuses")]
		public ActionResult RefreshStatuses()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.RefreshStatuses();
				return new ContentResult { StatusCode = (int)HttpStatusCode.NoContent };
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/CandidateCountByStatus")]
		public ActionResult<int> CandidateCountByStatus(string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.CandidateCountByStatus(status);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/ToggleCandidateStatus")]
		public ActionResult ToggleCandidateStatus(string soid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.ToggleCandidateStatus(soid, status);
				return NoContent();
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/Decisions/Statistics")]
		public ActionResult<Dictionary<string, int>> GetDecisionStatistics()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var result = mgr.GetDecisionStatistics();
				return Ok(JsonSerializer.Serialize<Dictionary<string, int>>(result));
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/{soid}/ToggleCandidateDecision")]
		public ActionResult<Dictionary<string, int>> ToggleCandidateDecision(string soid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.ToggleCandidateDecision(soid, status);
				var result = mgr.GetDecisionStatistics();
				return Ok(JsonSerializer.Serialize<Dictionary<string, int>>(result));
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/ResetDecisions")]
		public ActionResult<Dictionary<string, int>> ResetDecisions()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.ResetDecisions();
				var result = mgr.GetDecisionStatistics();
				return Ok(JsonSerializer.Serialize<Dictionary<string, int>>(result));
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/CreateMembers")]
		public ActionResult CreateMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.CreateMembers();
				return NoContent();
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidates")]
		public ActionResult<string> ExportCandidates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidates();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidates4Interview")]
		public ActionResult<string> ExportCandidates4Interview()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidates4Interview();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidates4MailMerge")]
		public ActionResult<string> ExportCandidates4MailMerge()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidates4MailMerge();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidatesReport")]
		public ActionResult<string> ExportCandidatesReport()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidatesReport();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidatesMeals")]
		public ActionResult<string> ExportCandidatesMeals()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidatesMeals();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidatesGroups")]
		public ActionResult<string> ExportCandidatesGroups()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidatesGroups();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidatesCostSheet")]
		public ActionResult<string> ExportCandidatesCostSheet()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidatesCostSheet();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportCandidatesList")]
		public ActionResult<string> ExportCandidatesList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportCandidatesList();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportInterviewCheckIn")]
		public ActionResult<string> ExportInterviewCheckIn()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportInterviewCheckIn();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/ExportInterviewSheets")]
		public ActionResult<string> ExportInterviewSheets()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.ExportInterviewSheets();
				FileInfo info = new FileInfo(response);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpGet("~/api/Nomination/Candidates/DownloadCandidatesDecisions")]
		public ActionResult DownloadCandidatesDecisions()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				string fileFullName = mgr.ExportCandidatesDecisions();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/ImportCandidates")]
		public ActionResult ImportCandidates(string fileFullName, string path)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.ImportCandidates(fileFullName, path);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/VoidDate")]
		public ActionResult<UpdateResult> VoidDate(string soid, string fieldName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.VoidDate(soid, fieldName);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("{year}/AdjustTravelCost")]
		public ActionResult AdjustTravelCost(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.AdjustTravelCost(year);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPatch("~/api/Nomination/Candidates/{candidateSoid}/UpdateGuest/{guestSoid}")]
		public ActionResult<UpdateResult> UpdateGuest(string candidateSoid, string guestSoid, ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.UpdateGuest(request, candidateSoid, guestSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/GetMealCount")]
		public ActionResult<int> GetMealCount(string meal)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var response = mgr.GetMealCount(meal);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		//

		[HttpGet("~/api/Nomination/Candidates/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.Backup();
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Nomination/Candidates/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				mgr.Restore(clearExisting);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}


		[HttpPost("~/api/Nomination/Candidate/UpdateDistance")]
		public ActionResult<UpdateResult> UpdateDistance(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.CandidateManager();
				var candidate = mgr.GetCandidate(request.ObjectSoid);
				var response = candidate.Update(authentication.UserName, authentication.UserSoid, request.FieldName, request.Data);
				mgr.SaveCandidate(candidate);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
	}
}
