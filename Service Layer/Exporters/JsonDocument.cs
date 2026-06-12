using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NCSF.Portal.ServiceLayer.Exporters
{
	public class JsonDocument : BaseDocument
	{
		public JsonDocument(string fileName, params string[] folderNames) : base(folderNames)
		{
			FileName = fileName;
			_extension = ".json";
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="jsonObject"></param>
		public void CreateDocument(object jsonObject)
		{
			FileInfo file = new FileInfo(FileFullName);
			string json = JsonConvert.SerializeObject(jsonObject)
				.Replace("\"Updates\":[],", "")
				.Replace("\"CreatedOn\":\"0001-01-01T00:00:00Z\",", "")
				.Replace("\"CreatedID\":null,\"CreatedBy\":null,\"CreatedAt\":null,\"LastSavedOn\":\"0001-01-01T00:00:00\",\"Modifications\":[],", "")
				.Replace("\"SqlId\":0,", "")
				.Replace("\"ModifiedBy\":null,\"ModifiedID\":null,", "")
				.Replace("\"Soid\",\"SqlId\",\"CreatedOn\",\"CreatedID\",\"CreatedBy\",\"CreatedAt\",\"LastSavedOn\",\"Modifications\"", "")
				.Replace(",\"FieldNames\":[]", "");
			using (TextWriter wtr = file.CreateText())
				wtr.Write(json);
		}
	}
}
