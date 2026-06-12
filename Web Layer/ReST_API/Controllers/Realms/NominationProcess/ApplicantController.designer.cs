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
	[Route("api/NominationProcess/Applicant")]
	public partial class ApplicantController : ControllerBase
	{
		/// <summary>
		/// Get list of Applicant with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.Applicant>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var response = mgr.GetApplicantList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.Applicant>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Applicant
		/// </summary>
		[HttpGet("~/api/NominationProcess/ApplicantList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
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
		/// Search Applicant based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/NominationProcess/ApplicantList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant>> Search(CommonLayer.Data.Filter.NominationProcess.Applicant filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.NominationProcess.Applicant>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Applicant based on it's ID.
		/// </summary>
		[HttpGet("{applicantSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Applicant> Get(string applicantSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var response = mgr.GetApplicant(applicantSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Applicant>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Applicant.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.NominationProcess.Applicant> Add(CommonLayer.Data.Model.NominationProcess.Applicant applicant)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				applicant.CreatedOn = DateTime.UtcNow;
				applicant.CreatedBy = authentication.UserName;
				applicant.CreatedID = authentication.UserSoid;
				applicant.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				applicant.Soid = mgr.SaveApplicant(applicant);
				var response = new CommonLayer.Data.API.NominationProcess.Applicant(applicant);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.NominationProcess.Applicant>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Applicant.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.NominationProcess.Applicant> applicantList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				foreach (var applicant in applicantList)
				{
					applicant.CreatedOn = DateTime.UtcNow;
					applicant.CreatedBy = authentication.UserName;
					applicant.CreatedID = authentication.UserSoid;
					applicant.CreatedAt = authentication.IP;
					applicant.Soid = mgr.SaveApplicant(applicant);
				}
				var response = mgr.GetApplicantList().Count();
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
		/// Edits a single Applicant field.
		/// </summary>
		[HttpPost("{applicantSoid}")]
		public ActionResult<UpdateResult> UpdateField(string applicantSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var update = applicant.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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
		/// Updates all the flexible fields of Applicant
		/// </summary>
		[HttpPatch("{applicantSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string applicantSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.Applicant> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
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
		/// Updates all the flexible fields of Applicant
		/// </summary>
		[HttpPatch("{applicantSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Applicant> Update(string applicantSoid, CommonLayer.Data.Model.NominationProcess.Applicant item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Applicant>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Applicant
		/// </summary>
		[HttpDelete("{applicantSoid}")]
		public ActionResult Delete(string applicantSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				mgr.DeleteApplicant(applicantSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region ApplicationSelf
		/// <summary>
		/// Edit ApplicationSelf field for Applicant
		/// </summary>);
		[HttpPatch("{applicantSoid}/ApplicationSelf")]
		public ActionResult<UpdateResult> UpdateApplicationSelf(string applicantSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationSelf = applicant.ApplicationSelf;
				if (applicationSelf == null)
					throw new Exception("ApplicationSelf not found.");
				var update = applicationSelf.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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

		#endregion

		#region ApplicationFamily
		/// <summary>
		/// Edit ApplicationFamily field for Applicant
		/// </summary>);
		[HttpPatch("{applicantSoid}/ApplicationFamily")]
		public ActionResult<UpdateResult> UpdateApplicationFamily(string applicantSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationFamily = applicant.ApplicationFamily;
				if (applicationFamily == null)
					throw new Exception("ApplicationFamily not found.");
				var update = applicationFamily.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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

		#endregion

		#region ApplicationParent1
		/// <summary>
		/// Edit ApplicationParent1 field for Applicant
		/// </summary>);
		[HttpPatch("{applicantSoid}/ApplicationParent1")]
		public ActionResult<UpdateResult> UpdateApplicationParent1(string applicantSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationParent = applicant.ApplicationParent1;
				if (applicationParent == null)
					throw new Exception("ApplicationParent1 not found.");
				var update = applicationParent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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

		#endregion

		#region ApplicationParent2
		/// <summary>
		/// Edit ApplicationParent2 field for Applicant
		/// </summary>);
		[HttpPatch("{applicantSoid}/ApplicationParent2")]
		public ActionResult<UpdateResult> UpdateApplicationParent2(string applicantSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationParent = applicant.ApplicationParent2;
				if (applicationParent == null)
					throw new Exception("ApplicationParent2 not found.");
				var update = applicationParent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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

		#endregion

		#region ApplicationDependent
		/// <summary>
		/// Get list of ApplicationDependents for Applicant
		/// </summary>);
		[HttpGet("{applicantSoid}/ApplicationDependents")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.ApplicationDependent>> GetApplicationDependentss(string applicantSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var response = applicant.ApplicationDependents;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.ApplicationDependent>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig ApplicationDependents for Applicant
		/// </summary>);
		[HttpGet("{applicantSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.ApplicationDependent> GetApplicationDependents(string applicantSoid, string applicationDependentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var response = applicant.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new ApplicationDependents for Applicant
		/// </summary>);
		[HttpPost("{applicantSoid}/ApplicationDependents")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.ApplicationDependent> AddApplicationDependents(string applicantSoid, CommonLayer.Data.Model.NominationProcess.ApplicationDependent applicationDependent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				applicationDependent.CreatedOn = DateTime.UtcNow;
				applicationDependent.CreatedBy = authentication.UserName;
				applicationDependent.CreatedID = authentication.UserSoid;
				applicationDependent.CreatedAt = authentication.IP;
				applicationDependent.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				applicant.ApplicationDependents.Add(applicationDependent);
				mgr.SaveApplicant(applicant);
				applicant = mgr.GetApplicant(applicantSoid);
				var response = applicant.ApplicationDependents.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit ApplicationDependents field for Applicant
		/// </summary>);
		[HttpPost("{applicantSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<UpdateResult> UpdateApplicationDependents(string applicantSoid, string applicationDependentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationDependent = applicant.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				if (applicationDependent == null)
					throw new Exception("ApplicationDependent not found for ID " + applicationDependentSoid);
				var update = applicationDependent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplicant(applicant);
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
		/// Edit entire ApplicationDependents for Applicant
		/// </summary>);
		[HttpPatch("{applicantSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.ApplicationDependent> UpdateApplicationDependents(string applicantSoid, string applicationDependentSoid, CommonLayer.Data.Model.NominationProcess.ApplicationDependent updatedApplicationDependent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedApplicationDependent.Soid;
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationDependent = applicant.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				List<string> fieldNames = new List<string>() { "FullName", "Relationship", "BirthYear", "Parent1Degree", "Parent2Degree", "Comment" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedApplicationDependent.GetValue(fieldName));
					applicationDependent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveApplicant(applicant);
				var response = applicant.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependent.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes ApplicationDependents field for Applicant
		/// </summary>);
		[HttpDelete("{applicantSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Applicant> DeleteApplicationDependents(string applicantSoid, string applicationDependentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.ApplicantManager();
				var applicant = mgr.GetApplicant(applicantSoid);
				var applicationDependent = applicant.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				if (applicationDependent == null)
					throw new Exception("ApplicationDependent not found for ID " + applicationDependentSoid);
				applicant.ApplicationDependents.Remove(applicationDependent);
				mgr.SaveApplicant(applicant);
				var response = applicant;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Applicant>(response),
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