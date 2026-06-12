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
	// TODO Nidhi
	public partial class SchoolController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Schools/AllSchoolsList")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Nomination.SchoolListItem>> GetAllSchoolList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.GetAllSchoolList().OrderBy(s => s.Name);
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Nomination.SchoolListItem>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// /
		/// </summary>
		/// <param name="isActive"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Schools/{isActive}/List")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.School>> GetActiveList(string isActive)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.GetSchoolList(isActive);
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Nomination.School>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="city"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Schools/SearchSchools")]
		public ActionResult<IEnumerable<CommonLayer.Data.Model.Nomination.School>> SearchSchools(string name, string city)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.SearchSchools(name, city);
				return Ok(JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.Model.Nomination.School>>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Schools/AddSchool")]
		public ActionResult<string> AddSchool()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.AddSchool();
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/Update")]
		public ActionResult<UpdateResult> UpdateSchool(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				request.UserSoid = authentication.UserSoid;
				request.UserName = authentication.UserName;
				var response = mgr.UpdateSchool(request);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/School/{schoolSoid}/ToggleSchool")]
		public ActionResult ToggleSchool(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.ToggleSchool(schoolSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/AddAddress")]
		public ActionResult<string> AddAddress(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.AddAddress(schoolSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/School/{schoolSoid}/DeleteAddress/{addressSoid}")]
		public ActionResult DeleteAddress(string schoolSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.DeleteAddress(schoolSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/SetPrimaryAddress/{addressSoid}")]
		public ActionResult SetPrimaryAddress(string schoolSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.SetPrimaryAddress(schoolSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/AddPhoneNumber")]
		public ActionResult<string> AddPhoneNumber(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.AddPhoneNumber(schoolSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/School/{schoolSoid}/DeletePhoneNumber/{addressSoid}")]
		public ActionResult DeletePhoneNumber(string schoolSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.DeletePhoneNumber(schoolSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="phoneNumberSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/SetPrimaryPhoneNumber/{phoneNumberSoid}")]
		public ActionResult SetPrimaryPhoneNumber(string schoolSoid, string phoneNumberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.SetPrimaryPhoneNumber(schoolSoid, phoneNumberSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/AddEmailAddress")]
		public ActionResult<string> AddEmailAddress(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.AddEmailAddress(schoolSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="addressSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/School/{schoolSoid}/DeleteEmailAddress/{addressSoid}")]
		public ActionResult DeleteEmailAddress(string schoolSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.DeleteEmailAddress(schoolSoid, addressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="emailAddressSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/{schoolSoid}/SetPrimaryEmailAddress/{emailAddressSoid}")]
		public ActionResult SetPrimaryEmailAddress(string schoolSoid, string emailAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.SetPrimaryEmailAddress(schoolSoid, emailAddressSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/UpdateAddress")]
		public ActionResult<UpdateResult> UpdateAddress(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				changeRequest.UserSoid = authentication.UserSoid;
				changeRequest.UserName = authentication.UserName;
				var response = mgr.UpdateAddress(changeRequest);
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/UpdatePhoneNumber")]
		public ActionResult<UpdateResult> UpdatePhoneNumber(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				changeRequest.UserSoid = authentication.UserSoid;
				changeRequest.UserName = authentication.UserName;
				var response = mgr.UpdatePhoneNumber(changeRequest);
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="changeRequest"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/School/UpdateEmailAddresses")]
		public ActionResult<UpdateResult> UpdateEmailAddresses(ChangeRequest changeRequest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				changeRequest.UserSoid = authentication.UserSoid;
				changeRequest.UserName = authentication.UserName;
				var response = mgr.UpdateEmailAddresses(changeRequest);
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="phoneNumberSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/{schoolSoid}/PhoneNumber/{phoneNumberSoid}")]
		public ActionResult<UpdateResult> UpdatePhoneNumber(string schoolSoid, string phoneNumberSoid, string fieldName, string data)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.UpdatePhoneNumber(authentication.UserSoid, authentication.UserName, schoolSoid, phoneNumberSoid, fieldName, data);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="emailAddressSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/{schoolSoid}/EmailAddress/{emailAddressSoid}")]
		public ActionResult<UpdateResult> UpdateEmailAddress(string schoolSoid, string emailAddressSoid, string fieldName, string data)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.UpdateEmailAddress(authentication.UserSoid, authentication.UserName, schoolSoid, emailAddressSoid, fieldName, data);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/ResetSchools")]
		public ActionResult ResetSchools()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.ResetSchools();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Schools/ExportSchoolList")]
		public ActionResult<string> ExportSchoolList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var fileFullName = mgr.ExportSchoolList();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="credentials"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Schools/Login")]
		public ActionResult<CommonLayer.Data.API.Nomination.School> Login(CommonLayer.Data.API.Admin.Credentials credentials)
		{
			try
			{
				var mgrUsers = new BusinessLayer.Admin.UserManager();
				var loginUser = mgrUsers.Login(credentials);
				var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
				var school = new CommonLayer.Data.API.Nomination.School(mgrSchools.GetSchool(loginUser.Soid));
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.API.Nomination.School>(school));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/School/{schoolSoid}/Verify")]
		public ActionResult Verify(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.Verify(schoolSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Schools/ImportSchools")]
		public ActionResult ImportSchools()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.ImportSchools();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/Schools/DeleteAllSchools")]
		public ActionResult DeleteAllSchools()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.DeleteAllSchools();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="year"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Schools/{schoolSoid}/Nominate/{year}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Nomination> Nominate(string schoolSoid, int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.Nominate(schoolSoid, year);
				return Ok(JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Nomination>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="year"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/Schools/{schoolSoid}/Nominate/{year}")]
		public ActionResult CancelNomination(string schoolSoid, int year)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.CancelNomination(schoolSoid, year);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/{schoolSoid}/Nomination/{nominationSoid}")]
		public ActionResult<UpdateResult> UpdateNomination(string schoolSoid, string nominationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.UpdateNomination(schoolSoid, nominationSoid, change.FieldName, change.Data);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <param name="fieldName"></param>
		/// <param name="value"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/{schoolSoid}/UpdateSchoolFromNomination")]
		public ActionResult UpdateSchoolFromNomination(string schoolSoid, string fieldName, string value)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.UpdateSchoolFromNomination(authentication.UserSoid, authentication.UserName, schoolSoid, fieldName, value);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/SubmitNomination")]
		public ActionResult<string> SubmitNomination(int year, string nominationSoid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.SubmitNomination(year, nominationSoid, status);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/CompleteNomination")]
		public ActionResult<string> CompleteNomination(int year, string nominationSoid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.CompleteNomination(year, nominationSoid, status);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/ResumeNomination")]
		public ActionResult<string> ResumeNomination(int year, string nominationSoid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.ResumeNomination(year, nominationSoid, status);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="nomination"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Schools/RefreshSchoolCache")]
		public ActionResult RefreshSchoolCache(CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.RefreshSchoolCache(nomination);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/School/{year}/GetStatus/{nominationSoid}")]
		public ActionResult<string> GetStatus(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.GetStatus(year, nominationSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<string>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <param name="nominationSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/School/{year}/DeleteNomination/{nominationSoid}")]
		public ActionResult DeleteNomination(int year, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.DeleteNomination(year, nominationSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/School/{schoolSoid}/RefreshSchoolUserName")]
		public ActionResult<string> RefreshSchoolUserName(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.RefreshSchoolUserName(schoolSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="schoolSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/School/{schoolSoid}/RefreshSchoolPassword")]
		public ActionResult<string> RefreshSchoolPassword(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				var response = mgr.RefreshSchoolPassword(schoolSoid);
				return Ok(JsonSerializer.Serialize<string>(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Schools/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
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
		[HttpPost("~/api/Nomination/Schools/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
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
		[HttpPatch("~/api/Nomination/Schools/Cleanup")]
		public ActionResult CleanData()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.SchoolManager();
				mgr.CleanData();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message); }
		}

		[HttpPatch("~/api/Nomination/Schools/Rebuild")]
		public ActionResult<string> Rebuild()
		{
			var mgrSchools = new BusinessLayer.Nomination.SchoolManager();
			var report = mgrSchools.Rebuild();
			return Ok(report);
		}
	}
}
