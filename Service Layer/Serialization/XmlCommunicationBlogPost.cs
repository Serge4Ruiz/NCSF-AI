using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public class XmlCommunicationBlogPost : XmlCollection
	{
		public XmlCommunicationBlogPost()
			: base("Communication", "BlogPost")
		{
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeCollection()
		{
			FileName = "Collection";
			var collection = new Collection();
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			foreach (var record in mgr.GetBlogPostList())
				collection.Records.Add(record);
			XmlSerializer xml = new XmlSerializer(typeof(Collection));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, collection);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void SerializeRecords()
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			foreach (var record in mgr.GetBlogPostList())
			{
				FileName = "BlogPost-" + record.Soid;
				XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.BlogPost));
				TextWriter wtr = new StreamWriter(FileFullName);
				xml.Serialize(wtr, record);
				wtr.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <exception cref="Exception"></exception>
		public override void SerializeRecord(string soid)
		{
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			var record = mgr.GetBlogPost(soid);
			if (record.Soid == null)
				throw new Exception("Record not found: " + soid);
			FileName = "BlogPost-" + record.Soid;
			XmlSerializer xml = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.BlogPost));
			TextWriter wtr = new StreamWriter(FileFullName);
			xml.Serialize(wtr, record);
			wtr.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public override void DeserializeCollection(bool clearExisting)
		{
			FileName = "Collection";
			var file = new FileInfo(FileFullName);
			if (!file.Exists)
				return;
			XmlSerializer serializer = new XmlSerializer(typeof(Collection));
			StreamReader reader = new StreamReader(FileFullName);
			var collection = (Collection)serializer.Deserialize(reader);
			var mgr = new DataAccessLayer.Communication.BlogPostManager();
			if (clearExisting)
				mgr.Clear();
			foreach (var record in collection.Records)
				mgr.SaveBlogPost(record, null, null);
			reader.Close();
		}

		/// <summary>
		/// 
		/// </summary>
		public override void DeserializeRecords()
		{
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.BlogPost));
			foreach (var file in Folder.GetFiles("BlogPost-*.xml"))
			{
				StreamReader reader = new StreamReader(file.FullName);
				var communicationBlogPost = (CommonLayer.Data.Model.Communication.BlogPost)serializer.Deserialize(reader);
				var mgr = new DataAccessLayer.Communication.BlogPostManager();
				mgr.SaveBlogPost(communicationBlogPost, null, null);
				reader.Close();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		public override void DeserializeRecord(string fileName)
		{
			FileName = fileName;
			XmlSerializer serializer = new XmlSerializer(typeof(CommonLayer.Data.Model.Communication.BlogPost));
			StreamReader reader = new StreamReader(FileFullName);
			var communicationBlogPost = (CommonLayer.Data.Model.Communication.BlogPost)serializer.Deserialize(reader);
			var mgrBlogPost = new DataAccessLayer.Communication.BlogPostManager();
			mgrBlogPost.SaveBlogPost(communicationBlogPost, null, null);
			reader.Close();
		}

		public class Collection
		{
			public DateTime TimeStamp;
			public List<CommonLayer.Data.Model.Communication.BlogPost> Records = new List<CommonLayer.Data.Model.Communication.BlogPost>();

			public Collection()
			{
				TimeStamp = DateTime.UtcNow;
			}
		}
	}
}
