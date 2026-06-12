using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.IO;
using System.Linq;
using System.Text;
using System.Reflection;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class HtmlBase
	{
		protected string _root;
		protected DirectoryInfo _dirInfo;
		protected string _fileName;
		protected string _extension;
		protected string _template;
		protected StringBuilder _sb;

		protected HtmlBase(params string[] folders)
		{
			_root = Config.Instance.GetAppSetting("PagesRoot");
			_dirInfo = new DirectoryInfo(_root);
			if (!_dirInfo.Exists)
				_dirInfo.Create();
			_dirInfo = _dirInfo.CreateSubdirectory("Documents");
			_dirInfo = _dirInfo.CreateSubdirectory("UI");
			_dirInfo = _dirInfo.CreateSubdirectory("Pages");
			foreach (string folder in folders)
			{
				_dirInfo = _dirInfo.CreateSubdirectory(folder);
			}
		}

		public string FileFullName
		{
			get
			{
				FileInfo info = new FileInfo(Path.Combine(_dirInfo.FullName, _fileName + _extension));
				return info.FullName;
			}
		}

		/// <summary>
		/// Loads the template into _template. Use the file's full name. Files are assumed to be in /Templates
		/// </summary>
		/// <param name="path"></param>
		protected void LoadTemplate(string filePath)
		{
			Assembly asm = this.GetType().Assembly;
			_template = "<div>File not found</div>";
			using (Stream stream = asm.GetManifestResourceStream("NCSF.Portal.Exporters.Templates." + filePath))
			{
				if (stream == null)
					return;
				using (StreamReader rdr = new StreamReader(stream))
					_template = rdr.ReadToEnd();
			}
		}

		/// <summary>
		/// 
		/// </summary>
		protected void BuildDocument()
		{
			if (FileFullName == null)
				return;
			Save();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public string WebPath()
		{
			string path = _dirInfo.FullName.Replace(_root, "").Replace("\\", "/");
			return path;
		}

		/// <summary>
		/// 
		/// </summary>
		public virtual void CreateDocument()
		{
		}

		/// <summary>
		/// 
		/// </summary>
		protected void Save()
		{
			using (TextWriter wtr = File.CreateText(FileFullName))
			{
				wtr.Write(_sb.ToString());
			}
			//			BlobManager.BlobClient.UploadFile("html/Courses/ListItems", new FileInfo(_fileFullName));
		}

		/// <summary>
		/// 
		/// </summary>
		protected void CopyPublic()
		{
			FileInfo copy = new FileInfo(FileFullName.Replace("Admin", "Public"));
			using (TextWriter wtr = copy.CreateText())
			{
				wtr.Write(_sb.ToString());
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="soid"></param>
		/// <param name="prefix"></param>
		/// <param name="length"></param>
		/// <returns></returns>
		internal string ShortSoid(string soid, string prefix, int length = 4)
		{
			if (soid == null)
				return "";
			if (soid.Length < length)
				return prefix + soid;
			return prefix + soid.Substring(soid.Length - length);
		}
	}
}
