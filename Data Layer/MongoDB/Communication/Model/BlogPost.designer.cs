using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using NCSF.Portal.CommonLayer.Core;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Core.Extensions;

namespace NCSF.Portal.DataLayer.MongoDB.Communication.Model
{
	[BsonIgnoreExtraElements]
	public partial class BlogPost : BaseDocument
	{
		#region Variables
		private List<string> _Tags;
		private List<BlogPostComment> _Comments;

		#endregion

		#region Properties
		public bool Active { set; get; }
		public string Author { set; get; }
		public DateTime? PublishOn { set; get; }
		public string Subject { set; get; }
		public string Synopsis { set; get; }
		public string Body { set; get; }
		public List<string> Tags { set { _Tags = value; } get { return _Tags ?? (_Tags = new List<string>()); } }
		public string Category { set; get; }
		public List<BlogPostComment> Comments { set { _Comments = value; } get { return _Comments ?? (_Comments = new List<BlogPostComment>()); } }

		#endregion

		public BlogPost()
			: base()
		{
		}

		public BlogPost(CommonLayer.Data.Model.Communication.BlogPost blogPost, string userSoid, string userName) : base(blogPost)
		{
			if (blogPost == null)
				return;
			if (blogPost.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(blogPost.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			Active = blogPost.Active;
			Author = blogPost.Author;
			PublishOn = blogPost.PublishOn;
			Subject = blogPost.Subject;
			Synopsis = blogPost.Synopsis;
			Body = blogPost.Body;
			foreach (string val in blogPost.Tags)
				Tags.Add(val);
			Category = blogPost.Category;
			foreach (var blogPostComment in blogPost.Comments)
				Comments.Add(new BlogPostComment(blogPostComment, userSoid, userName));

		}

		public CommonLayer.Data.Model.Communication.BlogPost ToModel()
		{
			var blogPost = new CommonLayer.Data.Model.Communication.BlogPost();
			blogPost.Soid = Id.ToString();
			foreach (var update in Updates)
				blogPost.Updates.Add(update.ToModel());
			blogPost.CreatedAt = CreatedAt;
			blogPost.CreatedBy = CreatedBy;
			blogPost.CreatedID = CreatedID;
			blogPost.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				blogPost.Modifications.Add(update.ToModel());
			blogPost.Active = Active;
			blogPost.Author = Author;
			blogPost.PublishOn = PublishOn;
			blogPost.Subject = Subject;
			blogPost.Synopsis = Synopsis;
			blogPost.Body = Body;
			foreach (string val in Tags)
				blogPost.Tags.Add(val);
			blogPost.Category = Category;
			foreach (var blogPostComment in Comments)
				blogPost.Comments.Add(blogPostComment.ToModel());

			return blogPost;
		}
	}
}
