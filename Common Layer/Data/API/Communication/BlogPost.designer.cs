using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class BlogPost : Model
	{
		public bool Active { set; get; }
		public string Author { set; get; }
		public DateTime? PublishOn { set; get; }
		public string Subject { set; get; }
		public string Synopsis { set; get; }
		public string Body { set; get; }
		public string Category { set; get; }
		public int TagsCount { set; get; }
		public int CommentsCount { set; get; }


		public BlogPost() { }

		public BlogPost(Data.Model.Communication.BlogPost blogPost)
		{
			Soid = blogPost.Soid;
			CreatedOn = blogPost.CreatedOn;
			CreatedBy = blogPost.CreatedBy;
			CreatedID = blogPost.CreatedID;
			CreatedAt = blogPost.CreatedAt;
			Active = blogPost.Active;
			Author = blogPost.Author;
			PublishOn = blogPost.PublishOn;
			Subject = blogPost.Subject;
			Synopsis = blogPost.Synopsis;
			Body = blogPost.Body;
			Category = blogPost.Category;
			TagsCount = blogPost.Tags.Count();
			CommentsCount = blogPost.Comments.Count();

		}
	}
}
