using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.DataLayer.MongoDB.Communication;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.DataAccessLayer.Communication
{
	public partial class BlogPostManager
	{
		public IEnumerable<BlogPost> GetBlogPostList()
		{
			var db = new BlogPostDB();
			foreach (var blogPost in db.GetDocuments())
				yield return blogPost.ToModel();
		}

		public long GetDocumentCount()
		{
			var db = new BlogPostDB();
			return db.GetDocumentsCount();
		}

		public IEnumerable<BlogPost> GetBlogPostList(int pageSize, int pageNumber)
		{
			var db = new BlogPostDB();
			foreach (var blogPost in db.GetDocuments(pageSize, pageNumber))
				yield return blogPost.ToModel();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.BlogPost> Search(CommonLayer.Data.Filter.Communication.BlogPost filter)
		{
			var db = new BlogPostDB();
			return db.Search(filter);
		}

		public BlogPost GetBlogPost(string soid)
		{
			var db = new BlogPostDB();
			return db.GetBlogPost(soid);
		}

		public string SaveBlogPost(BlogPost blogPost, string userSoid, string userName)
		{
			var db = new BlogPostDB();
			return db.SaveBlogPost(blogPost, userSoid, userName);
		}

		public void DeleteBlogPost(string soid)
		{
			var db = new BlogPostDB();
			db.Delete(soid);
		}

		public void Clear()
		{
			var mgr = new DataLayer.MongoDB.Communication.BlogPostDB();
			mgr.Clear();
		}
	}
}
