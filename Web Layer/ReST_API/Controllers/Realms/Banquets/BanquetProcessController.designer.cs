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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Banquets
{
	[ApiController]
	[Route("api/Banquets/BanquetProcess")]
	public partial class BanquetProcessController : ControllerBase
	{
		/// <summary>
		/// Get list of BanquetProcess with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Banquets.BanquetProcess>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetBanquetProcessList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Banquets.BanquetProcess>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of BanquetProcess
		/// </summary>
		[HttpGet("~/api/Banquets/BanquetProcessList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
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
		/// Search BanquetProcess based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Banquets/BanquetProcessList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess>> Search(CommonLayer.Data.Filter.Banquets.BanquetProcess filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Banquets.BanquetProcess>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific BanquetProcess based on it's ID.
		/// </summary>
		[HttpGet("{banquetProcessSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetProcess> Get(string banquetProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var response = mgr.GetBanquetProcess(banquetProcessSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetProcess>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BanquetProcess.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Banquets.BanquetProcess> Add(CommonLayer.Data.Model.Banquets.BanquetProcess banquetProcess)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				banquetProcess.CreatedOn = DateTime.UtcNow;
				banquetProcess.CreatedBy = authentication.UserName;
				banquetProcess.CreatedID = authentication.UserSoid;
				banquetProcess.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				banquetProcess.Soid = mgr.SaveBanquetProcess(banquetProcess);
				var response = new CommonLayer.Data.API.Banquets.BanquetProcess(banquetProcess);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Banquets.BanquetProcess>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BanquetProcess.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Banquets.BanquetProcess> banquetProcessList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				foreach (var banquetProcess in banquetProcessList)
				{
					banquetProcess.CreatedOn = DateTime.UtcNow;
					banquetProcess.CreatedBy = authentication.UserName;
					banquetProcess.CreatedID = authentication.UserSoid;
					banquetProcess.CreatedAt = authentication.IP;
					banquetProcess.Soid = mgr.SaveBanquetProcess(banquetProcess);
				}
				var response = mgr.GetBanquetProcessList().Count();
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
		/// Edits a single BanquetProcess field.
		/// </summary>
		[HttpPost("{banquetProcessSoid}")]
		public ActionResult<UpdateResult> UpdateField(string banquetProcessSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var update = banquetProcess.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBanquetProcess(banquetProcess);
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
		/// Updates all the flexible fields of BanquetProcess
		/// </summary>
		[HttpPatch("{banquetProcessSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string banquetProcessSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Banquets.BanquetProcess> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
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
		/// Updates all the flexible fields of BanquetProcess
		/// </summary>
		[HttpPatch("{banquetProcessSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetProcess> Update(string banquetProcessSoid, CommonLayer.Data.Model.Banquets.BanquetProcess item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetProcess>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a BanquetProcess
		/// </summary>
		[HttpDelete("{banquetProcessSoid}")]
		public ActionResult Delete(string banquetProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				mgr.DeleteBanquetProcess(banquetProcessSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region Banquet
		/// <summary>
		/// Get list of Banquets for BanquetProcess
		/// </summary>);
		[HttpGet("{banquetProcessSoid}/Banquets")]
		public ActionResult<List<CommonLayer.Data.Model.Banquets.Banquet>> GetBanquetss(string banquetProcessSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var response = banquetProcess.Banquets;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Banquets.Banquet>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Banquets for BanquetProcess
		/// </summary>);
		[HttpGet("{banquetProcessSoid}/Banquets/{banquetSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> GetBanquets(string banquetProcessSoid, string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var response = banquetProcess.Banquets.FirstOrDefault(x => x.Soid == banquetSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.Banquet>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Banquets for BanquetProcess
		/// </summary>);
		[HttpPost("{banquetProcessSoid}/Banquets")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> AddBanquets(string banquetProcessSoid, CommonLayer.Data.Model.Banquets.Banquet banquet)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				banquet.CreatedOn = DateTime.UtcNow;
				banquet.CreatedBy = authentication.UserName;
				banquet.CreatedID = authentication.UserSoid;
				banquet.CreatedAt = authentication.IP;
				banquet.AdjustData();
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				banquetProcess.Banquets.Add(banquet);
				mgr.SaveBanquetProcess(banquetProcess);
				banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var response = banquetProcess.Banquets.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.Banquet>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Banquets field for BanquetProcess
		/// </summary>);
		[HttpPost("{banquetProcessSoid}/Banquets/{banquetSoid}")]
		public ActionResult<UpdateResult> UpdateBanquets(string banquetProcessSoid, string banquetSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var banquet = banquetProcess.Banquets.FirstOrDefault(x => x.Soid == banquetSoid);
				if (banquet == null)
					throw new Exception("Banquet not found for ID " + banquetSoid);
				var update = banquet.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBanquetProcess(banquetProcess);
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
		/// Edit entire Banquets for BanquetProcess
		/// </summary>);
		[HttpPatch("{banquetProcessSoid}/Banquets/{banquetSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.Banquet> UpdateBanquets(string banquetProcessSoid, string banquetSoid, CommonLayer.Data.Model.Banquets.Banquet updatedBanquet)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedBanquet.Soid;
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var banquet = banquetProcess.Banquets.FirstOrDefault(x => x.Soid == banquetSoid);
				List<string> fieldNames = new List<string>() { "BanquetProcessSoid", "BanquetAreaSoid", "BanquetAreaName", "BanquetDate", "BanquetDateTime", "ReservationOn", "ReservationDate", "ReservedOn", "ReservedDate", "Venue", "AddrStreet", "AddrCity", "AddrState", "AddrZipCode", "Contact", "EmailAddress", "PhoneNumber", "Url", "Map", "MealChoices", "EmailOn", "EmailedOn", "DocumentName", "RSVPBy", "RSVPDate", "ReservationCompleted", "Notes", "SpeakerSoid", "ChaplainSoid", "TableCount", "MealInfoSentOn", "MealInfoSentDate", "DocumentTypeSoid", "DocumentBatchSoid", "HotelRooms", "RollCall" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedBanquet.GetValue(fieldName));
					banquet.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveBanquetProcess(banquetProcess);
				var response = banquetProcess.Banquets.FirstOrDefault(x => x.Soid == banquet.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.Banquet>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Banquets field for BanquetProcess
		/// </summary>);
		[HttpDelete("{banquetProcessSoid}/Banquets/{banquetSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetProcess> DeleteBanquets(string banquetProcessSoid, string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetProcessManager();
				var banquetProcess = mgr.GetBanquetProcess(banquetProcessSoid);
				var banquet = banquetProcess.Banquets.FirstOrDefault(x => x.Soid == banquetSoid);
				if (banquet == null)
					throw new Exception("Banquet not found for ID " + banquetSoid);
				banquetProcess.Banquets.Remove(banquet);
				mgr.SaveBanquetProcess(banquetProcess);
				var response = banquetProcess;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetProcess>(response),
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