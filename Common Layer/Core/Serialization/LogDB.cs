using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.IO;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Core.Serialization
{
	public class LogDB
	{
		private static FileInfo _file;
		public static LogDB Access;

		static LogDB()
		{
			string root = Config.Instance.GetAppSetting("LogRoot");
			_file = new FileInfo(Path.Combine(root, "DBLog.txt"));
			Access = new LogDB();
		}

		private LogDB()
		{
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="info"></param>
		public void Record(params object[] info)
		{
			if (!_file.Exists)
			{
				if (!_file.Directory.Exists)
					_file.Directory.Create();
				lock (_file)
				{
					using (StreamWriter sw = _file.AppendText())
					{
						sw.WriteLine("DB Log - {0:MM/dd/yyyy HH:mm:ss} ", DateTime.UtcNow);
					}
				}
			}

			lock (_file)
			{
				using (StreamWriter sw = _file.AppendText())
				{
					sw.Write(DateTime.UtcNow.ToString("MM/dd/yyyy HH:mm:ss") + "\t");
					for (int i = 0; i < info.Count(); i++)
					{
						object data = info[i];
						if (data == null)
							sw.Write("ø");
						else
						{
							if (data is DateTime)
								sw.Write(string.Format("{0:MM/dd/yyyy HH:mm:ss}", data));
							else if (data is DateTime?)
								sw.Write(string.Format("{0:MM/dd/yyyy HH:mm:ss}", ((DateTime?)data).Value));
							else if (data is bool)
								sw.Write(data.ToString().ToUpper());
							else if (data is List<string>)
								sw.Write(string.Join("|", data));
							else
								sw.Write(data.ToString());
						}
						sw.Write("\t");
					}
					sw.WriteLine();
				}
			}
		}
	}
}
