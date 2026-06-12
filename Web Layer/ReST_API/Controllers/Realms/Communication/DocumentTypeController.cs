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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Communication
{
	public partial class DocumentTypeController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="banquetSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Communication/DocumentType/{banquetSoid}/CreateBanquetInvitationDocuments")]
		public ActionResult CreateBanquetInvitationDocuments(string banquetSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				mgr.CreateBanquetInvitationDocuments(banquetSoid, null, null);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="documentTypeSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Communication/DocumentTypesList")]
		public ActionResult<List<CommonLayer.Data.API.Communication.DocumentType>> GetDocumentTypeList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.GetDocumentTypesList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="documentTypeSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Communication/DocumentType/{documentTypeSoid}/BatchList")]
		public ActionResult<List<CommonLayer.Data.API.Communication.DocumentBatch>> GetBatchList(string documentTypeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.GetBatchList(documentTypeSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="documentTypeSoid"></param>
		/// <param name="batchSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Communication/DocumentType/{documentTypeSoid}/Batch/{batchSoid}")]
		public ActionResult<List<CommonLayer.Data.API.Communication.Document>> GetBatchDocumentList(string documentTypeSoid, string batchSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.GetBatchDocumentList(documentTypeSoid, batchSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Communication/DocumentType/{documentTypeSoid}/Batch/{batchSoid}/Document/{documentSoid}")]
		public ActionResult DeleteDocument(string documentTypeSoid, string batchSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				 var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				mgr.DeleteDocument(documentTypeSoid, batchSoid, documentSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Communication/DocumentTypes/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				mgr.Backup();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		/// <returns></returns>
		[HttpPost("~/api/Communication/DocumentTypes/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
