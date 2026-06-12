using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Text.Json;
using System.Web;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	public partial class NoteController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="content"></param>
		/// <returns></returns>
		[HttpPost("~/api/Membership/Notes/{memberSoid}/AddNote/{content}")]
		public ActionResult AddNote(string memberSoid, string content)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
				mgr.AddNote(memberSoid, HttpUtility.UrlDecode(content));
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Notes/GetAllNotes/{memberSoid}")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Note>> GetAllNotes(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
				var result = mgr.GetAllNotes(memberSoid).ToList();
				return Ok(JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Note>>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="memberSoid"></param>
		/// <param name="noteSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Membership/Notes/{memberSoid}/DeleteMemberNote/{noteSoid}")]
		public ActionResult GetAllNotes(string memberSoid, string noteSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
				mgr.DeleteNote(noteSoid);
				var mgrMembers = new BusinessLayer.Membership.MemberManager();
				var member = mgrMembers.GetMember(memberSoid);
				member.NoteSoids.Remove(noteSoid);
				mgrMembers.SaveMember(member);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpGet("~/api/Membership/Credentials/{userSoid}")]
		public ActionResult<CommonLayer.Data.Model.Admin.User> GetUser(string userSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
				var result = mgr.GetUser(userSoid);
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Admin.User>(result));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}

		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Membership/Notes/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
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
		[HttpPost("~/api/Membership/Notes/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.NoteManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
