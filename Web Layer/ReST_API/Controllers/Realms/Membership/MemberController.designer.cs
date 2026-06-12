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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Membership
{
	[ApiController]
	[Route("api/Membership/Member")]
	public partial class MemberController : ControllerBase
	{
		/// <summary>
		/// Get list of Member with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Member>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetMemberList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Member>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Member
		/// </summary>
		[HttpGet("~/api/Membership/MemberList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetDocumentCount();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<long>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Search Member based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Membership/MemberList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Membership.Member>> Search(CommonLayer.Data.Filter.Membership.Member filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Membership.Member>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Member based on it's ID.
		/// </summary>
		[HttpGet("{memberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> Get(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var response = mgr.GetMember(memberSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Member.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Membership.Member> Add(CommonLayer.Data.Model.Membership.Member member)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				member.CreatedOn = DateTime.UtcNow;
				member.CreatedBy = authentication.UserName;
				member.CreatedID = authentication.UserSoid;
				member.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Membership.MemberManager();
				member.Soid = mgr.SaveMember(member);
				var response = new CommonLayer.Data.API.Membership.Member(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Member.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Membership.Member> memberList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				foreach (var member in memberList)
				{
					member.CreatedOn = DateTime.UtcNow;
					member.CreatedBy = authentication.UserName;
					member.CreatedID = authentication.UserSoid;
					member.CreatedAt = authentication.IP;
					member.Soid = mgr.SaveMember(member);
				}
				var response = mgr.GetMemberList().Count();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<int>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Edits a single Member field.
		/// </summary>
		[HttpPost("{memberSoid}")]
		public ActionResult<UpdateResult> UpdateField(string memberSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var update = member.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				var response = update;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Member
		/// </summary>
		[HttpPatch("{memberSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string memberSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.Member> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var resultList = mgr.Update(authentication.UserSoid, authentication.UserName, update);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<UpdateResult>>(resultList),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Updates all the flexible fields of Member
		/// </summary>
		[HttpPatch("{memberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> Update(string memberSoid, CommonLayer.Data.Model.Membership.Member item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Member
		/// </summary>
		[HttpDelete("{memberSoid}")]
		public ActionResult Delete(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				mgr.DeleteMember(memberSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region Address
		/// <summary>
		/// Get list of Addresses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Addresses")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Address>> GetAddressess(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Addresses;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Address>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Addresses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Addresses/{addressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Address> GetAddresses(string memberSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Addresses.FirstOrDefault(x => x.Soid == addressSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Address>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Addresses for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Addresses")]
		public ActionResult<CommonLayer.Data.Model.Membership.Address> AddAddresses(string memberSoid, CommonLayer.Data.Model.Membership.Address address)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				address.CreatedOn = DateTime.UtcNow;
				address.CreatedBy = authentication.UserName;
				address.CreatedID = authentication.UserSoid;
				address.CreatedAt = authentication.IP;
				address.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Addresses.Add(address);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Addresses.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Address>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Addresses field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Addresses/{addressSoid}")]
		public ActionResult<UpdateResult> UpdateAddresses(string memberSoid, string addressSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var address = member.Addresses.FirstOrDefault(x => x.Soid == addressSoid);
				if (address == null)
					throw new Exception("Address not found for ID " + addressSoid);
				var update = address.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Addresses for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Addresses/{addressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Address> UpdateAddresses(string memberSoid, string addressSoid, CommonLayer.Data.Model.Membership.Address updatedAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedAddress.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var address = member.Addresses.FirstOrDefault(x => x.Soid == addressSoid);
				List<string> fieldNames = new List<string>() { "BusinessName", "Type", "Street", "Line2", "City", "State", "ZipCode", "Verified", "Active", "Primary", "Notes", "Error" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedAddress.GetValue(fieldName));
					address.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Addresses.FirstOrDefault(x => x.Soid == address.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Address>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Addresses field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Addresses/{addressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteAddresses(string memberSoid, string addressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var address = member.Addresses.FirstOrDefault(x => x.Soid == addressSoid);
				if (address == null)
					throw new Exception("Address not found for ID " + addressSoid);
				member.Addresses.Remove(address);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region PhoneNumber
		/// <summary>
		/// Get list of PhoneNumbers for Member
		/// </summary>);
		[HttpGet("{memberSoid}/PhoneNumbers")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.PhoneNumber>> GetPhoneNumberss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.PhoneNumbers;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.PhoneNumber>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig PhoneNumbers for Member
		/// </summary>);
		[HttpGet("{memberSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.PhoneNumber> GetPhoneNumbers(string memberSoid, string phoneNumberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new PhoneNumbers for Member
		/// </summary>);
		[HttpPost("{memberSoid}/PhoneNumbers")]
		public ActionResult<CommonLayer.Data.Model.Membership.PhoneNumber> AddPhoneNumbers(string memberSoid, CommonLayer.Data.Model.Membership.PhoneNumber phoneNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				phoneNumber.CreatedOn = DateTime.UtcNow;
				phoneNumber.CreatedBy = authentication.UserName;
				phoneNumber.CreatedID = authentication.UserSoid;
				phoneNumber.CreatedAt = authentication.IP;
				phoneNumber.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.PhoneNumbers.Add(phoneNumber);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.PhoneNumbers.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit PhoneNumbers field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<UpdateResult> UpdatePhoneNumbers(string memberSoid, string phoneNumberSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var phoneNumber = member.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				if (phoneNumber == null)
					throw new Exception("PhoneNumber not found for ID " + phoneNumberSoid);
				var update = phoneNumber.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire PhoneNumbers for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.PhoneNumber> UpdatePhoneNumbers(string memberSoid, string phoneNumberSoid, CommonLayer.Data.Model.Membership.PhoneNumber updatedPhoneNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedPhoneNumber.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var phoneNumber = member.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				List<string> fieldNames = new List<string>() { "Type", "Name", "Number", "Extension", "Active", "Verified", "Primary", "Notes", "Error" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedPhoneNumber.GetValue(fieldName));
					phoneNumber.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumber.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.PhoneNumber>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes PhoneNumbers field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/PhoneNumbers/{phoneNumberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeletePhoneNumbers(string memberSoid, string phoneNumberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var phoneNumber = member.PhoneNumbers.FirstOrDefault(x => x.Soid == phoneNumberSoid);
				if (phoneNumber == null)
					throw new Exception("PhoneNumber not found for ID " + phoneNumberSoid);
				member.PhoneNumbers.Remove(phoneNumber);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region EmailAddress
		/// <summary>
		/// Get list of EmailAddresses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/EmailAddresses")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.EmailAddress>> GetEmailAddressess(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.EmailAddresses;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.EmailAddress>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig EmailAddresses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/EmailAddresses/{emailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.EmailAddress> GetEmailAddresses(string memberSoid, string emailAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.EmailAddresses.FirstOrDefault(x => x.Soid == emailAddressSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.EmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new EmailAddresses for Member
		/// </summary>);
		[HttpPost("{memberSoid}/EmailAddresses")]
		public ActionResult<CommonLayer.Data.Model.Membership.EmailAddress> AddEmailAddresses(string memberSoid, CommonLayer.Data.Model.Membership.EmailAddress emailAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				emailAddress.CreatedOn = DateTime.UtcNow;
				emailAddress.CreatedBy = authentication.UserName;
				emailAddress.CreatedID = authentication.UserSoid;
				emailAddress.CreatedAt = authentication.IP;
				emailAddress.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.EmailAddresses.Add(emailAddress);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.EmailAddresses.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.EmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit EmailAddresses field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/EmailAddresses/{emailAddressSoid}")]
		public ActionResult<UpdateResult> UpdateEmailAddresses(string memberSoid, string emailAddressSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var emailAddress = member.EmailAddresses.FirstOrDefault(x => x.Soid == emailAddressSoid);
				if (emailAddress == null)
					throw new Exception("EmailAddress not found for ID " + emailAddressSoid);
				var update = emailAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire EmailAddresses for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/EmailAddresses/{emailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.EmailAddress> UpdateEmailAddresses(string memberSoid, string emailAddressSoid, CommonLayer.Data.Model.Membership.EmailAddress updatedEmailAddress)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedEmailAddress.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var emailAddress = member.EmailAddresses.FirstOrDefault(x => x.Soid == emailAddressSoid);
				List<string> fieldNames = new List<string>() { "Type", "Name", "Address", "Active", "Verified", "Primary", "Notes", "Error" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedEmailAddress.GetValue(fieldName));
					emailAddress.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.EmailAddresses.FirstOrDefault(x => x.Soid == emailAddress.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.EmailAddress>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes EmailAddresses field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/EmailAddresses/{emailAddressSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteEmailAddresses(string memberSoid, string emailAddressSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var emailAddress = member.EmailAddresses.FirstOrDefault(x => x.Soid == emailAddressSoid);
				if (emailAddress == null)
					throw new Exception("EmailAddress not found for ID " + emailAddressSoid);
				member.EmailAddresses.Remove(emailAddress);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberPicture
		/// <summary>
		/// Get list of Pictures for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Pictures")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberPicture>> GetPicturess(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Pictures;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberPicture>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Pictures for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Pictures/{memberPictureSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberPicture> GetPictures(string memberSoid, string memberPictureSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Pictures.FirstOrDefault(x => x.Soid == memberPictureSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberPicture>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Pictures for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Pictures")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberPicture> AddPictures(string memberSoid, CommonLayer.Data.Model.Membership.MemberPicture memberPicture)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberPicture.CreatedOn = DateTime.UtcNow;
				memberPicture.CreatedBy = authentication.UserName;
				memberPicture.CreatedID = authentication.UserSoid;
				memberPicture.CreatedAt = authentication.IP;
				memberPicture.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Pictures.Add(memberPicture);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Pictures.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberPicture>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Pictures field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Pictures/{memberPictureSoid}")]
		public ActionResult<UpdateResult> UpdatePictures(string memberSoid, string memberPictureSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberPicture = member.Pictures.FirstOrDefault(x => x.Soid == memberPictureSoid);
				if (memberPicture == null)
					throw new Exception("MemberPicture not found for ID " + memberPictureSoid);
				var update = memberPicture.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Pictures for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Pictures/{memberPictureSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberPicture> UpdatePictures(string memberSoid, string memberPictureSoid, CommonLayer.Data.Model.Membership.MemberPicture updatedMemberPicture)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberPicture.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberPicture = member.Pictures.FirstOrDefault(x => x.Soid == memberPictureSoid);
				List<string> fieldNames = new List<string>() { "OriginalFileName", "OriginalSize", "OriginalWidth", "OriginalHeight", "Reference", "Size", "ApprovedOn", "ApprovedBySoid", "RejectedOn", "RejectedBySoid", "Status" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberPicture.GetValue(fieldName));
					memberPicture.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Pictures.FirstOrDefault(x => x.Soid == memberPicture.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberPicture>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Pictures field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Pictures/{memberPictureSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeletePictures(string memberSoid, string memberPictureSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberPicture = member.Pictures.FirstOrDefault(x => x.Soid == memberPictureSoid);
				if (memberPicture == null)
					throw new Exception("MemberPicture not found for ID " + memberPictureSoid);
				member.Pictures.Remove(memberPicture);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region StatusHistory
		/// <summary>
		/// Get list of Statuses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Statuses")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.StatusHistory>> GetStatusess(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Statuses;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.StatusHistory>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Statuses for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Statuses/{statusHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.StatusHistory> GetStatuses(string memberSoid, string statusHistorySoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Statuses.FirstOrDefault(x => x.Soid == statusHistorySoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.StatusHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Statuses for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Statuses")]
		public ActionResult<CommonLayer.Data.Model.Membership.StatusHistory> AddStatuses(string memberSoid, CommonLayer.Data.Model.Membership.StatusHistory statusHistory)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				statusHistory.CreatedOn = DateTime.UtcNow;
				statusHistory.CreatedBy = authentication.UserName;
				statusHistory.CreatedID = authentication.UserSoid;
				statusHistory.CreatedAt = authentication.IP;
				statusHistory.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Statuses.Add(statusHistory);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Statuses.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.StatusHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Statuses field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Statuses/{statusHistorySoid}")]
		public ActionResult<UpdateResult> UpdateStatuses(string memberSoid, string statusHistorySoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var statusHistory = member.Statuses.FirstOrDefault(x => x.Soid == statusHistorySoid);
				if (statusHistory == null)
					throw new Exception("StatusHistory not found for ID " + statusHistorySoid);
				var update = statusHistory.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Statuses for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Statuses/{statusHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.StatusHistory> UpdateStatuses(string memberSoid, string statusHistorySoid, CommonLayer.Data.Model.Membership.StatusHistory updatedStatusHistory)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedStatusHistory.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var statusHistory = member.Statuses.FirstOrDefault(x => x.Soid == statusHistorySoid);
				List<string> fieldNames = new List<string>() { "MemberSoid", "ChangedOn", "Status", "Notes" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedStatusHistory.GetValue(fieldName));
					statusHistory.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Statuses.FirstOrDefault(x => x.Soid == statusHistory.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.StatusHistory>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Statuses field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Statuses/{statusHistorySoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteStatuses(string memberSoid, string statusHistorySoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var statusHistory = member.Statuses.FirstOrDefault(x => x.Soid == statusHistorySoid);
				if (statusHistory == null)
					throw new Exception("StatusHistory not found for ID " + statusHistorySoid);
				member.Statuses.Remove(statusHistory);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberCheck
		/// <summary>
		/// Get list of Checks for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Checks")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberCheck>> GetCheckss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Checks;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberCheck>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Checks for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Checks/{memberCheckSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberCheck> GetChecks(string memberSoid, string memberCheckSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Checks.FirstOrDefault(x => x.Soid == memberCheckSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberCheck>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Checks for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Checks")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberCheck> AddChecks(string memberSoid, CommonLayer.Data.Model.Membership.MemberCheck memberCheck)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberCheck.CreatedOn = DateTime.UtcNow;
				memberCheck.CreatedBy = authentication.UserName;
				memberCheck.CreatedID = authentication.UserSoid;
				memberCheck.CreatedAt = authentication.IP;
				memberCheck.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Checks.Add(memberCheck);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Checks.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberCheck>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Checks field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Checks/{memberCheckSoid}")]
		public ActionResult<UpdateResult> UpdateChecks(string memberSoid, string memberCheckSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberCheck = member.Checks.FirstOrDefault(x => x.Soid == memberCheckSoid);
				if (memberCheck == null)
					throw new Exception("MemberCheck not found for ID " + memberCheckSoid);
				var update = memberCheck.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Checks for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Checks/{memberCheckSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberCheck> UpdateChecks(string memberSoid, string memberCheckSoid, CommonLayer.Data.Model.Membership.MemberCheck updatedMemberCheck)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberCheck.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberCheck = member.Checks.FirstOrDefault(x => x.Soid == memberCheckSoid);
				List<string> fieldNames = new List<string>() { "CheckSoid", "Amount", "CheckNumber", "PrintedOn" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberCheck.GetValue(fieldName));
					memberCheck.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Checks.FirstOrDefault(x => x.Soid == memberCheck.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberCheck>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Checks field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Checks/{memberCheckSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteChecks(string memberSoid, string memberCheckSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberCheck = member.Checks.FirstOrDefault(x => x.Soid == memberCheckSoid);
				if (memberCheck == null)
					throw new Exception("MemberCheck not found for ID " + memberCheckSoid);
				member.Checks.Remove(memberCheck);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region Transcript
		/// <summary>
		/// Get list of Transcripts for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Transcripts")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Transcript>> GetTranscriptss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Transcripts;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Transcript>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Transcripts for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Transcripts/{transcriptSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Transcript> GetTranscripts(string memberSoid, string transcriptSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Transcripts.FirstOrDefault(x => x.Soid == transcriptSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Transcript>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Transcripts for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Transcripts")]
		public ActionResult<CommonLayer.Data.Model.Membership.Transcript> AddTranscripts(string memberSoid, CommonLayer.Data.Model.Membership.Transcript transcript)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				transcript.CreatedOn = DateTime.UtcNow;
				transcript.CreatedBy = authentication.UserName;
				transcript.CreatedID = authentication.UserSoid;
				transcript.CreatedAt = authentication.IP;
				transcript.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Transcripts.Add(transcript);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Transcripts.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Transcript>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Transcripts field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Transcripts/{transcriptSoid}")]
		public ActionResult<UpdateResult> UpdateTranscripts(string memberSoid, string transcriptSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var transcript = member.Transcripts.FirstOrDefault(x => x.Soid == transcriptSoid);
				if (transcript == null)
					throw new Exception("Transcript not found for ID " + transcriptSoid);
				var update = transcript.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Transcripts for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Transcripts/{transcriptSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Transcript> UpdateTranscripts(string memberSoid, string transcriptSoid, CommonLayer.Data.Model.Membership.Transcript updatedTranscript)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedTranscript.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var transcript = member.Transcripts.FirstOrDefault(x => x.Soid == transcriptSoid);
				List<string> fieldNames = new List<string>() { "MemberSoid", "University", "GPA", "PeriodStart", "PeriodEnd", "ReportedOn", "Comment", "FileMakerProSoid", "Error", "PeriodStartDate", "PeriodEndDate", "ReportedOnDate" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedTranscript.GetValue(fieldName));
					transcript.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Transcripts.FirstOrDefault(x => x.Soid == transcript.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Transcript>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Transcripts field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Transcripts/{transcriptSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteTranscripts(string memberSoid, string transcriptSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var transcript = member.Transcripts.FirstOrDefault(x => x.Soid == transcriptSoid);
				if (transcript == null)
					throw new Exception("Transcript not found for ID " + transcriptSoid);
				member.Transcripts.Remove(transcript);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region Probation
		/// <summary>
		/// Get list of Probations for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Probations")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Probation>> GetProbationss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Probations;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Probation>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Probations for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Probations/{probationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Probation> GetProbations(string memberSoid, string probationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Probations.FirstOrDefault(x => x.Soid == probationSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Probation>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Probations for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Probations")]
		public ActionResult<CommonLayer.Data.Model.Membership.Probation> AddProbations(string memberSoid, CommonLayer.Data.Model.Membership.Probation probation)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				probation.CreatedOn = DateTime.UtcNow;
				probation.CreatedBy = authentication.UserName;
				probation.CreatedID = authentication.UserSoid;
				probation.CreatedAt = authentication.IP;
				probation.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Probations.Add(probation);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Probations.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Probation>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Probations field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Probations/{probationSoid}")]
		public ActionResult<UpdateResult> UpdateProbations(string memberSoid, string probationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var probation = member.Probations.FirstOrDefault(x => x.Soid == probationSoid);
				if (probation == null)
					throw new Exception("Probation not found for ID " + probationSoid);
				var update = probation.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Probations for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Probations/{probationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Probation> UpdateProbations(string memberSoid, string probationSoid, CommonLayer.Data.Model.Membership.Probation updatedProbation)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedProbation.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var probation = member.Probations.FirstOrDefault(x => x.Soid == probationSoid);
				List<string> fieldNames = new List<string>() { "StudentSoid", "StartedOn", "FinishedOn", "Reason", "Comments" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedProbation.GetValue(fieldName));
					probation.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Probations.FirstOrDefault(x => x.Soid == probation.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Probation>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Probations field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Probations/{probationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteProbations(string memberSoid, string probationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var probation = member.Probations.FirstOrDefault(x => x.Soid == probationSoid);
				if (probation == null)
					throw new Exception("Probation not found for ID " + probationSoid);
				member.Probations.Remove(probation);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region Leave
		/// <summary>
		/// Get list of Leaves for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Leaves")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.Leave>> GetLeavess(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Leaves;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.Leave>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Leaves for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Leaves/{leaveSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Leave> GetLeaves(string memberSoid, string leaveSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Leaves.FirstOrDefault(x => x.Soid == leaveSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Leave>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Leaves for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Leaves")]
		public ActionResult<CommonLayer.Data.Model.Membership.Leave> AddLeaves(string memberSoid, CommonLayer.Data.Model.Membership.Leave leave)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				leave.CreatedOn = DateTime.UtcNow;
				leave.CreatedBy = authentication.UserName;
				leave.CreatedID = authentication.UserSoid;
				leave.CreatedAt = authentication.IP;
				leave.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Leaves.Add(leave);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Leaves.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Leave>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Leaves field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Leaves/{leaveSoid}")]
		public ActionResult<UpdateResult> UpdateLeaves(string memberSoid, string leaveSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var leave = member.Leaves.FirstOrDefault(x => x.Soid == leaveSoid);
				if (leave == null)
					throw new Exception("Leave not found for ID " + leaveSoid);
				var update = leave.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Leaves for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Leaves/{leaveSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Leave> UpdateLeaves(string memberSoid, string leaveSoid, CommonLayer.Data.Model.Membership.Leave updatedLeave)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedLeave.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var leave = member.Leaves.FirstOrDefault(x => x.Soid == leaveSoid);
				List<string> fieldNames = new List<string>() { "StudentSoid", "StartedOn", "FinishedOn", "Reason", "Comments" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedLeave.GetValue(fieldName));
					leave.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Leaves.FirstOrDefault(x => x.Soid == leave.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Leave>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Leaves field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Leaves/{leaveSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteLeaves(string memberSoid, string leaveSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var leave = member.Leaves.FirstOrDefault(x => x.Soid == leaveSoid);
				if (leave == null)
					throw new Exception("Leave not found for ID " + leaveSoid);
				member.Leaves.Remove(leave);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberBanquetAttendance
		/// <summary>
		/// Get list of Banquets for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Banquets")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberBanquetAttendance>> GetBanquetss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Banquets;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberBanquetAttendance>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Banquets for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Banquets/{memberBanquetAttendanceSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberBanquetAttendance> GetBanquets(string memberSoid, string memberBanquetAttendanceSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Banquets.FirstOrDefault(x => x.Soid == memberBanquetAttendanceSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberBanquetAttendance>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Banquets for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Banquets")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberBanquetAttendance> AddBanquets(string memberSoid, CommonLayer.Data.Model.Membership.MemberBanquetAttendance memberBanquetAttendance)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberBanquetAttendance.CreatedOn = DateTime.UtcNow;
				memberBanquetAttendance.CreatedBy = authentication.UserName;
				memberBanquetAttendance.CreatedID = authentication.UserSoid;
				memberBanquetAttendance.CreatedAt = authentication.IP;
				memberBanquetAttendance.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Banquets.Add(memberBanquetAttendance);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Banquets.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberBanquetAttendance>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Banquets field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Banquets/{memberBanquetAttendanceSoid}")]
		public ActionResult<UpdateResult> UpdateBanquets(string memberSoid, string memberBanquetAttendanceSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberBanquetAttendance = member.Banquets.FirstOrDefault(x => x.Soid == memberBanquetAttendanceSoid);
				if (memberBanquetAttendance == null)
					throw new Exception("MemberBanquetAttendance not found for ID " + memberBanquetAttendanceSoid);
				var update = memberBanquetAttendance.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Banquets for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Banquets/{memberBanquetAttendanceSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberBanquetAttendance> UpdateBanquets(string memberSoid, string memberBanquetAttendanceSoid, CommonLayer.Data.Model.Membership.MemberBanquetAttendance updatedMemberBanquetAttendance)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberBanquetAttendance.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberBanquetAttendance = member.Banquets.FirstOrDefault(x => x.Soid == memberBanquetAttendanceSoid);
				List<string> fieldNames = new List<string>() { "BanquetSoid", "BanquetName", "BanquetDateTime", "BanquetDate", "YearInCollege", "MealChoice", "IsDriver", "RSVP", "RSVPTimestamp", "Attending", "Present", "Comment" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberBanquetAttendance.GetValue(fieldName));
					memberBanquetAttendance.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Banquets.FirstOrDefault(x => x.Soid == memberBanquetAttendance.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberBanquetAttendance>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Banquets field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Banquets/{memberBanquetAttendanceSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteBanquets(string memberSoid, string memberBanquetAttendanceSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberBanquetAttendance = member.Banquets.FirstOrDefault(x => x.Soid == memberBanquetAttendanceSoid);
				if (memberBanquetAttendance == null)
					throw new Exception("MemberBanquetAttendance not found for ID " + memberBanquetAttendanceSoid);
				member.Banquets.Remove(memberBanquetAttendance);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region MemberDocument
		/// <summary>
		/// Get list of Documents for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Documents")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberDocument>> GetDocumentss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Documents;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberDocument>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Documents for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Documents/{memberDocumentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberDocument> GetDocuments(string memberSoid, string memberDocumentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Documents.FirstOrDefault(x => x.Soid == memberDocumentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberDocument>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Documents for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Documents")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberDocument> AddDocuments(string memberSoid, CommonLayer.Data.Model.Membership.MemberDocument memberDocument)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberDocument.CreatedOn = DateTime.UtcNow;
				memberDocument.CreatedBy = authentication.UserName;
				memberDocument.CreatedID = authentication.UserSoid;
				memberDocument.CreatedAt = authentication.IP;
				memberDocument.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Documents.Add(memberDocument);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Documents.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberDocument>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Documents field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Documents/{memberDocumentSoid}")]
		public ActionResult<UpdateResult> UpdateDocuments(string memberSoid, string memberDocumentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberDocument = member.Documents.FirstOrDefault(x => x.Soid == memberDocumentSoid);
				if (memberDocument == null)
					throw new Exception("MemberDocument not found for ID " + memberDocumentSoid);
				var update = memberDocument.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Documents for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Documents/{memberDocumentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberDocument> UpdateDocuments(string memberSoid, string memberDocumentSoid, CommonLayer.Data.Model.Membership.MemberDocument updatedMemberDocument)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberDocument.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberDocument = member.Documents.FirstOrDefault(x => x.Soid == memberDocumentSoid);
				List<string> fieldNames = new List<string>() { "DocumentSoid", "DocumentKey", "Name", "EmailedOn", "MailedOn", "Replied" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberDocument.GetValue(fieldName));
					memberDocument.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Documents.FirstOrDefault(x => x.Soid == memberDocument.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberDocument>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Documents field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Documents/{memberDocumentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteDocuments(string memberSoid, string memberDocumentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var memberDocument = member.Documents.FirstOrDefault(x => x.Soid == memberDocumentSoid);
				if (memberDocument == null)
					throw new Exception("MemberDocument not found for ID " + memberDocumentSoid);
				member.Documents.Remove(memberDocument);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region AdvisorStudent
		/// <summary>
		/// Get list of Students for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Students")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.AdvisorStudent>> GetStudentss(string memberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Students;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.AdvisorStudent>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Students for Member
		/// </summary>);
		[HttpGet("{memberSoid}/Students/{advisorStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AdvisorStudent> GetStudents(string memberSoid, string advisorStudentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var response = member.Students.FirstOrDefault(x => x.Soid == advisorStudentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AdvisorStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Students for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Students")]
		public ActionResult<CommonLayer.Data.Model.Membership.AdvisorStudent> AddStudents(string memberSoid, CommonLayer.Data.Model.Membership.AdvisorStudent advisorStudent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				advisorStudent.CreatedOn = DateTime.UtcNow;
				advisorStudent.CreatedBy = authentication.UserName;
				advisorStudent.CreatedID = authentication.UserSoid;
				advisorStudent.CreatedAt = authentication.IP;
				advisorStudent.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				member.Students.Add(advisorStudent);
				mgr.SaveMember(member);
				member = mgr.GetMember(memberSoid);
				var response = member.Students.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AdvisorStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Students field for Member
		/// </summary>);
		[HttpPost("{memberSoid}/Students/{advisorStudentSoid}")]
		public ActionResult<UpdateResult> UpdateStudents(string memberSoid, string advisorStudentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var advisorStudent = member.Students.FirstOrDefault(x => x.Soid == advisorStudentSoid);
				if (advisorStudent == null)
					throw new Exception("AdvisorStudent not found for ID " + advisorStudentSoid);
				var update = advisorStudent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMember(member);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<UpdateResult>(update),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit entire Students for Member
		/// </summary>);
		[HttpPatch("{memberSoid}/Students/{advisorStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AdvisorStudent> UpdateStudents(string memberSoid, string advisorStudentSoid, CommonLayer.Data.Model.Membership.AdvisorStudent updatedAdvisorStudent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedAdvisorStudent.Soid;
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var advisorStudent = member.Students.FirstOrDefault(x => x.Soid == advisorStudentSoid);
				List<string> fieldNames = new List<string>() { "MemberName", "MemberSoid", "PhoneNumber", "EmailAddress", "YearInCollege", "TranscriptList" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedAdvisorStudent.GetValue(fieldName));
					advisorStudent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMember(member);
				var response = member.Students.FirstOrDefault(x => x.Soid == advisorStudent.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AdvisorStudent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Students field for Member
		/// </summary>);
		[HttpDelete("{memberSoid}/Students/{advisorStudentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.Member> DeleteStudents(string memberSoid, string advisorStudentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberManager();
				var member = mgr.GetMember(memberSoid);
				var advisorStudent = member.Students.FirstOrDefault(x => x.Soid == advisorStudentSoid);
				if (advisorStudent == null)
					throw new Exception("AdvisorStudent not found for ID " + advisorStudentSoid);
				member.Students.Remove(advisorStudent);
				mgr.SaveMember(member);
				var response = member;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.Member>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion


	}
}