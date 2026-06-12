using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.API.Communication
{
	public partial class BlogPostComment : Model
	{
		public string AuthorName { set; get; }
		public string Content { set; get; }


		public BlogPostComment() { }

		public BlogPostComment(Data.Model.Communication.BlogPostComment blogPostComment)
		{
			Soid = blogPostComment.Soid;
			CreatedOn = blogPostComment.CreatedOn;
			CreatedBy = blogPostComment.CreatedBy;
			CreatedID = blogPostComment.CreatedID;
			CreatedAt = blogPostComment.CreatedAt;
			AuthorName = blogPostComment.AuthorName;
			Content = blogPostComment.Content;

		}
	}
}
