using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Authentication;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.ReST_API.Controllers.Realms.Nomination
{
	public partial class ApplicationController : ControllerBase
	{
		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/CreateApplications")]
		public ActionResult CreateApplications()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.CreateApplications();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/Current")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.Application>> GetApplicationsForCurrentYear()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetApplicationList().Where(a => a.Year == DateTime.Today.Year).ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/Applications/LetterSent/{letterSentOn}")]
		public ActionResult SetLetterSentDate(string letterSentOn)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.Inform(letterSentOn);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/Application/{applicationSoid}/Signature/{signer}/{decision}")]
		public ActionResult Agree(string applicationSoid, string signer, string decision)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.Sign(applicationSoid, signer, decision);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpPatch("~/api/Nomination/Application/{applicationSoid}/Timestamp/{fieldName}/Rule/{rule}")]
		public ActionResult AdjustTimestamp(string applicationSoid, string fieldName, string rule)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.AdjustTimestamp(applicationSoid, fieldName, rule);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="flag"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Application/{soid}/ToggleApplicationFlag/{flag}")]
		public ActionResult ToggleApplicationFlag(string soid, string flag)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ToggleApplicationFlag(soid, flag);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationCountTotal")]
		public ActionResult<int> ApplicationCountTotal()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.ApplicationCountTotal;
				return Ok(response);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationMetrics")]
		public ActionResult<CommonLayer.Data.API.Nomination.CurrrentMetrics> ApplicationMetrics()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetApplicationMetrics();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationCountInProcess")]
		public ActionResult<int> ApplicationCountInProcess()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.ApplicationCountInProcess;
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationCountSubmitted")]
		public ActionResult<int> ApplicationCountSubmitted()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.ApplicationCountSubmitted;
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationCountCompleted")]
		public ActionResult<int> ApplicationCountCompleted()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.ApplicationCountCompleted;
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicationCountApproved")]
		public ActionResult<int> ApplicationCountApproved()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.ApplicationCountApproved;
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/SelectionMetrics")]
		public ActionResult<CommonLayer.Data.API.Nomination.CurrrentMetrics> SelectionMetrics()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.SelectionMetrics();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="status"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Application/{soid}/ToggleApplicationStatus")]
		public ActionResult ApplicationCountByStatus(string soid, string status)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ToggleApplicationStatus(soid, status);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/Applications/ResetApplicantStatus")]
		public ActionResult ResetApplicantStatus()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ResetApplicantStatus();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/UpdateApplication")]
		public ActionResult<UpdateResult> UpdateApplication(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				request.UserSoid = authentication.UserSoid;
				request.UserName = authentication.UserName;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.UpdateApplication(request);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/UpdateApplicationSelf")]
		public ActionResult<UpdateResult> UpdateApplicationSelf(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				request.UserSoid = authentication.UserSoid;
				request.UserName = authentication.UserName;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.UpdateApplicationSelf(request);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/UpdateApplicationParents")]
		public ActionResult<UpdateResult> UpdateApplicationParents(ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				request.UserSoid = authentication.UserSoid;
				request.UserName = authentication.UserName;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.UpdateApplicationParents(request);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="dependentSoid"></param>
		/// <param name="change"></param>
		/// <returns></returns>
		[HttpPatch("~/api/Nomination/{applicationSoid}/Applications/{dependentSoid}/UpdateApplicationDependent")]
		public ActionResult<CommonLayer.Data.API.Nomination.ApplicationDependent> UpdateApplicationDependent(string applicationSoid, string dependentSoid, ChangeRequest request)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				request.UserSoid = authentication.UserSoid;
				request.UserName = authentication.UserName;
				request.ObjectSoid = $"{applicationSoid}-{dependentSoid}";
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.UpdateApplicationDependent(request);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Application/{applicationSoid}/SubmitApplication")]
		public ActionResult SubmitApplication(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.SubmitApplication(applicationSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="year"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Application/{year}/RankApplicants")]
		public ActionResult RankApplicants()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.RankApplications();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Application/{applicationSoid}/AddDependent")]
		public ActionResult<CommonLayer.Data.Model.Nomination.ApplicationDependent> AddDependent(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.AddApplicationDependent(applicationSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="dependentSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/Application/{applicationSoid}/DeleteDependent/{dependentSoid}")]
		public ActionResult DeleteDependent(string applicationSoid, string dependentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.DeleteApplicationDependent(applicationSoid, dependentSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/Applications/DeleteAllApplications")]
		public ActionResult DeleteAllApplications()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.DeleteAllApplications();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Uploads a document
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="documentType"></param>
		/// <param name="mimeType"></param>
		/// <param name="file"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Application/{applicationSoid}/Document/{documentType}/Upload/{mimeType}")]
		public ActionResult UploadApplicationDocument(string applicationSoid, string documentType, string mimeType, [FromForm] IFormFile file)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				if (file == null)
					throw new Exception("File is required.");
				string reference = Guid.NewGuid().ToString();
				string extension = file.FileName.Split('.').Last().ToLower();
				var dataRoot = Config.Instance.GetAppSetting("DataRoot");
				var fileFullName = Path.Combine(dataRoot, "Applications", DateTime.Today.Year.ToString(), applicationSoid, $"{reference}.{extension}");
				FileInfo info = new FileInfo(fileFullName);
				if (!info.Directory.Exists)
					info.Directory.Create();
				if (info.Exists)
					info.Delete();
				using (var stream = new FileStream(fileFullName, FileMode.Create))
					file.CopyTo(stream);
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ImportDocument(authentication.UserSoid, authentication.UserName, applicationSoid, documentType, reference, extension, file.FileName, file.Length, mimeType);
				return NoContent();
			}
			catch (Models.AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Returns a specified Document from a given Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="documentSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Application/{applicationSoid}/Document/{documentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Document> GetApplicationDocument(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetDocument(applicationSoid, documentSoid);
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Returns the File for a specified Document from a given Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="documentSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Application/{applicationSoid}/Document/{documentSoid}/File")]
		public ActionResult GetApplicationDocumentFile(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileName = "New file";
				var file = mgr.GetDocumentFile(applicationSoid, documentSoid, out fileName);
				return File(file.OpenRead(), "application/json", fileName);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Returns the File for a specified Document from a given Application
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="documentSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Application/{applicationSoid}/Document/{documentSoid}/Thumbnail")]
		public ActionResult<string> GetApplicationDocumentThumbnail(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string thumbnail = mgr.GetDocumentThumbnail(applicationSoid, documentSoid);
				return Ok(JsonSerializer.Serialize(thumbnail));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// Marks an existing Document as Deleted, keeping track of the deletion parameters
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <param name="documentSoid"></param>
		/// <returns></returns>
		[HttpDelete("~/api/Nomination/Application/{applicationSoid}/Document/{documentSoid}")]
		public ActionResult DeleteApplicationDocument(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.DeleteDocument(authentication.UserSoid, authentication.UserName, applicationSoid, documentSoid);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/BuildNotifications")]
		public ActionResult<string> BuildNotifications()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.BuildNotifications();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/DownloadApplications")]
		public ActionResult DownloadApplications()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileFullName = mgr.ExportApplications();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/DownloadApplicants")]
		public ActionResult DownloadApplicants()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileFullName = mgr.ExportApplicants();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/DownloadApplicantsReport")]
		public ActionResult DownloadApplicantsReport()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileFullName = mgr.ExportApplicantsReport();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="applicationSoid"></param>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/DownloadApplicantSheet/{applicationSoid}")]
		public ActionResult DownloadApplicantSheet(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileFullName = mgr.ExportSelectionStudentSheet(applicationSoid);
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/pdf", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/ApplicantSheets/Build")]
		public ActionResult DownloadApplicantSheets()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				string fileFullName = mgr.ExportSelectionStudentSheets();
				FileInfo info = new FileInfo(fileFullName);
				return File(info.OpenRead(), "application/pdf", info.Name);
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		[HttpGet("~/api/Nomination/Applications/ApplicantSheets/Download")]
		public ActionResult CreateApplicationSheetsStream()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "MariposaTraining");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				MemoryStream stream = mgr.CreateApplicationSheets();
				return File(stream.ToArray(), "application/pdf", "Decision Package.pdf");
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileFullName"></param>
		/// <param name="path"></param>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/ImportApplications")]
		public ActionResult ImportApplications(string fileFullName, string path)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ImportApplications(fileFullName, path);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpPost("~/api/Nomination/Applications/ImportApplicationForm")]
		public ActionResult ImportApplicationForm()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.ImportApplicationForm();
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/All")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.Application>> GetApplicationsList()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetApplicationList().ToList();
				return Ok(JsonSerializer.Serialize(response));
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		[HttpGet("~/api/Nomination/Applications/Backup")]
		public ActionResult Backup()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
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
		[HttpPost("~/api/Nomination/Applications/Restore")]
		public ActionResult Restore(bool clearExisting)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.Restore(clearExisting);
				return NoContent();
			}
			catch (AuthenticationException aex) { return Unauthorized(aex.Message); }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return StatusCode(500, ex.Message);}
		}
	}
}
