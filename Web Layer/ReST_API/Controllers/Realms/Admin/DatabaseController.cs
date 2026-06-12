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
	[Route("api/Admin/Database")]
	public partial class DatabaseController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		[HttpGet("~/api/Admin/Database/ConvertSchools")]
		public ActionResult ConvertSchools()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.DataManager();
				mgr.ConvertSchools();
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// 
		/// </summary>
		[HttpGet("~/api/Admin/Database/VerifyNominationData")]
		public ActionResult<string> VerifyNominationData()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.DataManager();
				var result = mgr.VerifyNominationData();
				return Ok(result);
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		[HttpGet("~/api/Admin/Database/ConvertApplications")]
		public ActionResult ConvertApplications()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.DataManager();
				mgr.ConvertApplications();
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		[HttpPost("~/api/Admin/Database/AdvisorsStudents")]
		public ActionResult RecacheAdvisorsAndStudents()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.DataManager();
				mgr.ConvertApplications();
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
	}
}