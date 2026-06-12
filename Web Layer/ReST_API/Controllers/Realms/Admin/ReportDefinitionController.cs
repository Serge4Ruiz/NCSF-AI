using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Admin
{
	public partial class ReportDefinitionController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Admin/ReportDefinitions/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportDefinitionManager();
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
		[HttpPost("~/api/Admin/ReportDefinitions/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportDefinitionManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpGet("~/api/Admin/Reports/Download/{b64FileName}")]
		public ActionResult Download(string b64FileName)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.ReportDefinitionManager();
				string fileFullName = b64FileName.Base64Decode();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
