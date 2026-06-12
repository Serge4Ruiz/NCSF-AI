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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.NominationProcess
{
	[ApiController]
	[Route("api/NominationProcess/School")]
	public partial class SchoolController : ControllerBase
	{
		/// <summary>
		/// Get list of School with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.School>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var response = mgr.GetSchoolList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.School>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of School
		/// </summary>
		[HttpGet("~/api/NominationProcess/SchoolList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var response = mgr.GetDocumentCount();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<long>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Search School based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/NominationProcess/SchoolList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.NominationProcess.School>> Search(CommonLayer.Data.Filter.NominationProcess.School filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.NominationProcess.School>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific School based on it's ID.
		/// </summary>
		[HttpGet("{schoolSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> Get(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var response = mgr.GetSchool(schoolSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new School.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.NominationProcess.School> Add(CommonLayer.Data.Model.NominationProcess.School school)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				school.CreatedOn = DateTime.UtcNow;
				school.CreatedBy = authentication.UserName;
				school.CreatedID = authentication.UserSoid;
				school.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				school.Soid = mgr.SaveSchool(school);
				var response = new CommonLayer.Data.API.NominationProcess.School(school);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new School.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.NominationProcess.School> schoolList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				foreach (var school in schoolList)
				{
					school.CreatedOn = DateTime.UtcNow;
					school.CreatedBy = authentication.UserName;
					school.CreatedID = authentication.UserSoid;
					school.CreatedAt = authentication.IP;
					school.Soid = mgr.SaveSchool(school);
				}
				var response = mgr.GetSchoolList().Count();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Edits a single School field.
		/// </summary>
		[HttpPost("{schoolSoid}")]
		public ActionResult<UpdateResult> UpdateField(string schoolSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var update = school.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveSchool(school);
				var response = update;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of School
		/// </summary>
		[HttpPatch("{schoolSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string schoolSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.School> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var resultList = mgr.Update(authentication.UserSoid, authentication.UserName, update);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<UpdateResult>>(resultList),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of School
		/// </summary>
		[HttpPatch("{schoolSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> Update(string schoolSoid, CommonLayer.Data.Model.NominationProcess.School item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a School
		/// </summary>
		[HttpDelete("{schoolSoid}")]
		public ActionResult Delete(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				mgr.DeleteSchool(schoolSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region SchoolAddress
		/// <summary>
		/// Get list of Addresses for School
		/// </summary>);
		[HttpGet("{schoolSoid}/Addresses")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.SchoolAddress>> GetAddressess(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.Addresses;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.SchoolAddress>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Addresses for School
		/// </summary>);
		[HttpGet("{schoolSoid}/Addresses/{schoolAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolAddress> GetAddresses(string schoolSoid, string schoolAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.Addresses.FirstOrDefault(x => x.Soid == schoolAddressSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Addresses for School
		/// </summary>);
		[HttpPost("{schoolSoid}/Addresses")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolAddress> AddAddresses(string schoolSoid, CommonLayer.Data.Model.NominationProcess.SchoolAddress schoolAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				schoolAddress.CreatedOn = DateTime.UtcNow;
				schoolAddress.CreatedBy = authentication.UserName;
				schoolAddress.CreatedID = authentication.UserSoid;
				schoolAddress.CreatedAt = authentication.IP;
				schoolAddress.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				school.Addresses.Add(schoolAddress);
				mgr.SaveSchool(school);
				school = mgr.GetSchool(schoolSoid);
				var response = school.Addresses.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Addresses field for School
		/// </summary>);
		[HttpPost("{schoolSoid}/Addresses/{schoolAddressSoid}")]
		public ActionResult<UpdateResult> UpdateAddresses(string schoolSoid, string schoolAddressSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolAddress = school.Addresses.FirstOrDefault(x => x.Soid == schoolAddressSoid);
				if (schoolAddress == null)
					throw new Exception("SchoolAddress not found for ID " + schoolAddressSoid);
				var update = schoolAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveSchool(school);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Addresses for School
		/// </summary>);
		[HttpPatch("{schoolSoid}/Addresses/{schoolAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolAddress> UpdateAddresses(string schoolSoid, string schoolAddressSoid, CommonLayer.Data.Model.NominationProcess.SchoolAddress updatedSchoolAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedSchoolAddress.Soid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolAddress = school.Addresses.FirstOrDefault(x => x.Soid == schoolAddressSoid);
				List<string> fieldNames = new List<string>() { "Type", "Street", "Line2", "City", "State", "Zip", "ZipCode", "Active", "Primary" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedSchoolAddress.GetValue(fieldName));
					schoolAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveSchool(school);
				var response = school.Addresses.FirstOrDefault(x => x.Soid == schoolAddress.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Addresses field for School
		/// </summary>);
		[HttpDelete("{schoolSoid}/Addresses/{schoolAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> DeleteAddresses(string schoolSoid, string schoolAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolAddress = school.Addresses.FirstOrDefault(x => x.Soid == schoolAddressSoid);
				if (schoolAddress == null)
					throw new Exception("SchoolAddress not found for ID " + schoolAddressSoid);
				school.Addresses.Remove(schoolAddress);
				mgr.SaveSchool(school);
				var response = school;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region PhoneNumber
		/// <summary>
		/// Get list of PhoneNumbers for School
		/// </summary>);
		[HttpGet("{schoolSoid}/PhoneNumbers")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.PhoneNumber>> GetPhoneNumberss(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.PhoneNumbers;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.PhoneNumber>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig PhoneNumbers for School
		/// </summary>);
		[HttpGet("{schoolSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.PhoneNumber> GetPhoneNumbers(string schoolSoid, string phoneNumberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new PhoneNumbers for School
		/// </summary>);
		[HttpPost("{schoolSoid}/PhoneNumbers")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.PhoneNumber> AddPhoneNumbers(string schoolSoid, CommonLayer.Data.Model.NominationProcess.PhoneNumber phoneNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				phoneNumber.CreatedOn = DateTime.UtcNow;
				phoneNumber.CreatedBy = authentication.UserName;
				phoneNumber.CreatedID = authentication.UserSoid;
				phoneNumber.CreatedAt = authentication.IP;
				phoneNumber.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				school.PhoneNumbers.Add(phoneNumber);
				mgr.SaveSchool(school);
				school = mgr.GetSchool(schoolSoid);
				var response = school.PhoneNumbers.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit PhoneNumbers field for School
		/// </summary>);
		[HttpPost("{schoolSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<UpdateResult> UpdatePhoneNumbers(string schoolSoid, string phoneNumberSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				if (phoneNumber == null)
					throw new Exception("PhoneNumber not found for ID " + phoneNumberSoid);
				var update = phoneNumber.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveSchool(school);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire PhoneNumbers for School
		/// </summary>);
		[HttpPatch("{schoolSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.PhoneNumber> UpdatePhoneNumbers(string schoolSoid, string phoneNumberSoid, CommonLayer.Data.Model.NominationProcess.PhoneNumber updatedPhoneNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedPhoneNumber.Soid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				List<string> fieldNames = new List<string>() { "Type", "Name", "Number", "Extension", "Active", "Primary" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedPhoneNumber.GetValue(fieldName));
					phoneNumber.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveSchool(school);
				var response = school.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumber.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes PhoneNumbers field for School
		/// </summary>);
		[HttpDelete("{schoolSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> DeletePhoneNumbers(string schoolSoid, string phoneNumberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var phoneNumber = school.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				if (phoneNumber == null)
					throw new Exception("PhoneNumber not found for ID " + phoneNumberSoid);
				school.PhoneNumbers.Remove(phoneNumber);
				mgr.SaveSchool(school);
				var response = school;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region SchoolEmailAddress
		/// <summary>
		/// Get list of EmailAddresses for School
		/// </summary>);
		[HttpGet("{schoolSoid}/EmailAddresses")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress>> GetEmailAddressess(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.EmailAddresses;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig EmailAddresses for School
		/// </summary>);
		[HttpGet("{schoolSoid}/EmailAddresses/{schoolEmailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress> GetEmailAddresses(string schoolSoid, string schoolEmailAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.EmailAddresses.FirstOrDefault(x => x.Soid == schoolEmailAddressSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new EmailAddresses for School
		/// </summary>);
		[HttpPost("{schoolSoid}/EmailAddresses")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress> AddEmailAddresses(string schoolSoid, CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress schoolEmailAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				schoolEmailAddress.CreatedOn = DateTime.UtcNow;
				schoolEmailAddress.CreatedBy = authentication.UserName;
				schoolEmailAddress.CreatedID = authentication.UserSoid;
				schoolEmailAddress.CreatedAt = authentication.IP;
				schoolEmailAddress.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				school.EmailAddresses.Add(schoolEmailAddress);
				mgr.SaveSchool(school);
				school = mgr.GetSchool(schoolSoid);
				var response = school.EmailAddresses.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit EmailAddresses field for School
		/// </summary>);
		[HttpPost("{schoolSoid}/EmailAddresses/{schoolEmailAddressSoid}")]
		public ActionResult<UpdateResult> UpdateEmailAddresses(string schoolSoid, string schoolEmailAddressSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolEmailAddress = school.EmailAddresses.FirstOrDefault(x => x.Soid == schoolEmailAddressSoid);
				if (schoolEmailAddress == null)
					throw new Exception("SchoolEmailAddress not found for ID " + schoolEmailAddressSoid);
				var update = schoolEmailAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveSchool(school);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire EmailAddresses for School
		/// </summary>);
		[HttpPatch("{schoolSoid}/EmailAddresses/{schoolEmailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress> UpdateEmailAddresses(string schoolSoid, string schoolEmailAddressSoid, CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress updatedSchoolEmailAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedSchoolEmailAddress.Soid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolEmailAddress = school.EmailAddresses.FirstOrDefault(x => x.Soid == schoolEmailAddressSoid);
				List<string> fieldNames = new List<string>() { "Type", "Address", "Active", "Primary" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedSchoolEmailAddress.GetValue(fieldName));
					schoolEmailAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveSchool(school);
				var response = school.EmailAddresses.FirstOrDefault(x => x.Soid == schoolEmailAddress.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolEmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes EmailAddresses field for School
		/// </summary>);
		[HttpDelete("{schoolSoid}/EmailAddresses/{schoolEmailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> DeleteEmailAddresses(string schoolSoid, string schoolEmailAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolEmailAddress = school.EmailAddresses.FirstOrDefault(x => x.Soid == schoolEmailAddressSoid);
				if (schoolEmailAddress == null)
					throw new Exception("SchoolEmailAddress not found for ID " + schoolEmailAddressSoid);
				school.EmailAddresses.Remove(schoolEmailAddress);
				mgr.SaveSchool(school);
				var response = school;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region SchoolStudent
		/// <summary>
		/// Get list of Students for School
		/// </summary>);
		[HttpGet("{schoolSoid}/Students")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.SchoolStudent>> GetStudentss(string schoolSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.Students;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.SchoolStudent>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Students for School
		/// </summary>);
		[HttpGet("{schoolSoid}/Students/{schoolStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolStudent> GetStudents(string schoolSoid, string schoolStudentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var response = school.Students.FirstOrDefault(x => x.Soid == schoolStudentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Students for School
		/// </summary>);
		[HttpPost("{schoolSoid}/Students")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolStudent> AddStudents(string schoolSoid, CommonLayer.Data.Model.NominationProcess.SchoolStudent schoolStudent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				schoolStudent.CreatedOn = DateTime.UtcNow;
				schoolStudent.CreatedBy = authentication.UserName;
				schoolStudent.CreatedID = authentication.UserSoid;
				schoolStudent.CreatedAt = authentication.IP;
				schoolStudent.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				school.Students.Add(schoolStudent);
				mgr.SaveSchool(school);
				school = mgr.GetSchool(schoolSoid);
				var response = school.Students.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Students field for School
		/// </summary>);
		[HttpPost("{schoolSoid}/Students/{schoolStudentSoid}")]
		public ActionResult<UpdateResult> UpdateStudents(string schoolSoid, string schoolStudentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolStudent = school.Students.FirstOrDefault(x => x.Soid == schoolStudentSoid);
				if (schoolStudent == null)
					throw new Exception("SchoolStudent not found for ID " + schoolStudentSoid);
				var update = schoolStudent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveSchool(school);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Students for School
		/// </summary>);
		[HttpPatch("{schoolSoid}/Students/{schoolStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.SchoolStudent> UpdateStudents(string schoolSoid, string schoolStudentSoid, CommonLayer.Data.Model.NominationProcess.SchoolStudent updatedSchoolStudent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedSchoolStudent.Soid;
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolStudent = school.Students.FirstOrDefault(x => x.Soid == schoolStudentSoid);
				List<string> fieldNames = new List<string>() { "NominationSoid", "MemberSoid", "FullName", "Status", "YearInNCSF" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedSchoolStudent.GetValue(fieldName));
					schoolStudent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveSchool(school);
				var response = school.Students.FirstOrDefault(x => x.Soid == schoolStudent.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.SchoolStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Students field for School
		/// </summary>);
		[HttpDelete("{schoolSoid}/Students/{schoolStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.School> DeleteStudents(string schoolSoid, string schoolStudentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.SchoolManager();
				var school = mgr.GetSchool(schoolSoid);
				var schoolStudent = school.Students.FirstOrDefault(x => x.Soid == schoolStudentSoid);
				if (schoolStudent == null)
					throw new Exception("SchoolStudent not found for ID " + schoolStudentSoid);
				school.Students.Remove(schoolStudent);
				mgr.SaveSchool(school);
				var response = school;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.School>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion


	}
}