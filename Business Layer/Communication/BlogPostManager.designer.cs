using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NCSF.Portal.CommonLayer.Core.Utility;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.BusinessLayer.Communication
{
	public partial class BlogPostManager
	{
		public IEnumerable<BlogPost> GetBlogPostList()
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.GetBlogPostList();
		}

		public long GetDocumentCount()
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.GetDocumentCount();
		}

		public List<BlogPost> GetBlogPostList(int pageSize, int pageNumber)
		{
			if (pageSize == 0)
				return GetBlogPostList().ToList();
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.GetBlogPostList(pageSize, pageNumber).ToList();
		}

		public IEnumerable<CommonLayer.Data.API.Communication.BlogPost> Search(CommonLayer.Data.Filter.Communication.BlogPost filter)
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.Search(filter);
		}

		public BlogPost GetBlogPost(string soid)
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.GetBlogPost(soid);
		}

		public string SaveBlogPost(BlogPost blogPost)
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			return mgr.SaveBlogPost(blogPost);
		}

		public void DeleteBlogPost(string soid)
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			mgr.DeleteBlogPost(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string ip, string soid, string fieldName, string data)
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			CommonLayer.Core.Serialization.Log.Access.Record(userName, userSoid, ip, "BlogPost", soid, fieldName, data);
			return mgr.Update(userName, userSoid, soid, fieldName, data);
		}

		public List<UpdateResult> Update(string userSoid, string userName, CommonLayer.Core.Utility.BatchUpdateModel<CommonLayer.Data.Model.Communication.BlogPost> update)
		{
			var resultList = new List<UpdateResult>();
			var dbBlogPost = GetBlogPost(update.Item.Soid);
			var fieldNames = new List<string>() { "Active", "Author", "PublishOn", "Subject", "Synopsis", "Body", "Category" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(update.Item.GetValue(fieldName));
				if (update.FieldUpdates.Count == 0 || update.FieldUpdates.Contains(fieldName))
				{
					try
					{
						resultList.Add(dbBlogPost.Update(userName, userSoid, fieldName, data));
					}
					catch (Exception ex)
					{
						resultList.Add(new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid });
					}
				}
			}
			SaveBlogPost(dbBlogPost);
			return resultList;
		}

		public CommonLayer.Data.Model.Communication.BlogPost Update(string userSoid, string userName, CommonLayer.Data.Model.Communication.BlogPost item)
		{
			var dbBlogPost = GetBlogPost(item.Soid);
			var fieldNames = new List<string>() { "Active", "Author", "PublishOn", "Subject", "Synopsis", "Body", "Category" };
			foreach (var fieldName in fieldNames)
			{
				string data = Convert.ToString(item.GetValue(fieldName));
				try
				{
					dbBlogPost.Update(userName, userSoid, fieldName, data);
				}
				catch (Exception ex)
				{
					new UpdateResult() { Changed = false, Display = ex.Message, FieldName = fieldName, Data = data, Soid = userSoid };
				}
			}
			SaveBlogPost(dbBlogPost);
			return GetBlogPost(item.Soid);
		}

		public void SerializeCollection()
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			mgr.SerializeCollection();
		}

		public void DeserializeCollection()
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			mgr.DeserializeCollection();
		}

		public void Clear()
		{
			var mgr = new ServiceLayer.Communication.BlogPostManager();
			mgr.Clear();
		}
	}
}
