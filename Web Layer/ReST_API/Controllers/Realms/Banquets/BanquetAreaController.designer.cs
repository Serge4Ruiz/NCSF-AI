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
	[Route("api/Banquets/BanquetArea")]
	public partial class BanquetAreaController : ControllerBase
	{
		/// <summary>
		/// Get list of BanquetArea with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Banquets.BanquetArea>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var response = mgr.GetBanquetAreaList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Banquets.BanquetArea>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of BanquetArea
		/// </summary>
		[HttpGet("~/api/Banquets/BanquetAreaList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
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
		/// Search BanquetArea based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Banquets/BanquetAreaList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea>> Search(CommonLayer.Data.Filter.Banquets.BanquetArea filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Banquets.BanquetArea>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific BanquetArea based on it's ID.
		/// </summary>
		[HttpGet("{banquetAreaSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetArea> Get(string banquetAreaSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var response = mgr.GetBanquetArea(banquetAreaSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetArea>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BanquetArea.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Banquets.BanquetArea> Add(CommonLayer.Data.Model.Banquets.BanquetArea banquetArea)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				banquetArea.CreatedOn = DateTime.UtcNow;
				banquetArea.CreatedBy = authentication.UserName;
				banquetArea.CreatedID = authentication.UserSoid;
				banquetArea.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				banquetArea.Soid = mgr.SaveBanquetArea(banquetArea);
				var response = new CommonLayer.Data.API.Banquets.BanquetArea(banquetArea);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Banquets.BanquetArea>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BanquetArea.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Banquets.BanquetArea> banquetAreaList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				foreach (var banquetArea in banquetAreaList)
				{
					banquetArea.CreatedOn = DateTime.UtcNow;
					banquetArea.CreatedBy = authentication.UserName;
					banquetArea.CreatedID = authentication.UserSoid;
					banquetArea.CreatedAt = authentication.IP;
					banquetArea.Soid = mgr.SaveBanquetArea(banquetArea);
				}
				var response = mgr.GetBanquetAreaList().Count();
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
		/// Edits a single BanquetArea field.
		/// </summary>
		[HttpPost("{banquetAreaSoid}")]
		public ActionResult<UpdateResult> UpdateField(string banquetAreaSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var update = banquetArea.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBanquetArea(banquetArea);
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
		/// Updates all the flexible fields of BanquetArea
		/// </summary>
		[HttpPatch("{banquetAreaSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string banquetAreaSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Banquets.BanquetArea> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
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
		/// Updates all the flexible fields of BanquetArea
		/// </summary>
		[HttpPatch("{banquetAreaSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetArea> Update(string banquetAreaSoid, CommonLayer.Data.Model.Banquets.BanquetArea item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetArea>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a BanquetArea
		/// </summary>
		[HttpDelete("{banquetAreaSoid}")]
		public ActionResult Delete(string banquetAreaSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				mgr.DeleteBanquetArea(banquetAreaSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region BanquetAreaHotel
		/// <summary>
		/// Get list of Hotels for BanquetArea
		/// </summary>);
		[HttpGet("{banquetAreaSoid}/Hotels")]
		public ActionResult<List<CommonLayer.Data.Model.Banquets.BanquetAreaHotel>> GetHotelss(string banquetAreaSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var response = banquetArea.Hotels;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Banquets.BanquetAreaHotel>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Hotels for BanquetArea
		/// </summary>);
		[HttpGet("{banquetAreaSoid}/Hotels/{banquetAreaHotelSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetAreaHotel> GetHotels(string banquetAreaSoid, string banquetAreaHotelSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var response = banquetArea.Hotels.FirstOrDefault(x => x.Soid == banquetAreaHotelSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetAreaHotel>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Hotels for BanquetArea
		/// </summary>);
		[HttpPost("{banquetAreaSoid}/Hotels")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetAreaHotel> AddHotels(string banquetAreaSoid, CommonLayer.Data.Model.Banquets.BanquetAreaHotel banquetAreaHotel)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				banquetAreaHotel.CreatedOn = DateTime.UtcNow;
				banquetAreaHotel.CreatedBy = authentication.UserName;
				banquetAreaHotel.CreatedID = authentication.UserSoid;
				banquetAreaHotel.CreatedAt = authentication.IP;
				banquetAreaHotel.AdjustData();
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				banquetArea.Hotels.Add(banquetAreaHotel);
				mgr.SaveBanquetArea(banquetArea);
				banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var response = banquetArea.Hotels.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetAreaHotel>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Hotels field for BanquetArea
		/// </summary>);
		[HttpPost("{banquetAreaSoid}/Hotels/{banquetAreaHotelSoid}")]
		public ActionResult<UpdateResult> UpdateHotels(string banquetAreaSoid, string banquetAreaHotelSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var banquetAreaHotel = banquetArea.Hotels.FirstOrDefault(x => x.Soid == banquetAreaHotelSoid);
				if (banquetAreaHotel == null)
					throw new Exception("BanquetAreaHotel not found for ID " + banquetAreaHotelSoid);
				var update = banquetAreaHotel.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBanquetArea(banquetArea);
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
		/// Edit entire Hotels for BanquetArea
		/// </summary>);
		[HttpPatch("{banquetAreaSoid}/Hotels/{banquetAreaHotelSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetAreaHotel> UpdateHotels(string banquetAreaSoid, string banquetAreaHotelSoid, CommonLayer.Data.Model.Banquets.BanquetAreaHotel updatedBanquetAreaHotel)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedBanquetAreaHotel.Soid;
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var banquetAreaHotel = banquetArea.Hotels.FirstOrDefault(x => x.Soid == banquetAreaHotelSoid);
				List<string> fieldNames = new List<string>() { "BanquetAreaSoid", "HotelName", "AddrStreet", "AddrCity", "AddrState", "AddrZip", "Phone", "Email", "Contact", "Url", "Map", "Active" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedBanquetAreaHotel.GetValue(fieldName));
					banquetAreaHotel.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveBanquetArea(banquetArea);
				var response = banquetArea.Hotels.FirstOrDefault(x => x.Soid == banquetAreaHotel.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetAreaHotel>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Hotels field for BanquetArea
		/// </summary>);
		[HttpDelete("{banquetAreaSoid}/Hotels/{banquetAreaHotelSoid}")]
		public ActionResult<CommonLayer.Data.Model.Banquets.BanquetArea> DeleteHotels(string banquetAreaSoid, string banquetAreaHotelSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Banquets.BanquetAreaManager();
				var banquetArea = mgr.GetBanquetArea(banquetAreaSoid);
				var banquetAreaHotel = banquetArea.Hotels.FirstOrDefault(x => x.Soid == banquetAreaHotelSoid);
				if (banquetAreaHotel == null)
					throw new Exception("BanquetAreaHotel not found for ID " + banquetAreaHotelSoid);
				banquetArea.Hotels.Remove(banquetAreaHotel);
				mgr.SaveBanquetArea(banquetArea);
				var response = banquetArea;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Banquets.BanquetArea>(response),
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