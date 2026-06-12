using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.IO
{
	public class FileManager
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="folder"></param>
		/// <param name="fileName"></param>
		/// <param name="content"></param>
		public void SetContent(string folder, string fileName, string content)
		{
			FileInfo info = new FileInfo(Path.Combine(folder, fileName));
			if (!info.Directory.Exists)
				info.Directory.Create();
			using (TextWriter wtr = info.CreateText())
			{
				wtr.Write(content);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="folder"></param>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public string GetContent(string folder, string fileName)
		{
			FileInfo info = new FileInfo(Path.Combine(folder, fileName));
			if (!info.Directory.Exists)
				info.Directory.Create();
			if (!info.Exists)
				return string.Empty;
			string content = null;
			using (TextReader rdr = info.OpenText())
			{
				content = rdr.ReadToEnd();
			}
			return content;
		}
	}
}
