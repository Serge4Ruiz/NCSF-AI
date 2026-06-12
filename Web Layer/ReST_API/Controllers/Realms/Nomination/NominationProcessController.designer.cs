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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Nomination
{
	[ApiController]
	[Route("api/Nomination/NominationProcess")]
	public partial class NominationProcessController : ControllerBase
	{
		/// <summary>
		/// Get list of NominationProcess with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.NominationProcess>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetNominationProcessList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.NominationProcess>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of NominationProcess
		/// </summary>
		[HttpGet("~/api/Nomination/NominationProcessList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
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
		/// Search NominationProcess based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Nomination/NominationProcessList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess>> Search(CommonLayer.Data.Filter.Nomination.NominationProcess filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Nomination.NominationProcess>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific NominationProcess based on it's ID.
		/// </summary>
		[HttpGet("{nominationProcessSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.NominationProcess> Get(string nominationProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var response = mgr.GetNominationProcess(nominationProcessSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.NominationProcess>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new NominationProcess.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Nomination.NominationProcess> Add(CommonLayer.Data.Model.Nomination.NominationProcess nominationProcess)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				nominationProcess.CreatedOn = DateTime.UtcNow;
				nominationProcess.CreatedBy = authentication.UserName;
				nominationProcess.CreatedID = authentication.UserSoid;
				nominationProcess.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				nominationProcess.Soid = mgr.SaveNominationProcess(nominationProcess);
				var response = new CommonLayer.Data.API.Nomination.NominationProcess(nominationProcess);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Nomination.NominationProcess>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new NominationProcess.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Nomination.NominationProcess> nominationProcessList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				foreach (var nominationProcess in nominationProcessList)
				{
					nominationProcess.CreatedOn = DateTime.UtcNow;
					nominationProcess.CreatedBy = authentication.UserName;
					nominationProcess.CreatedID = authentication.UserSoid;
					nominationProcess.CreatedAt = authentication.IP;
					nominationProcess.Soid = mgr.SaveNominationProcess(nominationProcess);
				}
				var response = mgr.GetNominationProcessList().Count();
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
		/// Edits a single NominationProcess field.
		/// </summary>
		[HttpPost("{nominationProcessSoid}")]
		public ActionResult<UpdateResult> UpdateField(string nominationProcessSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var update = nominationProcess.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveNominationProcess(nominationProcess);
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
		/// Updates all the flexible fields of NominationProcess
		/// </summary>
		[HttpPatch("{nominationProcessSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string nominationProcessSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Nomination.NominationProcess> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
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
		/// Updates all the flexible fields of NominationProcess
		/// </summary>
		[HttpPatch("{nominationProcessSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.NominationProcess> Update(string nominationProcessSoid, CommonLayer.Data.Model.Nomination.NominationProcess item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.NominationProcess>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a NominationProcess
		/// </summary>
		[HttpDelete("{nominationProcessSoid}")]
		public ActionResult Delete(string nominationProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				mgr.DeleteNominationProcess(nominationProcessSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region Nomination
		/// <summary>
		/// Get list of Nominations for NominationProcess
		/// </summary>);
		[HttpGet("{nominationProcessSoid}/Nominations")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.Nomination>> GetNominationss(string nominationProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var response = nominationProcess.Nominations;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.Nomination>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Nominations for NominationProcess
		/// </summary>);
		[HttpGet("{nominationProcessSoid}/Nominations/{nominationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Nomination> GetNominations(string nominationProcessSoid, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var response = nominationProcess.Nominations.FirstOrDefault(x => x.Soid == nominationSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Nomination>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Nominations for NominationProcess
		/// </summary>);
		[HttpPost("{nominationProcessSoid}/Nominations")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Nomination> AddNominations(string nominationProcessSoid, CommonLayer.Data.Model.Nomination.Nomination nomination)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				nomination.CreatedOn = DateTime.UtcNow;
				nomination.CreatedBy = authentication.UserName;
				nomination.CreatedID = authentication.UserSoid;
				nomination.CreatedAt = authentication.IP;
				nomination.AdjustData();
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				nominationProcess.Nominations.Add(nomination);
				mgr.SaveNominationProcess(nominationProcess);
				nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var response = nominationProcess.Nominations.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Nomination>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Nominations field for NominationProcess
		/// </summary>);
		[HttpPost("{nominationProcessSoid}/Nominations/{nominationSoid}")]
		public ActionResult<UpdateResult> UpdateNominations(string nominationProcessSoid, string nominationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var nomination = nominationProcess.Nominations.FirstOrDefault(x => x.Soid == nominationSoid);
				if (nomination == null)
					throw new Exception("Nomination not found for ID " + nominationSoid);
				var update = nomination.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveNominationProcess(nominationProcess);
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
		/// Edit entire Nominations for NominationProcess
		/// </summary>);
		[HttpPatch("{nominationProcessSoid}/Nominations/{nominationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Nomination> UpdateNominations(string nominationProcessSoid, string nominationSoid, CommonLayer.Data.Model.Nomination.Nomination updatedNomination)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedNomination.Soid;
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var nomination = nominationProcess.Nominations.FirstOrDefault(x => x.Soid == nominationSoid);
				List<string> fieldNames = new List<string>() { "SchoolSoid", "SchoolName", "Notes", "SubmittedOn", "DocsSentOn", "CompletedOn", "NameFirst", "NameMiddle", "NameLast", "AddrStreet", "AddrLine2", "AddrCity", "AddrState", "AddrZip", "AddrZipCode", "PhoneNumber", "PhoneType", "EmailAddress", "HasRecommendation", "HasTranscript", "GPANonWeighted", "GPAWeighted", "HasSATScore", "SATTotalNoScore", "SATCriticalReading", "SATMath", "SATWriting", "SATTotal", "CompositeAct", "RecommendedBy", "CounselorPhone", "CounselorPhoneNumber", "CounselorEmailAddress", "SchoolTitle", "AccessCode", "Password", "MasonicSponsor", "MasonName", "MasonPhoneNumber", "MasonicLodges", "MasonicTitles", "MasonicTie", "Outcome" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedNomination.GetValue(fieldName));
					nomination.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveNominationProcess(nominationProcess);
				var response = nominationProcess.Nominations.FirstOrDefault(x => x.Soid == nomination.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Nomination>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Nominations field for NominationProcess
		/// </summary>);
		[HttpDelete("{nominationProcessSoid}/Nominations/{nominationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.NominationProcess> DeleteNominations(string nominationProcessSoid, string nominationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var nomination = nominationProcess.Nominations.FirstOrDefault(x => x.Soid == nominationSoid);
				if (nomination == null)
					throw new Exception("Nomination not found for ID " + nominationSoid);
				nominationProcess.Nominations.Remove(nomination);
				mgr.SaveNominationProcess(nominationProcess);
				var response = nominationProcess;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.NominationProcess>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region Interview
		/// <summary>
		/// Edit Interview field for NominationProcess
		/// </summary>);
		[HttpPatch("{nominationProcessSoid}/Interview")]
		public ActionResult<UpdateResult> UpdateInterview(string nominationProcessSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.NominationProcessManager();
				var nominationProcess = mgr.GetNominationProcess(nominationProcessSoid);
				var interview = nominationProcess.Interview;
				if (interview == null)
					throw new Exception("Interview not found.");
				var update = interview.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveNominationProcess(nominationProcess);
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


	}
}