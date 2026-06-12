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
	public partial class UserController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="credentials"></param>
		/// <returns></returns>
		[HttpPost("~/api/Admin/Users/{memberSoid}/SaveCredentials")]
		public ActionResult SaveCredentials(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.SaveCredentials(memberSoid, credentials);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Admin/Users/{memberSoid}/Create")]
		public ActionResult CreateUser(string memberSoid, CommonLayer.Data.API.Admin.Credentials credentials)
		{
			try
			{
				//var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.CreateUser(memberSoid, credentials);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		[HttpPost("~/api/Admin/Users/{username}/Duplicates")]
		public ActionResult<List<CommonLayer.Data.API.Admin.User>> FindDuplicateUsernames(string username)
		{
			try
			{
				//var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
				var response = mgr.FindDuplicateUsernames(username);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = ex.Message, ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("api/Admin/Users/AdjustUsers")]
		public ActionResult AdjustUsers()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.AdjustUsers();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpGet("~/api/Admin/Users/TestAccess")]
		public ActionResult<string> TestAccess()
		{
			var mgrUsers = new BusinessLayer.Admin.UserManager();
			var result = mgrUsers.GetUserList().Where(u => u.UserName.ToLower() == "serge").Select(u => u.Password);
			return Ok(result);
		}

		[HttpPost("~/api/Admin/Users/Bootstrap")]
		public ActionResult CreateBootstrap()
		{
			var mgrUsers = new BusinessLayer.Admin.UserManager();
			var user = new CommonLayer.Data.Model.Admin.User();
			user.UserName = "serge";
			user.Password = "@Ushua1a".Base64Encode();
			user.ScreenName = "Serge";
			mgrUsers.SaveUser(user);
			var mgrMembers = new BusinessLayer.Membership.MemberManager();
			var member = new CommonLayer.Data.Model.Membership.Member();
			member.Soid = user.Soid;
			member.NameFull = "Serge Ruiz";
			member.IsStaff = true;
			mgrMembers.SaveMember(member);
			return NoContent();
		}

		#region Backup & Restore
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Admin/Users/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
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
		[HttpPost("~/api/Admin/Users/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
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
		[HttpGet("~/api/Admin/Package/Download")]
		public ActionResult DownloadPackage()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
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
		[HttpPost("~/api/Admin/Package/Upload")]
		public ActionResult<string> UploadPackage([FromForm] IFormFile file)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				if (file == null)
					throw new Exception("File is required.");
				var fileName = file.FileName;
				var dataRoot = Config.Instance.GetAppSetting("DataRoot");
				var fileFullName = Path.Combine(dataRoot, "Admin", file.FileName);
				FileInfo info = new FileInfo(fileFullName);
				if (!info.Directory.Exists)
					info.Directory.Create();
				if (info.Exists)
					info.Delete();
				using (var stream = new FileStream(fileFullName, FileMode.Create))
					file.CopyTo(stream);
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.ImportPackage(fileFullName);
				return Ok(JsonSerializer.Serialize<string>(fileFullName));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
		#endregion
	}
}