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
	public partial class BlogPostComment : BaseObject
	{
		#region Variables

		#endregion

		#region Properties
		public string AuthorName { set; get; }
		public string Content { set; get; }

		#endregion

		public BlogPostComment()
			: base()
		{
		}

		public BlogPostComment(CommonLayer.Data.Model.Communication.BlogPostComment blogPostComment, string userSoid, string userName) : base(blogPostComment)
		{
			if (blogPostComment == null)
				return;
			if (blogPostComment.Soid.IsNullOrEmpty())
			{
				CreatedOn = DateTime.UtcNow;
				CreatedID = userSoid;
				CreatedBy = userName;
			}
			else
			{
				Id = new ObjectId(blogPostComment.Soid);
				LastSavedOn = DateTime.UtcNow;
			}
			AuthorName = blogPostComment.AuthorName;
			Content = blogPostComment.Content;

		}

		public CommonLayer.Data.Model.Communication.BlogPostComment ToModel()
		{
			var blogPostComment = new CommonLayer.Data.Model.Communication.BlogPostComment();
			blogPostComment.Soid = Id.ToString();
			foreach (var update in Updates)
				blogPostComment.Updates.Add(update.ToModel());
			blogPostComment.CreatedAt = CreatedAt;
			blogPostComment.CreatedBy = CreatedBy;
			blogPostComment.CreatedID = CreatedID;
			blogPostComment.CreatedOn = CreatedOn;
			foreach (var update in Modifications)
				blogPostComment.Modifications.Add(update.ToModel());
			blogPostComment.AuthorName = AuthorName;
			blogPostComment.Content = Content;

			return blogPostComment;
		}
	}
}
