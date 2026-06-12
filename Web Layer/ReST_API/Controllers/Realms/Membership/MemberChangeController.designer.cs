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
	[Route("api/Membership/MemberChange")]
	public partial class MemberChangeController : ControllerBase
	{
		/// <summary>
		/// Get list of MemberChange with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberChange>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var response = mgr.GetMemberChangeList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberChange>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of MemberChange
		/// </summary>
		[HttpGet("~/api/Membership/MemberChangeList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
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
		/// Search MemberChange based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Membership/MemberChangeList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Membership.MemberChange>> Search(CommonLayer.Data.Filter.Membership.MemberChange filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Membership.MemberChange>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific MemberChange based on it's ID.
		/// </summary>
		[HttpGet("{memberChangeSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChange> Get(string memberChangeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var response = mgr.GetMemberChange(memberChangeSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChange>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new MemberChange.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Membership.MemberChange> Add(CommonLayer.Data.Model.Membership.MemberChange memberChange)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberChange.CreatedOn = DateTime.UtcNow;
				memberChange.CreatedBy = authentication.UserName;
				memberChange.CreatedID = authentication.UserSoid;
				memberChange.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				memberChange.Soid = mgr.SaveMemberChange(memberChange);
				var response = new CommonLayer.Data.API.Membership.MemberChange(memberChange);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Membership.MemberChange>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new MemberChange.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Membership.MemberChange> memberChangeList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				foreach (var memberChange in memberChangeList)
				{
					memberChange.CreatedOn = DateTime.UtcNow;
					memberChange.CreatedBy = authentication.UserName;
					memberChange.CreatedID = authentication.UserSoid;
					memberChange.CreatedAt = authentication.IP;
					memberChange.Soid = mgr.SaveMemberChange(memberChange);
				}
				var response = mgr.GetMemberChangeList().Count();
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
		/// Edits a single MemberChange field.
		/// </summary>
		[HttpPost("{memberChangeSoid}")]
		public ActionResult<UpdateResult> UpdateField(string memberChangeSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var update = memberChange.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberChange(memberChange);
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
		/// Updates all the flexible fields of MemberChange
		/// </summary>
		[HttpPatch("{memberChangeSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string memberChangeSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.MemberChange> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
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
		/// Updates all the flexible fields of MemberChange
		/// </summary>
		[HttpPatch("{memberChangeSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChange> Update(string memberChangeSoid, CommonLayer.Data.Model.Membership.MemberChange item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChange>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a MemberChange
		/// </summary>
		[HttpDelete("{memberChangeSoid}")]
		public ActionResult Delete(string memberChangeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				mgr.DeleteMemberChange(memberChangeSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region MemberChangeReviewer
		/// <summary>
		/// Get list of MemberChangeReviewers for MemberChange
		/// </summary>);
		[HttpGet("{memberChangeSoid}/MemberChangeReviewers")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.MemberChangeReviewer>> GetMemberChangeReviewerss(string memberChangeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var response = memberChange.MemberChangeReviewers;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.MemberChangeReviewer>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig MemberChangeReviewers for MemberChange
		/// </summary>);
		[HttpGet("{memberChangeSoid}/MemberChangeReviewers/{memberChangeReviewerSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChangeReviewer> GetMemberChangeReviewers(string memberChangeSoid, string memberChangeReviewerSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var response = memberChange.MemberChangeReviewers.FirstOrDefault(x => x.Soid == memberChangeReviewerSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChangeReviewer>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new MemberChangeReviewers for MemberChange
		/// </summary>);
		[HttpPost("{memberChangeSoid}/MemberChangeReviewers")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChangeReviewer> AddMemberChangeReviewers(string memberChangeSoid, CommonLayer.Data.Model.Membership.MemberChangeReviewer memberChangeReviewer)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				memberChangeReviewer.CreatedOn = DateTime.UtcNow;
				memberChangeReviewer.CreatedBy = authentication.UserName;
				memberChangeReviewer.CreatedID = authentication.UserSoid;
				memberChangeReviewer.CreatedAt = authentication.IP;
				memberChangeReviewer.AdjustData();
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				memberChange.MemberChangeReviewers.Add(memberChangeReviewer);
				mgr.SaveMemberChange(memberChange);
				memberChange = mgr.GetMemberChange(memberChangeSoid);
				var response = memberChange.MemberChangeReviewers.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChangeReviewer>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit MemberChangeReviewers field for MemberChange
		/// </summary>);
		[HttpPost("{memberChangeSoid}/MemberChangeReviewers/{memberChangeReviewerSoid}")]
		public ActionResult<UpdateResult> UpdateMemberChangeReviewers(string memberChangeSoid, string memberChangeReviewerSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var memberChangeReviewer = memberChange.MemberChangeReviewers.FirstOrDefault(x => x.Soid == memberChangeReviewerSoid);
				if (memberChangeReviewer == null)
					throw new Exception("MemberChangeReviewer not found for ID " + memberChangeReviewerSoid);
				var update = memberChangeReviewer.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveMemberChange(memberChange);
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
		/// Edit entire MemberChangeReviewers for MemberChange
		/// </summary>);
		[HttpPatch("{memberChangeSoid}/MemberChangeReviewers/{memberChangeReviewerSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChangeReviewer> UpdateMemberChangeReviewers(string memberChangeSoid, string memberChangeReviewerSoid, CommonLayer.Data.Model.Membership.MemberChangeReviewer updatedMemberChangeReviewer)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedMemberChangeReviewer.Soid;
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var memberChangeReviewer = memberChange.MemberChangeReviewers.FirstOrDefault(x => x.Soid == memberChangeReviewerSoid);
				List<string> fieldNames = new List<string>() { "MemberSoid", "MemberName", "ReviewedOn" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedMemberChangeReviewer.GetValue(fieldName));
					memberChangeReviewer.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveMemberChange(memberChange);
				var response = memberChange.MemberChangeReviewers.FirstOrDefault(x => x.Soid == memberChangeReviewer.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChangeReviewer>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes MemberChangeReviewers field for MemberChange
		/// </summary>);
		[HttpDelete("{memberChangeSoid}/MemberChangeReviewers/{memberChangeReviewerSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.MemberChange> DeleteMemberChangeReviewers(string memberChangeSoid, string memberChangeReviewerSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.MemberChangeManager();
				var memberChange = mgr.GetMemberChange(memberChangeSoid);
				var memberChangeReviewer = memberChange.MemberChangeReviewers.FirstOrDefault(x => x.Soid == memberChangeReviewerSoid);
				if (memberChangeReviewer == null)
					throw new Exception("MemberChangeReviewer not found for ID " + memberChangeReviewerSoid);
				memberChange.MemberChangeReviewers.Remove(memberChangeReviewer);
				mgr.SaveMemberChange(memberChange);
				var response = memberChange;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.MemberChange>(response),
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