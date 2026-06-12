using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace NCSF.Portal.CommonLayer.Core
{
	public static class StreamHelper
	{
		/// <summary>
		/// 
		/// </summary>
		/// <param name="stream"></param>
		/// <returns></returns>
		public static byte[] ReadToEnd(this Stream stream)
		{
			byte[] buffer = new byte[1024 * 10];
			MemoryStream output = new MemoryStream();
			for (int amountRead = stream.Read(buffer, 0, buffer.Length); amountRead > 0; amountRead = stream.Read(buffer, 0, buffer.Length))
			{
				output.Write(buffer, 0, amountRead);
			}
			return output.ToArray();
		}
	}
}
