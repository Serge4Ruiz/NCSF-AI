using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection.Metadata.Ecma335;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Banquets
{
	public partial class BanquetProcessController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Banquets/BanquetProcesses/GetCurrentBanquetProcess")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetProcess> GetCurrentBanquetProcess()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetCurrentBanquetProcess();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Banquets/BanquetProcesses/ResetCurrentBanquetProcess")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetProcess> ResetCurrentBanquetProcess()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.ResetCurrentBanquetProcess();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcesses/CreateBanquets")]
		public ActionResult CreateBanquets()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.CreateBanquets();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpDelete("~/api/Banquets/BanquetProcesses/ResetBanquetProcesses")]
		public ActionResult ResetBanquetProcesses()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.ResetBanquetProcesses();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpGet("{banquetSoid}/SynchronizeBanquetWithArea")]
		public ActionResult SynchronizeBanquetWithArea(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.SynchronizeBanquetWithArea(banquetSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpPatch("{banquetSoid}/ResetAttendance")]
		public ActionResult ResetAttendance(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.ResetAttendance(banquetSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpGet("{banquetSoid}/Member/{memberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetAttendance> GetMemberToBanquet(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetParticipant(banquetSoid, memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/AddMemberToBanquet/{memberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> AddMemberToBanquet(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.AddMemberToBanquet(banquetSoid, memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/AddGuest/{attendanceSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> AddGuest(string banquetSoid, string attendanceSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.AddGuest(banquetSoid, attendanceSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="guestSoid"></param>
		/// <returns></returns>
		[HttpDelete("{banquetSoid}/RemoveMemberFromBanquet/{attendanceSoid}/Delete/{guestSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> RemoveGuest(string banquetSoid, string attendanceSoid, string guestSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.RemoveGuest(banquetSoid, attendanceSoid, guestSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpDelete("{banquetSoid}/RemoveMemberFromBanquet/{memberSoid}")]
		public ActionResult RemoveMemberFromBanquet(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.RemoveMemberFromBanquet(banquetSoid, memberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/AddTable")]
		public ActionResult AddTable(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.AddTable(banquetSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpDelete("{banquetSoid}/RemoveTable")]
		public ActionResult RemoveTable(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.RemoveTable(banquetSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoids"></param>
		/// <param name="tableIndex"></param>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcess/{banquetSoid}/Attendee/{attendanceSoids}/Table/{tableIndex}/AssignTable")]
		public ActionResult AssignTable(string banquetSoid, string attendanceSoids, int tableIndex)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.AssignTable(banquetSoid, attendanceSoids, tableIndex);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpDelete("~/api/Banquets/BanquetProcess/{banquetSoid}/Attendee/{attendanceSoid}")]
		public ActionResult DeleteAttendeeFromTable(string banquetSoid, string attendanceSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.UnassignTable(banquetSoid, attendanceSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="present"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/SetAttendanceStatus/{attendanceSoid}/IsPresent/{present}")]
		public ActionResult SetAttendanceStatus(string banquetSoid, string attendanceSoid, bool present)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.SetAttendanceStatus(banquetSoid, attendanceSoid, present);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="guestSoid"></param>
		/// <param name="present"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/SetAttendanceGuestStatus/{attendanceSoid}/Guest/{guestSoid}/IsPresent/{present}")]
		public ActionResult SetAttendanceGuestStatus(string banquetSoid, string attendanceSoid, string guestSoid, bool present)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.SetAttendanceGuestStatus(banquetSoid, attendanceSoid, guestSoid, present);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Banquets/BanquetProcesses/UpdateBanquet")]
		public ActionResult<UpdateResult> UpdateBanquet(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				changeRequest.UserSoid = authentication.UserSoid;
				changeRequest.UserName = authentication.UserName;
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.UpdateBanquet(changeRequest);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Banquets/BanquetProcesses/{banquetSoid}/UpdateBanquetAttendance")]
		public ActionResult<UpdateResult> UpdateBanquetAttendance(string banquetSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.UpdateBanquetAttendance(banquetSoid, change);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="attendanceSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Banquets/BanquetProcesses/{banquetSoid}/UpdateBanquetGuest/{attendanceSoid}")]
		public ActionResult<UpdateResult> UpdateBanquetGuest(string banquetSoid, string attendanceSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.UpdateBanquetGuest(banquetSoid, attendanceSoid, change);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[HttpGet("{id}/GetBanquet")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> GetBanquet(string id)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetBanquet(id);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpGet("/api/Banquets/BanquetProcess/{banquetSoid}/ExportBanquetMeals")]
		public ActionResult ExportBanquetMeals(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				string fileFullName = mgr.ExportBanquetMeals(banquetSoid);
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/SendEmailBanquetInvitation")]
		public ActionResult<int> SendEmailBanquetInvitation(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.SendEmailBanquetInvitation(banquetSoid);
				return Ok(JsonSerializer.Serialize<int>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpPost("{banquetSoid}/SendEmailBanquetInvitation/{memberSoid}")]
		public ActionResult<int> SendEmailBanquetInvitation(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.SendEmailBanquetInvitation(memberSoid, banquetSoid);
				return Ok(JsonSerializer.Serialize<int>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Banquet/BanquetProcesses/{banquetSoid}/TestBanquetEmails")]
		public ActionResult TestBanquetEmails(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var result = mgr.TestBanquetEmails(banquetSoid);
				return Ok(result);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Banquet/BanquetProcesses/RelinkMembersToBanquets")]
		public ActionResult<string> RelinkMembersToBanquets()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.RelinkMembersToBanquets();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Banquet/BanquetProcess/{banquetSoid}/Member/{memberSoid}/Info")]
		public ActionResult GetBanquetMember(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetBanquetMember(banquetSoid, memberSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Banquet/BanquetProcess/{banquetSoid}/Member/{memberSoid}/Drivers")]
		public ActionResult GetBanquetDrivers(string banquetSoid, string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetBanquetDrivers(banquetSoid, memberSoid).ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcesses/RetroVersion")]
		public ActionResult RetroVersionBanquets()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.RetroVersionBanquets();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcesses/FixDocuments")]
		public ActionResult FixDocuments()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.FixBanquetDataOnDocuments();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcesses/FixMembers")]
		public ActionResult FixMembers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.FixBanquetDataOnMembers();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Banquets/BanquetProcesses/FixMembers")]
		public ActionResult DeleteDocument()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				//mgr.();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>

		[HttpGet("~/api/Banquets/BanquetProcesses/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				mgr.Backup();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Banquets/BanquetProcesses/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
