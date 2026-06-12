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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Nomination
{
	public partial class NominationProcessController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentProcess")]
		public ActionResult<CommonLayer.Data.API.Nomination.NominationProcess> GetCurrentProcess()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentProcess();
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.API.Nomination.NominationProcess>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpGet("~/api/Nomination/NominationProcesses/CurrentState")]
		public ActionResult<string> GetCurrentState()
		{
			try
			{
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentState();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcesses/UpdateParameter")]
		public ActionResult<UpdateResult> UpdateProcessParameter(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.UpdateCurrentProcessParameter(authentication.UserSoid, authentication.UserName, request.ObjectSoid, request.FieldName, request.Data);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentModelProcess")]
		public ActionResult<CommonLayer.Data.Model.Nomination.NominationProcess> CurrentModelProcess()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.CurrentModelProcess();
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.NominationProcess>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentModelProcess/{schoolSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Nomination> CurrentModelProcess(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentNomination(schoolSoid);
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Nomination>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentInterviewers")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.InterviewerTeam>> GetCurrentInterviewers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentInterviewers();
				return Ok(JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.InterviewerTeam>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentCalendar")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.NominationProcess.CalendarDay>> GetCurrentCalendar()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentCalendar();
				return Ok(JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.NominationProcess.CalendarDay>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentMetrics")]
		public ActionResult<CommonLayer.Data.API.Nomination.CurrrentMetrics> GetCurrentMetrics()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrrentMetrics();
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.API.Nomination.CurrrentMetrics>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/CurrentNominees")]
		public ActionResult<List<CommonLayer.Data.API.Nomination.Nomination>> GetCurrentNominees()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrrentNominations().ToList();
				return Ok(JsonSerializer.Serialize<List<CommonLayer.Data.API.Nomination.Nomination>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Update a nomination, selected by the Soid in the change object, by setting the requested field to the given value
		/// </summary>
		/// <param name="request">A Request object containing the change request</param>
		/// <returns>The Update result, after the update process</returns>
		[HttpPost("~/api/Nomination/NominationProcesses/UpdateNomination")]
		public ActionResult<UpdateResult> UpdateNomination(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				int year = DateTime.Now.Year;
				var response = mgr.UpdateNomination(year, request.ObjectSoid, request.FieldName, request.Data);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/NominationProcesses/{year}/UpdateNomination")]
		public ActionResult<UpdateResult> UpdateNomination(int year, ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.UpdateNomination(year, request.ObjectSoid, request.FieldName, request.Data);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="flag"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/NominationProcesses/ToggleNominationFlag")]
		public ActionResult ToggleNominationFlag(int year, string nominationSoid, string flag)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.ToggleNominationFlag(year, nominationSoid, flag);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/NominationProcess/{year}/DeleteNomination/{nominationSoid}")]
		public ActionResult DeleteNomination(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.DeleteNomination(year, nominationSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcess/{year}/SubmitNomination/{nominationSoid}")]
		public ActionResult SubmitNomination(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.SubmitNomination(year, nominationSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/NominationProcess/{year}/RevertNomination/{nominationSoid}")]
		public ActionResult RevertNomination(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.RevertNomination(year, nominationSoid, authentication.UserName, authentication.UserSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcesses/BuildSelectionPackage")]
		public ActionResult<string> BuildSelectionPackage()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.BuildSelectionPackage();
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/DownloadNominations")]
		public ActionResult DownloadNominations()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgrNominationProcesses = new BusinessLayer.Nomination.NominationProcessManager();
				string fileFullName = mgrNominationProcesses.ExportNominations();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcesses/DownloadNominees")]
		public ActionResult ExportNominees()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				string fileFullName = mgr.ExportNominees();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <param name="path"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcesses/ImportNominations")]
		public ActionResult ImportNominations(string fileFullName, string path)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.ImportNominations(fileFullName, path);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/NominationProcess/{year}/DeleteAllNominations")]
		public ActionResult DeleteAllNominations(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.DeleteAllNominations(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="docsSentOn"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcesses/SetDocsSentOn")]
		public ActionResult SetDocsSentOn(int year, DateTime docsSentOn)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.SetDocsSentOn(year, docsSentOn);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/NominationProcess/{year}/CopyToApplication/{nominationSoid}")]
		public ActionResult CopyToApplication(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				string applicationSoid = mgr.CopyToApplication(year, nominationSoid, authentication.UserName, authentication.UserSoid);
				return Ok(JsonSerializer.Serialize(applicationSoid));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/NominationProcess/InterviewTeams")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.InterviewTeam>> GetCurrentInterviewTeams()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetCurrentInterviewTeams().ToList();
				return Ok(JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.InterviewTeam>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/MasonicNomination")]
		public ActionResult<string> CreateMasonicNomination(CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.CreateMasonicNomination(nomination);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/NominationProcess/{year}/AddInterviewTeam")]
		public ActionResult AddInterviewTeam(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.AddInterviewTeam(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcess/{year}/AdjustTeamCount")]
		public ActionResult AdjustTeamCount(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.AdjustTeamCount(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpDelete("~/api/Nomination/NominationProcess/{year}/DeleteInterviewTeam/{interviewTeamSoid}")]
		public ActionResult DeleteInterviewTeam(int year, string interviewTeamSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.DeleteInterviewTeam(year, interviewTeamSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/NominationProcess/Team/Interviewers")]
		public ActionResult AddInterviewer([FromBody] List<CommonLayer.Data.API.Nomination.TeamMembers> teams)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.AddInterviewer(teams);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpDelete("~/api/Nomination/NominationProcess/{interviewTeamSoid}/DeleteInterviewer/{interviewerSoid}")]
		public ActionResult<string> DeleteInterviewer(string interviewTeamSoid, string interviewerSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.DeleteInterviewer(interviewTeamSoid, interviewerSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcess/{year}/ResetSchedule")]
		public ActionResult ResetSchedule(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.ResetSchedule(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/NominationProcess/{year}/CreateSchedule")]
		public ActionResult CreateSchedule(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.CreateSchedule(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcess/{year}/Resynch")]
		public ActionResult Resynch(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.Resynch(year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcesses/SwitchSlots")]
		public ActionResult SwitchSlots(int year, int slot1, int slot2)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.SwitchSlots(year, slot1, slot2);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcesses/Candidates/Assign")]
		public ActionResult AssignSlot(int year, string candidateSoid, int slot)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.AssignSlot(year, candidateSoid, slot);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/NominationProcesses/VoidDate")]
		public ActionResult<UpdateResult> VoidDate(int year, string soid, string fieldName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.VoidDate(year, soid, fieldName);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpGet("~/api/Nomination/NominationProcesses/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.Backup();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/NominationProcesses/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPost("~/api/Nomination/NominationProcesses/EncodePassword")]
		public ActionResult FixPasswordEncoding()
		{
			try
			{
				//var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.FixStudentPasswords();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}

