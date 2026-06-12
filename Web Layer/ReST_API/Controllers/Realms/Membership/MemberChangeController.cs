using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	public partial class MemberChangeController : ControllerBase
	{
		/// <summary>
		/// Get list of MemberChange with pagination.
		/// </summary>
		[HttpGet("~/api/Membership/MemberChanges/{pageSize}/{pageNumber}")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberChangesForUser>> GetMemberChange(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var response = mgr.GetMemberChangesForUser(authentication.UserSoid, pageSize, pageNumber);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="pictureSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/MemberChanges/AddPicture")]
		public ActionResult AddPicture(string memberSoid, string pictureSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.AddPicture(memberSoid, pictureSoid);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Get list of MemberChange with or without pagination.
		/// </summary>
		[HttpGet("~/api/Membership/MemberChanges/ListPictures")]
		public ActionResult<List<CommonLayer.Data.API.Membership.MemberChangePicture>> GetMemberChangePicture()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var response = mgr.GetMemberChangePicture(authentication.UserSoid).ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="updateResult"></param>
		/// <param name="oldValue"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Membership/MemberChanges/RecordChange")]
		public ActionResult RecordChange(UpdateResult updateResult, string oldValue)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.RecordChange(updateResult, oldValue);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/MemberChanges/{changeSoid}/Archive")]
		public ActionResult Archive(string changeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.Archive(authentication.UserSoid, authentication.UserName, changeSoid);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Membership/MemberChanges/Archive")]
		public ActionResult ArchiveList([FromBody] List<string> changeSoidList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.ArchiveList(authentication.UserSoid, authentication.UserName, changeSoidList);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/MemberChanges/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.Backup();
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/MemberChanges/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpDelete("~/api/Membership/MemberChanges/All")]
		public ActionResult ClearAll(string code)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				if (code != "9494")
					throw new Exception("Invalid code");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.ClearAll();
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}
	}
}
