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
	[Route("api/Communication/BlogPost")]
	public partial class BlogPostController : ControllerBase
	{
		/// <summary>
		/// Get list of BlogPost with or without pagination.
		/// </summary>
		[HttpGet("")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.BlogPost>> GetPage(int pageSize, int pageNumber)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var response = mgr.GetBlogPostList(pageSize, pageNumber);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.BlogPost>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get count of BlogPost
		/// </summary>
		[HttpGet("~/api/Communication/BlogPostList/Count")]
		public ActionResult<long> GetSize()
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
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
		/// Search BlogPost based on filter, with or without pagination.
		/// </summary>
		[HttpPost("~/api/Communication/BlogPostList/Search")]
		public ActionResult<IEnumerable<CommonLayer.Data.API.Communication.BlogPost>> Search(CommonLayer.Data.Filter.Communication.BlogPost filter)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var response = mgr.Search(filter);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<IEnumerable<CommonLayer.Data.API.Communication.BlogPost>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Get a specific BlogPost based on it's ID.
		/// </summary>
		[HttpGet("{blogPostSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPost> Get(string blogPostSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var response = mgr.GetBlogPost(blogPostSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPost>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BlogPost.
		/// </summary>
		[HttpPost("")]
		public ActionResult<CommonLayer.Data.API.Communication.BlogPost> Add(CommonLayer.Data.Model.Communication.BlogPost blogPost)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				blogPost.CreatedOn = DateTime.UtcNow;
				blogPost.CreatedBy = authentication.UserName;
				blogPost.CreatedID = authentication.UserSoid;
				blogPost.CreatedAt = authentication.IP;
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				blogPost.Soid = mgr.SaveBlogPost(blogPost);
				var response = new CommonLayer.Data.API.Communication.BlogPost(blogPost);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.API.Communication.BlogPost>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Creates a new BlogPost.
		/// </summary>
		[HttpPost("List")]
		public ActionResult<int> Add(List<CommonLayer.Data.Model.Communication.BlogPost> blogPostList)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				foreach (var blogPost in blogPostList)
				{
					blogPost.CreatedOn = DateTime.UtcNow;
					blogPost.CreatedBy = authentication.UserName;
					blogPost.CreatedID = authentication.UserSoid;
					blogPost.CreatedAt = authentication.IP;
					blogPost.Soid = mgr.SaveBlogPost(blogPost);
				}
				var response = mgr.GetBlogPostList().Count();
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
		/// Edits a single BlogPost field.
		/// </summary>
		[HttpPost("{blogPostSoid}")]
		public ActionResult<UpdateResult> UpdateField(string blogPostSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var update = blogPost.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBlogPost(blogPost);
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
		/// Updates all the flexible fields of BlogPost
		/// </summary>
		[HttpPatch("{blogPostSoid}/Update")]
		public ActionResult<List<UpdateResult>> Update(string blogPostSoid, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.BlogPost> update)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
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
		/// Updates all the flexible fields of BlogPost
		/// </summary>
		[HttpPatch("{blogPostSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPost> Update(string blogPostSoid, CommonLayer.Data.Model.Communication.BlogPost item)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var result = mgr.Update(authentication.UserSoid, authentication.UserName, item);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPost>(result),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		/// <summary>
		/// Deletes a BlogPost
		/// </summary>
		[HttpDelete("{blogPostSoid}")]
		public ActionResult Delete(string blogPostSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				mgr.DeleteBlogPost(blogPostSoid);
				return new ContentResult
				{
					StatusCode = (int)HttpStatusCode.NoContent
				};
			}
			catch (WebLayer.ReST_API.Models.AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { Models.ExceptionReporter.Report(ex); return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError}; }
		}

		#region BlogPostComment
		/// <summary>
		/// Get list of Comments for BlogPost
		/// </summary>);
		[HttpGet("{blogPostSoid}/Comments")]
		public ActionResult<List<CommonLayer.Data.Model.Communication.BlogPostComment>> GetCommentss(string blogPostSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var response = blogPost.Comments;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<List<CommonLayer.Data.Model.Communication.BlogPostComment>>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Get specifig Comments for BlogPost
		/// </summary>);
		[HttpGet("{blogPostSoid}/Comments/{blogPostCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPostComment> GetComments(string blogPostSoid, string blogPostCommentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var response = blogPost.Comments.FirstOrDefault(x => x.Soid == blogPostCommentSoid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPostComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Create new Comments for BlogPost
		/// </summary>);
		[HttpPost("{blogPostSoid}/Comments")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPostComment> AddComments(string blogPostSoid, CommonLayer.Data.Model.Communication.BlogPostComment blogPostComment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				blogPostComment.CreatedOn = DateTime.UtcNow;
				blogPostComment.CreatedBy = authentication.UserName;
				blogPostComment.CreatedID = authentication.UserSoid;
				blogPostComment.CreatedAt = authentication.IP;
				blogPostComment.AdjustData();
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				blogPost.Comments.Add(blogPostComment);
				mgr.SaveBlogPost(blogPost);
				blogPost = mgr.GetBlogPost(blogPostSoid);
				var response = blogPost.Comments.OrderBy(x => x.CreatedOn).Last();
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPostComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Edit Comments field for BlogPost
		/// </summary>);
		[HttpPost("{blogPostSoid}/Comments/{blogPostCommentSoid}")]
		public ActionResult<UpdateResult> UpdateComments(string blogPostSoid, string blogPostCommentSoid, ChangeRequest change)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var blogPostComment = blogPost.Comments.FirstOrDefault(x => x.Soid == blogPostCommentSoid);
				if (blogPostComment == null)
					throw new Exception("BlogPostComment not found for ID " + blogPostCommentSoid);
				var update = blogPostComment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				mgr.SaveBlogPost(blogPost);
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
		/// Edit entire Comments for BlogPost
		/// </summary>);
		[HttpPatch("{blogPostSoid}/Comments/{blogPostCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPostComment> UpdateComments(string blogPostSoid, string blogPostCommentSoid, CommonLayer.Data.Model.Communication.BlogPostComment updatedBlogPostComment)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				ChangeRequest change = new ChangeRequest();
				change.UserName = authentication.UserName;
				change.UserSoid = authentication.UserSoid;
				change.ObjectSoid = updatedBlogPostComment.Soid;
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var blogPostComment = blogPost.Comments.FirstOrDefault(x => x.Soid == blogPostCommentSoid);
				List<string> fieldNames = new List<string>() { "AuthorName", "Content" };
				foreach (var fieldName in fieldNames)
				{
					change.FieldName = fieldName;
					change.Data = Convert.ToString(updatedBlogPostComment.GetValue(fieldName));
					blogPostComment.Update(change.UserName, change.UserSoid, change.FieldName, change.Data);
				}
				mgr.SaveBlogPost(blogPost);
				var response = blogPost.Comments.FirstOrDefault(x => x.Soid == blogPostComment.Soid);
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPostComment>(response),
					ContentType = "application/json",
					StatusCode = (int)HttpStatusCode.OK
				};
			}
			catch (AuthenticationException aex) { return new ContentResult { Content = JsonSerializer.Serialize(aex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.Unauthorized }; }
			catch (Exception ex) { return new ContentResult { Content = JsonSerializer.Serialize(ex.Message), ContentType = "application/json", StatusCode = (int)HttpStatusCode.InternalServerError }; }
		}

		/// <summary>
		/// Deletes Comments field for BlogPost
		/// </summary>);
		[HttpDelete("{blogPostSoid}/Comments/{blogPostCommentSoid}")]
		public ActionResult<CommonLayer.Data.Model.Communication.BlogPost> DeleteComments(string blogPostSoid, string blogPostCommentSoid)
		{
			try
			{
				var authentication = new Models.Authentication(Request, "NCSF");
				var mgr = new BusinessLayer.Communication.BlogPostManager();
				var blogPost = mgr.GetBlogPost(blogPostSoid);
				var blogPostComment = blogPost.Comments.FirstOrDefault(x => x.Soid == blogPostCommentSoid);
				if (blogPostComment == null)
					throw new Exception("BlogPostComment not found for ID " + blogPostCommentSoid);
				blogPost.Comments.Remove(blogPostComment);
				mgr.SaveBlogPost(blogPost);
				var response = blogPost;
				return new ContentResult
				{
					Content = JsonSerializer.Serialize<CommonLayer.Data.Model.Communication.BlogPost>(response),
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