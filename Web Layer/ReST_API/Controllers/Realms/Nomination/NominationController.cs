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
	[ApiController]
	public partial class NominationController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/CurrentYear/Backup")]
		public ActionResult<CommonLayer.Data.Model.Nomination.YearlyPackage> Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.YearlyPackageManager();
				var result = mgr.Backup(DateTime.Today.Year);
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.YearlyPackage>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/{year}/Backup")]
		public ActionResult<CommonLayer.Data.Model.Nomination.YearlyPackage> Backup(int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.YearlyPackageManager();
				var result = mgr.Backup(year);
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.YearlyPackage>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/CurrentYear/DownloadPackage")]
		public ActionResult DownloadPackage()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.YearlyPackageManager();
				string fileFullName = mgr.DownloadBackup(DateTime.Today.Year);
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/json", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="package"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/{year}/Restore")]
		public ActionResult Restore(CommonLayer.Data.Model.Nomination.YearlyPackage package)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.YearlyPackageManager();
				mgr.Restore(package);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="file"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Package/Upload")]
		public ActionResult<string> UploadPackage([FromForm] IFormFile file)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				if (file == null)
					throw new Exception("File is required.");
				var fileName = file.FileName;
				var dataRoot = Config.Instance.GetAppSetting("DataRoot");
				var fileFullName = Path.Combine(dataRoot, "Packages", file.FileName);
				FileInfo info = new FileInfo(fileFullName);
				if (!info.Directory.Exists)
					info.Directory.Create();
				if (info.Exists)
					info.Delete();
				using (var stream = new FileStream(fileFullName, FileMode.Create))
					file.CopyTo(stream);
				var mgr = new BusinessLayer.Nomination.YearlyPackageManager();
				mgr.ImportPackage(fileFullName);
				return Ok(JsonSerializer.Serialize<string>(fileFullName));
			}
			catch (Models.AuthenticationException aex) { Models.ExceptionReporter.Report(aex); return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
	}
}
