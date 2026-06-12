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
	[Route("api/Nomination/Application")]
	public partial class ApplicationController : ControllerBase
	{
		/// <summary>
		/// Get list of Application with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.Application>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetApplicationList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.Application>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of Application
		/// </summary>
		[HttpGet("~/api/Nomination/ApplicationList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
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
		/// Search Application based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Nomination/ApplicationList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Nomination.Application>> Search(CommonLayer.Data.Filter.Nomination.Application filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Nomination.Application>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific Application based on it's ID.
		/// </summary>
		[HttpGet("{applicationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Application> Get(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var response = mgr.GetApplication(applicationSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Application>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Application.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Nomination.Application> Add(CommonLayer.Data.Model.Nomination.Application application)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				application.CreatedOn = DateTime.UtcNow;
				application.CreatedBy = authentication.UserName;
				application.CreatedID = authentication.UserSoid;
				application.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				application.Soid = mgr.SaveApplication(application);
				var response = new CommonLayer.Data.API.Nomination.Application(application);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Nomination.Application>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new Application.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Nomination.Application> applicationList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				foreach (var application in applicationList)
				{
					application.CreatedOn = DateTime.UtcNow;
					application.CreatedBy = authentication.UserName;
					application.CreatedID = authentication.UserSoid;
					application.CreatedAt = authentication.IP;
					application.Soid = mgr.SaveApplication(application);
				}
				var response = mgr.GetApplicationList().Count();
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
		/// Edits a single Application field.
		/// </summary>
		[HttpPost("{applicationSoid}")]
		public ActionResult<UpdateResult> UpdateField(string applicationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var update = application.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplication(application);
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
		/// Updates all the flexible fields of Application
		/// </summary>
		[HttpPatch("{applicationSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string applicationSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Nomination.Application> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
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
		/// Updates all the flexible fields of Application
		/// </summary>
		[HttpPatch("{applicationSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Application> Update(string applicationSoid, CommonLayer.Data.Model.Nomination.Application item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Application>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a Application
		/// </summary>
		[HttpDelete("{applicationSoid}")]
		public ActionResult Delete(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				mgr.DeleteApplication(applicationSoid);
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
		/// Edit ApplicationSelf field for Application
		/// </summary>);
		[HttpPatch("{applicationSoid}/ApplicationSelf")]
		public ActionResult<UpdateResult> UpdateApplicationSelf(string applicationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var applicationSelf = application.ApplicationSelf;
				if (applicationSelf == null)
					throw new Exception("ApplicationSelf not found.");
				var update = applicationSelf.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplication(application);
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

		#region ApplicationParents
		/// <summary>
		/// Edit ApplicationParents field for Application
		/// </summary>);
		[HttpPatch("{applicationSoid}/ApplicationParents")]
		public ActionResult<UpdateResult> UpdateApplicationParents(string applicationSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var applicationParents = application.ApplicationParents;
				if (applicationParents == null)
					throw new Exception("ApplicationParents not found.");
				var update = applicationParents.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplication(application);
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
		/// Get list of ApplicationDependents for Application
		/// </summary>);
		[HttpGet("{applicationSoid}/ApplicationDependents")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.ApplicationDependent>> GetApplicationDependentss(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var response = application.ApplicationDependents;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.ApplicationDependent>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig ApplicationDependents for Application
		/// </summary>);
		[HttpGet("{applicationSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.ApplicationDependent> GetApplicationDependents(string applicationSoid, string applicationDependentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var response = application.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new ApplicationDependents for Application
		/// </summary>);
		[HttpPost("{applicationSoid}/ApplicationDependents")]
		public ActionResult<CommonLayer.Data.Model.Nomination.ApplicationDependent> AddApplicationDependents(string applicationSoid, CommonLayer.Data.Model.Nomination.ApplicationDependent applicationDependent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				applicationDependent.CreatedOn = DateTime.UtcNow;
				applicationDependent.CreatedBy = authentication.UserName;
				applicationDependent.CreatedID = authentication.UserSoid;
				applicationDependent.CreatedAt = authentication.IP;
				applicationDependent.AdjustData();
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				application.ApplicationDependents.Add(applicationDependent);
				mgr.SaveApplication(application);
				application = mgr.GetApplication(applicationSoid);
				var response = application.ApplicationDependents.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit ApplicationDependents field for Application
		/// </summary>);
		[HttpPost("{applicationSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<UpdateResult> UpdateApplicationDependents(string applicationSoid, string applicationDependentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var applicationDependent = application.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				if (applicationDependent == null)
					throw new Exception("ApplicationDependent not found for ID " + applicationDependentSoid);
				var update = applicationDependent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplication(application);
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
		/// Edit entire ApplicationDependents for Application
		/// </summary>);
		[HttpPatch("{applicationSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.ApplicationDependent> UpdateApplicationDependents(string applicationSoid, string applicationDependentSoid, CommonLayer.Data.Model.Nomination.ApplicationDependent updatedApplicationDependent)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedApplicationDependent.Soid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var applicationDependent = application.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				List<string> fieldNames = new List<string>() { "FullName", "Relationship", "BirthYear", "FatherDegree", "MotherDegree", "Comment" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedApplicationDependent.GetValue(fieldName));
					applicationDependent.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveApplication(application);
				var response = application.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependent.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.ApplicationDependent>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes ApplicationDependents field for Application
		/// </summary>);
		[HttpDelete("{applicationSoid}/ApplicationDependents/{applicationDependentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Application> DeleteApplicationDependents(string applicationSoid, string applicationDependentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var applicationDependent = application.ApplicationDependents.FirstOrDefault(x => x.Soid == applicationDependentSoid);
				if (applicationDependent == null)
					throw new Exception("ApplicationDependent not found for ID " + applicationDependentSoid);
				application.ApplicationDependents.Remove(applicationDependent);
				mgr.SaveApplication(application);
				var response = application;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Application>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}
		#endregion

		#region Document
		/// <summary>
		/// Get list of DocumentList for Application
		/// </summary>);
		[HttpGet("{applicationSoid}/DocumentList")]
		public ActionResult<List<CommonLayer.Data.Model.Nomination.Document>> GetDocumentLists(string applicationSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var response = application.DocumentList;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Nomination.Document>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig DocumentList for Application
		/// </summary>);
		[HttpGet("{applicationSoid}/DocumentList/{documentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Document> GetDocumentList(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var response = application.DocumentList.FirstOrDefault(x => x.Soid == documentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Document>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new DocumentList for Application
		/// </summary>);
		[HttpPost("{applicationSoid}/DocumentList")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Document> AddDocumentList(string applicationSoid, CommonLayer.Data.Model.Nomination.Document document)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				document.CreatedOn = DateTime.UtcNow;
				document.CreatedBy = authentication.UserName;
				document.CreatedID = authentication.UserSoid;
				document.CreatedAt = authentication.IP;
				document.AdjustData();
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				application.DocumentList.Add(document);
				mgr.SaveApplication(application);
				application = mgr.GetApplication(applicationSoid);
				var response = application.DocumentList.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Document>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit DocumentList field for Application
		/// </summary>);
		[HttpPost("{applicationSoid}/DocumentList/{documentSoid}")]
		public ActionResult<UpdateResult> UpdateDocumentList(string applicationSoid, string documentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var document = application.DocumentList.FirstOrDefault(x => x.Soid == documentSoid);
				if (document == null)
					throw new Exception("Document not found for ID " + documentSoid);
				var update = document.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveApplication(application);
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
		/// Edit entire DocumentList for Application
		/// </summary>);
		[HttpPatch("{applicationSoid}/DocumentList/{documentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Document> UpdateDocumentList(string applicationSoid, string documentSoid, CommonLayer.Data.Model.Nomination.Document updatedDocument)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedDocument.Soid;
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var document = application.DocumentList.FirstOrDefault(x => x.Soid == documentSoid);
				List<string> fieldNames = new List<string>() { "DocumentType", "FileName", "Extension", "FileType", "Length", "MimeType", "Reference", "DeletedOn", "DeleteID", "DeletedBy" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedDocument.GetValue(fieldName));
					document.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveApplication(application);
				var response = application.DocumentList.FirstOrDefault(x => x.Soid == document.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Document>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes DocumentList field for Application
		/// </summary>);
		[HttpDelete("{applicationSoid}/DocumentList/{documentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Nomination.Application> DeleteDocumentList(string applicationSoid, string documentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Nomination.ApplicationManager();
				var application = mgr.GetApplication(applicationSoid);
				var document = application.DocumentList.FirstOrDefault(x => x.Soid == documentSoid);
				if (document == null)
					throw new Exception("Document not found for ID " + documentSoid);
				application.DocumentList.Remove(document);
				mgr.SaveApplication(application);
				var response = application;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Nomination.Application>(response),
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