using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	public partial class CheckController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Checks/CheckDates")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Membership.Check>> CheckDates()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				var response = mgr.CheckDates();
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Membership.Check>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Checks/{date}/GetChecksForDate")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Membership.Check>> GetChecksForDate(string date)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				var response = mgr.GetChecksForDate(date);
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Membership.Check>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Checks/{fileName}/ImportChecks")]
		public ActionResult ImportChecks(string fileName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.ImportChecks(fileName);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="check"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Checks/CreateCheck")]
		public ActionResult CreateCheck(CommonLayer.Data.Model.Membership.Check check)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.CreateCheck(check.StudentSoid, check.PrintedOnDate, check.Amount, check.CheckNumber);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Checks/AssociateChecks")]
		public ActionResult AssociateChecks()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.AssociateChecks();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="date"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Checks/DeleteBatch")]
		public ActionResult DeleteBatch(DateTime date)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.DeleteBatch(date);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Checks/{checkSoid}/RemoveCheck")]
		public ActionResult RemoveCheck(string checkSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.RemoveCheck(checkSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Checks/FixChecks")]
		public ActionResult FixChecks()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.FixChecks();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="checkSoid"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/Checks/{checkSoid}/RefreshCheck")]
		public ActionResult RefreshCheck(string checkSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.RefreshCheck(checkSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="check"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Checks/SaveCheck")]
		public ActionResult SaveCheck(CommonLayer.Data.Model.Membership.Check check)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.SaveCheck(check.Soid, check.PrintedOnDate, check.Amount, check.CheckNumber);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Checks/{fileFullName}/DeleteCheckFile")]
		public ActionResult DeleteCheckFile(string fileFullName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.DeleteCheckFile(fileFullName);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Checks/{fileFullName}/SampleCheckFile")]
		public ActionResult<string> SampleCheckFile(string fileFullName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				var result = mgr.SampleCheckFile(fileFullName);
				return Ok(JsonSerializer.Serialize(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Checks/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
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
		[HttpPost("~/api/Membership/Checks/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.CheckManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
