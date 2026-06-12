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
	[ApiController]
	[Route("api/Admin/User")]
	public partial class CredentialsController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="credentials"></param>
		/// <returns></returns>
		[HttpPost("~/api/Credentials/Login")]
		public ActionResult<CommonLayer.Data.API.Admin.LoginUser> Login([FromBody] CommonLayer.Data.API.Admin.Credentials credentials)
		{
			try
			{
				var mgr = new BusinessLayer.Admin.UserManager();
				var response = mgr.Login(credentials);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="userSoid"></param>
		/// <param name="b64Password"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Credentials/{userSoid}/Password/{b64Password}/Update")]
		public ActionResult ChangePassword(string userSoid, string b64Password)
		{
			try
			{
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.ChangePassword(userSoid, b64Password);
				return NoContent();
			}
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Admin/Users/CreateDefaults")]
		public ActionResult CreateDefaults()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Admin.UserManager();
				mgr.CreateDefaults();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
