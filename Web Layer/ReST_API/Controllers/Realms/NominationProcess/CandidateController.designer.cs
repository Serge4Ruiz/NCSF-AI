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
	[Route("api/NominationProcess/Candidate")]
	public partial class CandidateController : ControllerBase
	{
		/// <summary>
		/// Get list of Candidate with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.Candidate>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var response = mgr.GetCandidateList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.Candidate>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Candidate
		/// </summary>
		[HttpGet("~/api/NominationProcess/CandidateList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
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
		/// Search Candidate based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/NominationProcess/CandidateList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.NominationProcess.Candidate>> Search(CommonLayer.Data.Filter.NominationProcess.Candidate filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.NominationProcess.Candidate>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Candidate based on it's ID.
		/// </summary>
		[HttpGet("{candidateSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Candidate> Get(string candidateSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var response = mgr.GetCandidate(candidateSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Candidate>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Candidate.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.NominationProcess.Candidate> Add(CommonLayer.Data.Model.NominationProcess.Candidate candidate)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				candidate.CreatedOn = DateTime.UtcNow;
				candidate.CreatedBy = authentication.UserName;
				candidate.CreatedID = authentication.UserSoid;
				candidate.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				candidate.Soid = mgr.SaveCandidate(candidate);
				var response = new CommonLayer.Data.API.NominationProcess.Candidate(candidate);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.NominationProcess.Candidate>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Candidate.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.NominationProcess.Candidate> candidateList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				foreach (var candidate in candidateList)
				{
					candidate.CreatedOn = DateTime.UtcNow;
					candidate.CreatedBy = authentication.UserName;
					candidate.CreatedID = authentication.UserSoid;
					candidate.CreatedAt = authentication.IP;
					candidate.Soid = mgr.SaveCandidate(candidate);
				}
				var response = mgr.GetCandidateList().Count();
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
		/// Edits a single Candidate field.
		/// </summary>
		[HttpPost("{candidateSoid}")]
		public ActionResult<UpdateResult> UpdateField(string candidateSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var update = candidate.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveCandidate(candidate);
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
		/// Updates all the flexible fields of Candidate
		/// </summary>
		[HttpPatch("{candidateSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string candidateSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.NominationProcess.Candidate> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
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
		/// Updates all the flexible fields of Candidate
		/// </summary>
		[HttpPatch("{candidateSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Candidate> Update(string candidateSoid, CommonLayer.Data.Model.NominationProcess.Candidate item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Candidate>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Candidate
		/// </summary>
		[HttpDelete("{candidateSoid}")]
		public ActionResult Delete(string candidateSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				mgr.DeleteCandidate(candidateSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region CandidateGuest
		/// <summary>
		/// Get list of Guests for Candidate
		/// </summary>);
		[HttpGet("{candidateSoid}/Guests")]
		public ActionResult<List<CommonLayer.Data.Model.NominationProcess.CandidateGuest>> GetGuestss(string candidateSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var response = candidate.Guests;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.NominationProcess.CandidateGuest>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Guests for Candidate
		/// </summary>);
		[HttpGet("{candidateSoid}/Guests/{candidateGuestSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.CandidateGuest> GetGuests(string candidateSoid, string candidateGuestSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var response = candidate.Guests.FirstOrDefault(x => x.Soid == candidateGuestSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.CandidateGuest>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Guests for Candidate
		/// </summary>);
		[HttpPost("{candidateSoid}/Guests")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.CandidateGuest> AddGuests(string candidateSoid, CommonLayer.Data.Model.NominationProcess.CandidateGuest candidateGuest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				candidateGuest.CreatedOn = DateTime.UtcNow;
				candidateGuest.CreatedBy = authentication.UserName;
				candidateGuest.CreatedID = authentication.UserSoid;
				candidateGuest.CreatedAt = authentication.IP;
				candidateGuest.AdjustData();
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				candidate.Guests.Add(candidateGuest);
				mgr.SaveCandidate(candidate);
				candidate = mgr.GetCandidate(candidateSoid);
				var response = candidate.Guests.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.CandidateGuest>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Guests field for Candidate
		/// </summary>);
		[HttpPost("{candidateSoid}/Guests/{candidateGuestSoid}")]
		public ActionResult<UpdateResult> UpdateGuests(string candidateSoid, string candidateGuestSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var candidateGuest = candidate.Guests.FirstOrDefault(x => x.Soid == candidateGuestSoid);
				if (candidateGuest == null)
					throw new Exception("CandidateGuest not found for ID " + candidateGuestSoid);
				var update = candidateGuest.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveCandidate(candidate);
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
		/// Edit entire Guests for Candidate
		/// </summary>);
		[HttpPatch("{candidateSoid}/Guests/{candidateGuestSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.CandidateGuest> UpdateGuests(string candidateSoid, string candidateGuestSoid, CommonLayer.Data.Model.NominationProcess.CandidateGuest updatedCandidateGuest)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedCandidateGuest.Soid;
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var candidateGuest = candidate.Guests.FirstOrDefault(x => x.Soid == candidateGuestSoid);
				List<string> fieldNames = new List<string>() { "CandidateSoid", "Relationship", "Meal", "Notes" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedCandidateGuest.GetValue(fieldName));
					candidateGuest.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveCandidate(candidate);
				var response = candidate.Guests.FirstOrDefault(x => x.Soid == candidateGuest.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.CandidateGuest>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Guests field for Candidate
		/// </summary>);
		[HttpDelete("{candidateSoid}/Guests/{candidateGuestSoid}")]
		public ActionResult<CommonLayer.Data.Model.NominationProcess.Candidate> DeleteGuests(string candidateSoid, string candidateGuestSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.NominationProcess.CandidateManager();
				var candidate = mgr.GetCandidate(candidateSoid);
				var candidateGuest = candidate.Guests.FirstOrDefault(x => x.Soid == candidateGuestSoid);
				if (candidateGuest == null)
					throw new Exception("CandidateGuest not found for ID " + candidateGuestSoid);
				candidate.Guests.Remove(candidateGuest);
				mgr.SaveCandidate(candidate);
				var response = candidate;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.NominationProcess.Candidate>(response),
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