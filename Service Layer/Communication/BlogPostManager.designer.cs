using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Text;
using System.Xml.Serialization;
using NCSF.Portal.CommonLayer.Data.Model.Communication;

namespace NCSF.Portal.ServiceLayer.Communication
{
	public partial class BlogPostManager
	{
		string _soid;
		string _fieldName;
		string _data;

		public IEnumerable<BlogPost> GetBlogPostList()
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.GetBlogPostList();
		}

		public long GetDocumentCount()
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.GetDocumentCount();
		}

		public IEnumerable<BlogPost> GetBlogPostList(int pageSize, int pageNumber)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.GetBlogPostList(pageSize, pageNumber);
		}

		public IEnumerable<CommonLayer.Data.API.Communication.BlogPost> Search(CommonLayer.Data.Filter.Communication.BlogPost filter)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.Search(filter);
		}

		public BlogPost GetBlogPost(string soid)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.GetBlogPost(soid);
		}

		public string SaveBlogPost(BlogPost blogPost, string userSoid = null, string userName = null)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			return mgr.SaveBlogPost(blogPost, userSoid, userName);
		}

		public void DeleteBlogPost(string soid)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			mgr.DeleteBlogPost(soid);
		}

		public CommonLayer.Core.Utility.UpdateResult Update(string userName, string userSoid, string soid, string fieldName, string data)
		{
			_soid = soid;
			_fieldName = fieldName;
			_data = data;
			var blogPost = GetBlogPost(soid);
			if (blogPost == null)
				throw new Exception("Object not found for Soid [" + soid + "] in BlogPost");
			var update = blogPost.Update(userName, userSoid, fieldName, data);
			SaveBlogPost(blogPost);
			SecondaryUpdates();
			return update;
		}

		partial void SecondaryUpdates();

		public void SerializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_BlogPost.xml");
			var collection = new Collection();
			foreach (var record in GetBlogPostList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(fileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}


		public void DeserializeCollection()
		{
			DirectoryInfo dirDocs = new DirectoryInfo(Config.Instance.GetAppSetting("DocRoot"));
			DirectoryInfo dirSerialization = dirDocs.CreateSubdirectory("Serialization");
			string fileFullName = Path.Combine(dirSerialization.FullName, "Collection_Communication_BlogPost.xml");
			if (!File.Exists(fileFullName))
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(fileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			Clear();
			foreach (var record in collection.Records)
				SaveBlogPost(record);
			reader.Close();
		}

		public void Clear()
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			mgr.Clear();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<BlogPost> Records = new List<BlogPost>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
