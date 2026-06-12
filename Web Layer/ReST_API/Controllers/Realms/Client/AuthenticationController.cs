using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Client
{
	public class AuthenticationController : ControllerBase
	{
		#region Access
		/// <summary>
		/// 
		/// </summary>
		/// <param name="credentials"></param>
		/// <returns></returns>
		[HttpPost("~/api/OAuth2/Login")]
		public ActionResult GetToken(CommonLayer.Data.API.Credentials.Login credentials)
		{
			//string ip = Request.Headers.GetValues("Host").First();
			//string accessToken = "";
			//if (Request.Headers.Contains("Token"))
			//	accessToken = Request.Headers.GetValues("Token").First();
			//if (accessToken != "F0290832-DAAF-48B9-9A09-9C64CD824C2E")
			//	return Request.CreateErrorResponse(HttpStatusCode.Unauthorized, "Unauthorized Access");
			//var mgrUsers = new BusinessLayer.Admin.UserManager();
			//try
			//{
			//	var user = mgrUsers.Login(credentials.UserName, credentials.Password, ip);
			//	return Request.CreateResponse(HttpStatusCode.OK, user);
			//}
			//catch (Exception ex)
			//{
			//	return Request.CreateErrorResponse(HttpStatusCode.InternalServerError, ex.Message);
			//}
			//Todo
			return new ContentResult();
		}
		#endregion
	}
}

