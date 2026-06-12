using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	// TODO Nidhi
	public partial class MemberController : ControllerBase
	{
		[HttpPost("~/api/Membership/Create")]
		public ActionResult<string> Create(CommonLayer.Data.Model.Membership.Member member)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var result = mgrMembers.Create(member);
				return Ok(JsonSerializer.Serialize<string>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddAddress")]
		public ActionResult<string> AddAddress(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var result = mgr.AddAddress(memberSoid);
				return Ok(JsonSerializer.Serialize<string>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteAddress/{addressSoid}")]
		public ActionResult DeleteAddress(string memberSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeleteAddress(memberSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddPhoneNumber")]
		public ActionResult<string> AddPhoneNumber(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AddPhoneNumber(memberSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeletePhoneNumber/{addressSoid}")]
		public ActionResult DeletePhoneNumber(string memberSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeletePhoneNumber(memberSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddEmailAddress")]
		public ActionResult<string> AddEmailAddress(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AddEmailAddress(memberSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteEmailAddress/{addressSoid}")]
		public ActionResult DeleteEmailAddress(string memberSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeleteEmailAddress(memberSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddProbation")]
		public ActionResult<string> AddProbation(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AddProbation(memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteProbation/{soid}")]
		public ActionResult DeleteProbation(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				DeleteProbation(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddLeave")]
		public ActionResult<string> AddLeave(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AddLeave(memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteLeave/{soid}")]
		public ActionResult DeleteLeave(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				DeleteLeave(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AddTranscript")]
		public ActionResult<string> AddTranscript(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AddTranscript(memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteTranscript/{soid}")]
		public ActionResult DeleteTranscript(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				DeleteTranscript(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/UpdateProbation")]
		public ActionResult<UpdateResult> UpdateProbation(string fieldName, string data)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateProbation(fieldName, data);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/GetProbations")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Membership.Probation>> GetProbations()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetProbations();
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Membership.Probation>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/GetLeaves")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Membership.Leave>> GetLeaves()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetLeaves();
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Membership.Leave>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/MemberNotes/{Soid}")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Membership.Note>> GetNoteList(string Soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetNoteList(Soid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }

		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/ExportMembers")]
		public ActionResult<string> ExportMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.ExportMembers();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <param name="path"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/ImportMembers")]
		public ActionResult ImportMembers(string fileName, string path)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.ImportMembers(fileName, path);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="username"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/userNameExists/{username}")]
		public ActionResult<bool> AlreadyExistsUserName(string username)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AlreadyExistsUserName(username);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }

		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/RefreshAllMembers")]
		public ActionResult RefreshAllMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.RefreshAllMembers();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/{memberSoid}/RefreshMember")]
		public ActionResult RefreshMember(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.RefreshMember(memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/ArchiveMember")]
		public ActionResult ArchiveMember(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.ArchiveMember(memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/AdvanceCollegeYear")]
		public ActionResult AdvanceCollegeYear()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.AdvanceCollegeYear(authentication.UserSoid, authentication.UserName);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/ResetSQLDataAndCandidates")]
		public ActionResult ResetSQLDataAndCandidates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.ResetSQLDataAndCandidates();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Member/{memberSoid}/TranscriptList")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Transcript>> GetTranscripts(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var result = mgr.GetTranscripts(memberSoid).ToList();
				return Ok(JsonSerializer.Serialize(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeletePicture/{pictureSoid}")]
		public ActionResult DeletePicturStringifyDates(string memberSoid, string pictureSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeletePicture(memberSoid, pictureSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <param name="status"></param>
		/// <param name="staffSoid"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/UpdatePicture")]
		public ActionResult<string> UpdatePicture(string memberSoid, string pictureSoid, string status, string staffSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdatePicture(memberSoid, pictureSoid, status, staffSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/AssignPicture/{pictureSoid}")]
		public ActionResult AssignPicture(string memberSoid, string pictureSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.AssignPicture(memberSoid, pictureSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		public class Report
		{
			public string? Title { get; set; }
			public string? Description { get; set; }
			public List<Dictionary<string, string>> Filters { get; set; } = new List<Dictionary<string, string>>();
			public List<Dictionary<string, string>> IncludedColumns { get; set; } = new List<Dictionary<string, string>>();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="report"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/RequestReport")]
		public ActionResult<string> RequestReport(Report report)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.RequestReport(report.Filters, report.IncludedColumns);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		//[HttpPost("~/api/Membership/Members/SaveReport")]
		//public ActionResult<string> SaveReport(Report report)
		//{
		//	try
		//	{
		//		var authentication = new Models.Authentication(Request, "NCSF");
		//		var mgr = new BusinessLayer.Membership.MemberManager();
		//		var response = mgr.SaveReport(report.Title, report.Description, report.Filters, report.IncludedColumns);
		//		return new ContentResult
		//		{
		//			Content = JsonSerializer.Serialize<string>(response),
		//			ContentType = "application/json",
		//			StatusCode = (int)HttpStatusCode.OK
		//		};
		//	}
		//	catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
		//	catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		//}

		//[HttpPost("~/api/Membership/Members/ExportmembersReport")]
		//public ActionResult<string> ExportmembersReport(Report report)
		//{
		//	try
		//	{
		//		var authentication = new Models.Authentication(Request, "NCSF");
		//		var mgr = new BusinessLayer.Membership.MemberManager();
		//		var response = mgr.ExportmembersReport(report.Filters, report.IncludedColumns);
		//		return new ContentResult
		//		{
		//			Content = JsonSerializer.Serialize<string>(response),
		//			ContentType = "application/json",
		//			StatusCode = (int)HttpStatusCode.OK
		//		};
		//	}
		//	catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
		//	catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		//}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/{memberSoid}/SendEmailPasswordRecovery")]
		public ActionResult SendEmailPasswordRecovery(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetTranscripts(memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/{memberSoid}/SendEmailNewSiteCredentials")]
		public ActionResult SendEmailNewSiteCredentials(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SendEmailNewSiteCredentials(memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/{memberSoid}/SendEmailWelcomeNewStudent")]
		public ActionResult SendEmailWelcomeNewStudent(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SendEmailWelcomeNewStudent(memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="documentSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/SetDocumentRSVP/{documentSoid}")]
		public ActionResult SetDocumentRSVP(string memberSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SetDocumentRSVP(memberSoid, documentSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/SetPrimaryAddress/{soid}")]
		public ActionResult SetPrimaryAddress(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SetPrimaryAddress(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/SetPrimaryPhoneNumber/{soid}")]
		public ActionResult SetPrimaryPhoneNumber(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SetPrimaryPhoneNumber(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="soid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/{memberSoid}/SetPrimaryEmailAddress/{soid}")]
		public ActionResult SetPrimaryEmailAddress(string memberSoid, string soid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.SetPrimaryEmailAddress(memberSoid, soid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/FixLinks")]
		public ActionResult FixLinks()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				//mgr.FixLinks();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Members/FixAdvisorLinks")]
		public ActionResult FixAdvisorLinks()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				//mgr.FixAdvisorLinks();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/YearChangeMembers")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange>> GetYearChangeMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetYearChangeMembers();
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Membership.MemberYearChange>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Members/SchoolYear")]
		public ActionResult DownloadSchoolYear()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				string fileFullName = mgr.ExportYearChangeMembers();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/ExportStudents")]
		public ActionResult<string> ExportStudents()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.ExportStudents();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/AdvisorList")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Member>> GetAdvisorList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetMemberList().Where(m => m.IsAdvisor == true).OrderBy(m => m.NameLast).ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="checkSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Members/{memberSoid}/DeleteMemberCheck/{checkSoid}")]
		public ActionResult DeleteMemberCheck(string memberSoid, string checkSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeleteMemberCheck(memberSoid, checkSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberName"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/{memberName}/SearchMember")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberSummary>> SearchMember(string memberName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.SearchMember(StringHelper.Base64Decode(memberName));
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// Search Member based on filter, with or without pagination and returns a summary version of Member.
		/// </summary>
		[HttpPost("~/api/Membership/Members/SearchSummary")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberSummary>> SearchSummary(CommonLayer.Data.Filter.Membership.Member filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.SearchSummary(filter).ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.Backup();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Members/Short")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberShort>> GetMembersShort()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetMemberShortList().ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Members/Expertise")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberShort>> GetExpertise()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetExpertise().ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateAddress")]
		public ActionResult<UpdateResult> UpdateAddress(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				changeRequest.UserSoid = authentication.UserSoid;
				changeRequest.UserName = authentication.UserName;
				var response = mgr.UpdateAddress(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdatePhoneNumber")]
		public ActionResult<UpdateResult> UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdatePhoneNumber(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateEmailAddress")]
		public ActionResult<UpdateResult> UpdateEmailAddress(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateEmailAddress(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateTranscript")]
		public ActionResult<UpdateResult> UpdateTranscript(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateTranscript(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateCheck")]
		public ActionResult<UpdateResult> UpdateCheck(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateCheck(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateProbation")]
		public ActionResult<UpdateResult> UpdateProbation(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateProbation(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Members/UpdateLeave")]
		public ActionResult<UpdateResult> UpdateLeave(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.UpdateLeave(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		#region Backup & Restore
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Members/Membership/Download")]
		public ActionResult DownloadMembership()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				string fileFullName = mgr.DownloadBackup();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/json", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="file"></param>
		/// <returns></returns>
		[HttpPost("~/api/Members/Membership/Upload")]
		public ActionResult UploadMembership([FromForm] IFormFile file)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				if (file == null)
					throw new Exception("File is required.");
				FileInfo fileInfo = IOHelper.TargetDocument(file.FileName, "Membership");
				using (var stream = new FileStream(fileInfo.FullName, FileMode.Create))
					file.CopyTo(stream);
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.ImportPackage(fileInfo.FullName);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
		#endregion

		[HttpGet("~/api/Member/Access/{token}")]
		public ActionResult<CommonLayer.Data.API.Admin.LoginUser> AccessMember(string token)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.AccessMember(token);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Member/{userSoid}/HasBanquetRSVP")] // TODO: move to Banquet controller
		public ActionResult<bool> HasBanquetRSVPj(string userSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgrBanquetProcesses.HasBanquetRSVP(userSoid);
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Member/{userSoid}/Banquet")]
		public ActionResult<Dictionary<string, string>> GetBanquetInfo(string userSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgrBanquetProcesses.GetBanquetInfo(userSoid);
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Member/{memberSoid}/Banquet/{banquetSoid}")]
		public ActionResult RefreshMemberBanquet(string memberSoid, string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrBanquetProcesses = new BusinessLayer.Banquets.BanquetProcessManager();
				mgrBanquetProcesses.RefreshMemberBanquet(memberSoid, banquetSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpDelete("~/api/Membership/Member/{memberSoid}/Document/{documentKey}")]
		public ActionResult DeleteMemberDocument(string memberSoid, string documentKey)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.DeleteMemberDocument(memberSoid, documentKey);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Member/{memberSoid}/Token")]
		public ActionResult<string> GetMemberToken(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var member = mgrMembers.GetMember(memberSoid);
				string token = $"{member.Soid}|{member.Reference}";
				return Ok(token);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPost("~/api/Membership/Member/{memberSoid}/Banquet/{banquetSoid}/RSVP")]
		public ActionResult RecordBanquetRSVP(string memberSoid, string banquetSoid, [FromBody] CommonLayer.Data.API.Membership.BanquetRSVP options)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.RecordBanquetRSVP(memberSoid, banquetSoid, options);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Member/{studentSoid}/CacheStudentOnAdvisor")]
		public ActionResult CacheStudentOnAdvisor(string studentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.CacheStudentOnAdvisor(studentSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Member/{advisorSoid}/CacheAdvisorOnStudents")]
		public ActionResult CacheAdvisorOnStudents(string advisorSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.CacheAdvisorOnStudents(advisorSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Member/{memberSoid}/RefreshCache")]
		public ActionResult RefreshCache(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.RefreshCache(memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Members/RefreshAdvisorStudentCache")]
		public ActionResult RefreshAdvisorStudentCache()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.RecacheAll();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Membership/Members/StringifyDates")]
		public ActionResult StringifyDates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				mgrMembers.StringifyDates();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Membership/Members/ExcelAdvisorStudentRelationships")]
		public ActionResult<string> ExcelAdvisorStudentRelationships()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var response = mgrMembers.ExcelAdvisorStudentRelationships();
				return Ok(response);
			}
			catch (AuthenticationException aex)
			{
				return Unauthorized(aex.Message);
			}
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
	}
}
