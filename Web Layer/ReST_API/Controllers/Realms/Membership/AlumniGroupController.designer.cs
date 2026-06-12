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
	[Route("api/Membership/AlumniGroup")]
	public partial class AlumniGroupController : ControllerBase
	{
		/// <summary>
		/// Get list of AlumniGroup with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.AlumniGroup>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var response = mgr.GetAlumniGroupList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.AlumniGroup>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of AlumniGroup
		/// </summary>
		[HttpGet("~/api/Membership/AlumniGroupList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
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
		/// Search AlumniGroup based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Membership/AlumniGroupList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup>> Search(CommonLayer.Data.Filter.Membership.AlumniGroup filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Membership.AlumniGroup>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific AlumniGroup based on it's ID.
		/// </summary>
		[HttpGet("{alumniGroupSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroup> Get(string alumniGroupSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var response = mgr.GetAlumniGroup(alumniGroupSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroup>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new AlumniGroup.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Membership.AlumniGroup> Add(CommonLayer.Data.Model.Membership.AlumniGroup alumniGroup)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				alumniGroup.CreatedOn = DateTime.UtcNow;
				alumniGroup.CreatedBy = authentication.UserName;
				alumniGroup.CreatedID = authentication.UserSoid;
				alumniGroup.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				alumniGroup.Soid = mgr.SaveAlumniGroup(alumniGroup);
				var response = new CommonLayer.Data.API.Membership.AlumniGroup(alumniGroup);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Membership.AlumniGroup>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new AlumniGroup.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Membership.AlumniGroup> alumniGroupList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				foreach (var alumniGroup in alumniGroupList)
				{
					alumniGroup.CreatedOn = DateTime.UtcNow;
					alumniGroup.CreatedBy = authentication.UserName;
					alumniGroup.CreatedID = authentication.UserSoid;
					alumniGroup.CreatedAt = authentication.IP;
					alumniGroup.Soid = mgr.SaveAlumniGroup(alumniGroup);
				}
				var response = mgr.GetAlumniGroupList().Count();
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
		/// Edits a single AlumniGroup field.
		/// </summary>
		[HttpPost("{alumniGroupSoid}")]
		public ActionResult<UpdateResult> UpdateField(string alumniGroupSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var update = alumniGroup.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveAlumniGroup(alumniGroup);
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
		/// Updates all the flexible fields of AlumniGroup
		/// </summary>
		[HttpPatch("{alumniGroupSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string alumniGroupSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Membership.AlumniGroup> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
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
		/// Updates all the flexible fields of AlumniGroup
		/// </summary>
		[HttpPatch("{alumniGroupSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroup> Update(string alumniGroupSoid, CommonLayer.Data.Model.Membership.AlumniGroup item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroup>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a AlumniGroup
		/// </summary>
		[HttpDelete("{alumniGroupSoid}")]
		public ActionResult Delete(string alumniGroupSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				mgr.DeleteAlumniGroup(alumniGroupSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region AlumniGroupMember
		/// <summary>
		/// Get list of Members for AlumniGroup
		/// </summary>);
		[HttpGet("{alumniGroupSoid}/Members")]
		public ActionResult<List<CommonLayer.Data.Model.Membership.AlumniGroupMember>> GetMemberss(string alumniGroupSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var response = alumniGroup.Members;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Membership.AlumniGroupMember>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Members for AlumniGroup
		/// </summary>);
		[HttpGet("{alumniGroupSoid}/Members/{alumniGroupMemberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroupMember> GetMembers(string alumniGroupSoid, string alumniGroupMemberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var response = alumniGroup.Members.FirstOrDefault(x => x.Soid == alumniGroupMemberSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroupMember>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Members for AlumniGroup
		/// </summary>);
		[HttpPost("{alumniGroupSoid}/Members")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroupMember> AddMembers(string alumniGroupSoid, CommonLayer.Data.Model.Membership.AlumniGroupMember alumniGroupMember)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				alumniGroupMember.CreatedOn = DateTime.UtcNow;
				alumniGroupMember.CreatedBy = authentication.UserName;
				alumniGroupMember.CreatedID = authentication.UserSoid;
				alumniGroupMember.CreatedAt = authentication.IP;
				alumniGroupMember.AdjustData();
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				alumniGroup.Members.Add(alumniGroupMember);
				mgr.SaveAlumniGroup(alumniGroup);
				alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var response = alumniGroup.Members.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroupMember>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Members field for AlumniGroup
		/// </summary>);
		[HttpPost("{alumniGroupSoid}/Members/{alumniGroupMemberSoid}")]
		public ActionResult<UpdateResult> UpdateMembers(string alumniGroupSoid, string alumniGroupMemberSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var alumniGroupMember = alumniGroup.Members.FirstOrDefault(x => x.Soid == alumniGroupMemberSoid);
				if (alumniGroupMember == null)
					throw new Exception("AlumniGroupMember not found for ID " + alumniGroupMemberSoid);
				var update = alumniGroupMember.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveAlumniGroup(alumniGroup);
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
		/// Edit entire Members for AlumniGroup
		/// </summary>);
		[HttpPatch("{alumniGroupSoid}/Members/{alumniGroupMemberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroupMember> UpdateMembers(string alumniGroupSoid, string alumniGroupMemberSoid, CommonLayer.Data.Model.Membership.AlumniGroupMember updatedAlumniGroupMember)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedAlumniGroupMember.Soid;
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var alumniGroupMember = alumniGroup.Members.FirstOrDefault(x => x.Soid == alumniGroupMemberSoid);
				List<string> fieldNames = new List<string>() { "MemberSoid", "MemberName" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedAlumniGroupMember.GetValue(fieldName));
					alumniGroupMember.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveAlumniGroup(alumniGroup);
				var response = alumniGroup.Members.FirstOrDefault(x => x.Soid == alumniGroupMember.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroupMember>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Members field for AlumniGroup
		/// </summary>);
		[HttpDelete("{alumniGroupSoid}/Members/{alumniGroupMemberSoid}")]
		public ActionResult<CommonLayer.Data.Model.Membership.AlumniGroup> DeleteMembers(string alumniGroupSoid, string alumniGroupMemberSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Membership.AlumniGroupManager();
				var alumniGroup = mgr.GetAlumniGroup(alumniGroupSoid);
				var alumniGroupMember = alumniGroup.Members.FirstOrDefault(x => x.Soid == alumniGroupMemberSoid);
				if (alumniGroupMember == null)
					throw new Exception("AlumniGroupMember not found for ID " + alumniGroupMemberSoid);
				alumniGroup.Members.Remove(alumniGroupMember);
				mgr.SaveAlumniGroup(alumniGroup);
				var response = alumniGroup;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Membership.AlumniGroup>(response),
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