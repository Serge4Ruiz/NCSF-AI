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

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Communication
{
	[ApiController]
	[Route("api/Communication/DocumentType")]
	public partial class DocumentTypeController : ControllerBase
	{
		/// <summary>
		/// Get list of DocumentType with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.DocumentType>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.GetDocumentTypeList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.DocumentType>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of DocumentType
		/// </summary>
		[HttpGet("~/api/Communication/DocumentTypeList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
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
		/// Search DocumentType based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Communication/DocumentTypeList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Communication.DocumentType>> Search(CommonLayer.Data.Filter.Communication.DocumentType filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Communication.DocumentType>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific DocumentType based on it's ID.
		/// </summary>
		[HttpGet("{documentTypeSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentType> Get(string documentTypeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var response = mgr.GetDocumentType(documentTypeSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentType>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new DocumentType.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Communication.DocumentType> Add(CommonLayer.Data.Model.Communication.DocumentType documentType)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				documentType.CreatedOn = DateTime.UtcNow;
				documentType.CreatedBy = authentication.UserName;
				documentType.CreatedID = authentication.UserSoid;
				documentType.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				documentType.Soid = mgr.SaveDocumentType(documentType);
				var response = new CommonLayer.Data.API.Communication.DocumentType(documentType);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Communication.DocumentType>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new DocumentType.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Communication.DocumentType> documentTypeList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				foreach (var documentType in documentTypeList)
				{
					documentType.CreatedOn = DateTime.UtcNow;
					documentType.CreatedBy = authentication.UserName;
					documentType.CreatedID = authentication.UserSoid;
					documentType.CreatedAt = authentication.IP;
					documentType.Soid = mgr.SaveDocumentType(documentType);
				}
				var response = mgr.GetDocumentTypeList().Count();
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
		/// Edits a single DocumentType field.
		/// </summary>
		[HttpPost("{documentTypeSoid}")]
		public ActionResult<UpdateResult> UpdateField(string documentTypeSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var update = documentType.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveDocumentType(documentType);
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
		/// Updates all the flexible fields of DocumentType
		/// </summary>
		[HttpPatch("{documentTypeSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string documentTypeSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.DocumentType> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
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
		/// Updates all the flexible fields of DocumentType
		/// </summary>
		[HttpPatch("{documentTypeSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentType> Update(string documentTypeSoid, CommonLayer.Data.Model.Communication.DocumentType item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentType>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a DocumentType
		/// </summary>
		[HttpDelete("{documentTypeSoid}")]
		public ActionResult Delete(string documentTypeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				mgr.DeleteDocumentType(documentTypeSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region DocumentBatch
		/// <summary>
		/// Get list of Batches for DocumentType
		/// </summary>);
		[HttpGet("{documentTypeSoid}/Batches")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.DocumentBatch>> GetBatchess(string documentTypeSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var response = documentType.Batches;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.DocumentBatch>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Batches for DocumentType
		/// </summary>);
		[HttpGet("{documentTypeSoid}/Batches/{documentBatchSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentBatch> GetBatches(string documentTypeSoid, string documentBatchSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var response = documentType.Batches.FirstOrDefault(x => x.Soid == documentBatchSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentBatch>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Batches for DocumentType
		/// </summary>);
		[HttpPost("{documentTypeSoid}/Batches")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentBatch> AddBatches(string documentTypeSoid, CommonLayer.Data.Model.Communication.DocumentBatch documentBatch)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				documentBatch.CreatedOn = DateTime.UtcNow;
				documentBatch.CreatedBy = authentication.UserName;
				documentBatch.CreatedID = authentication.UserSoid;
				documentBatch.CreatedAt = authentication.IP;
				documentBatch.AdjustData();
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				documentType.Batches.Add(documentBatch);
				mgr.SaveDocumentType(documentType);
				documentType = mgr.GetDocumentType(documentTypeSoid);
				var response = documentType.Batches.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentBatch>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Batches field for DocumentType
		/// </summary>);
		[HttpPost("{documentTypeSoid}/Batches/{documentBatchSoid}")]
		public ActionResult<UpdateResult> UpdateBatches(string documentTypeSoid, string documentBatchSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var documentBatch = documentType.Batches.FirstOrDefault(x => x.Soid == documentBatchSoid);
				if (documentBatch == null)
					throw new Exception("DocumentBatch not found for ID " + documentBatchSoid);
				var update = documentBatch.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveDocumentType(documentType);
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
		/// Edit entire Batches for DocumentType
		/// </summary>);
		[HttpPatch("{documentTypeSoid}/Batches/{documentBatchSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentBatch> UpdateBatches(string documentTypeSoid, string documentBatchSoid, CommonLayer.Data.Model.Communication.DocumentBatch updatedDocumentBatch)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedDocumentBatch.Soid;
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var documentBatch = documentType.Batches.FirstOrDefault(x => x.Soid == documentBatchSoid);
				List<string> fieldNames = new List<string>() { "DocumentTypeSoid", "Year", "BatchName", "ScheduledOn", "HandledOn", "Notes", "Documents" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedDocumentBatch.GetValue(fieldName));
					documentBatch.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveDocumentType(documentType);
				var response = documentType.Batches.FirstOrDefault(x => x.Soid == documentBatch.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentBatch>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Batches field for DocumentType
		/// </summary>);
		[HttpDelete("{documentTypeSoid}/Batches/{documentBatchSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.DocumentType> DeleteBatches(string documentTypeSoid, string documentBatchSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.DocumentTypeManager();
				var documentType = mgr.GetDocumentType(documentTypeSoid);
				var documentBatch = documentType.Batches.FirstOrDefault(x => x.Soid == documentBatchSoid);
				if (documentBatch == null)
					throw new Exception("DocumentBatch not found for ID " + documentBatchSoid);
				documentType.Batches.Remove(documentBatch);
				mgr.SaveDocumentType(documentType);
				var response = documentType;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.DocumentType>(response),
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