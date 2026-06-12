using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.ServiceLayer.Serialization
{
	public abstract class XmlCollection
	{
		DirectoryInfo _root;
		string _fileName = "Collection";

		/// <summary>
		/// 
		/// </summary>
		/// <param name="spaceName"></param>
		/// <param name="collectionName"></param>
		/// <exception cref="Exception"></exception>
		protected XmlCollection(string spaceName, string collectionName)
		{
			string rootPath = Config.Instance.GetAppSetting("DocRoot");
			if (rootPath == null)
				throw new Exception("The [DocRoot] property has not been setup in the config file.");
			_root = new DirectoryInfo(rootPath);
			_root = _root.CreateSubdirectory("Serialization").CreateSubdirectory(spaceName).CreateSubdirectory(collectionName);
		}

		public DirectoryInfo Folder
		{
			get { return _root; }
		}

		public string FileName
		{
			set { _fileName = value; }
			get { return _fileName; }
		}

		public string FileFullName
		{
			get
			{
				FileInfo info = new FileInfo(Path.Combine(_root.FullName, _fileName + ".xml"));
				return info.FullName;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		public abstract void SerializeCollection();

		/// <summary>
		/// 
		/// </summary>
		public abstract void SerializeRecords();

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		public abstract void SerializeRecord(string soid);

		/// <summary>
		/// 
		/// </summary>
		/// <param name="clearExisting"></param>
		public abstract void DeserializeCollection(bool clearExisting);

		/// <summary>
		/// 
		/// </summary>
		public abstract void DeserializeRecords();

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fileName"></param>
		public abstract void DeserializeRecord(string fileName);
	}
}
