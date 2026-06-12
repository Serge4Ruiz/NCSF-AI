using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using Newtonsoft.Json.Linq;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class BaseMessage
	{
		internal string _urlTemplate = "https://mandrillapp.com/api/1.0/{0}/{1}.json";
		internal string _group = "";
		internal string _method = "";
		public string key = "GongXrPnlKeZpJjJ5jQREg";
		public string template_name = "";

		internal BaseMessage()
		{
		}

		internal string url
		{
			get
			{
				return string.Format(_urlTemplate, _group, _method);
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="responseString"></param>
		/// <returns></returns>
		internal virtual string HandleResponse(string responseString)
		{
			string jsonString = "{ \"result\": " + responseString + "}";
			JObject o = JObject.Parse(jsonString);
			Console.WriteLine(o.ToString());
			return o.ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		/// <exception cref="Exception"></exception>
		public string Send()
		{
			string url = string.Format("https://mandrillapp.com/api/1.0/{0}/{1}.json", _group, _method);
			string postData = this.ToString();

			using (HttpClient client = new HttpClient())
			{
				var content = new StringContent(postData, Encoding.UTF8, "application/json");
				HttpResponseMessage response = client.PostAsync(url, content).Result;

				if (response.IsSuccessStatusCode)
				{
					string responseBody = response.Content.ReadAsStringAsync().Result;
					return HandleResponse(responseBody);
				}
				else
				{
					throw new Exception();
				}
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return ((JObject)JToken.FromObject(this)).ToString();
		}
	}
}
