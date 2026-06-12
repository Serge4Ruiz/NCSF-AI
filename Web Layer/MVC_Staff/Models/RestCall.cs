using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Web;
using RestSharp;
using System.Text.Json;
using NCSF.Portal.CommonLayer.Core.Serialization;
using NCSF.Portal.CommonLayer.Core.Utility;

namespace NCSF.Portal.WebLayer.MVC_Site.Models

{
	public class RestCall
	{
		private static string _baseServiceUrl = "";
		private static string _accessToken = "{F0290832-DAAF-48B9-9A09-9C64CD824C2E}";

		private const string CONTENT_TYPE = "application/json";

		private string _url;
		private object _body;
		private Dictionary<string, string> _parameters;

		public string JsonResponse;
		public HttpStatusCode ResponseCode;
		public string ResponseMessage;
		public string ResponseError;
		public Dictionary<string, object> Headers = new Dictionary<string, object>();
		
		static RestCall()
		{
			string baseServiceUrl = Config.Instance.GetAppSetting("API_EndPoint");
			if (baseServiceUrl != null)
				_baseServiceUrl = baseServiceUrl;
		}

		public RestCall(RestSharp.Method method, string url, /*string token,*/ object body = null, Dictionary<string, string> parameters = null)
		{
			_url = url;
			_body = body;
			_parameters = parameters;
			Log.Access.Record("RestAPI Call", _baseServiceUrl, method.ToString(), url, BodyString, ParameterString);
			var client = new RestClient(Url);
			RestRequest request = new RestRequest(method);
			request.AddHeader("Authorization", "Bearer " + _accessToken);
			request.AddHeader("Content-Type", CONTENT_TYPE);
			request.AddHeader("Accept", CONTENT_TYPE);
			//request.AddHeader("Token", token);
			request.RequestFormat = DataFormat.Json;
			if (body != null)
				request.AddJsonBody(body);
			IRestResponse response = client.Execute(request);
			Log.Access.Record(response.Content);
			JsonResponse = response.Content;
			ResponseCode = response.StatusCode;
			ResponseMessage = response.StatusDescription;
			ResponseError = response.Content;
			foreach (var header in response.Headers)
				Headers.Add(header.Name, header.Value);
			if (response.StatusCode == HttpStatusCode.ExpectationFailed)
			{
				for (int i = 0; i < response.Headers.Count; i++)
				{
					if (response.Headers[i].Name == "Message")
					{
						ResponseError = response.Headers[i].Value.ToString();
						Log.Access.Record(response.StatusCode, response.Content);
					}
				}
			}
		}

		private string BodyString
		{
			get
			{
				string bodyString = "No body";
				if (_body != null)
				{
					bodyString = JsonSerializer.Serialize(_body);
				}
				return bodyString;
			}
		}

		private string ParameterString
		{
			get
			{
				List<string> parameterStrings = new List<string>();
				if (_parameters != null)
				{
					foreach (string key in _parameters.Keys)
						parameterStrings.Add(string.Format("[{0}]=[{1}]", key, _parameters[key]));
				}
				else
				{
					parameterStrings.Add("No parameters");
				}
				return string.Join("\t", parameterStrings);
			}
		}

		private string Url
		{
			get
			{
				List<string> parameterStrings = new List<string>();
				string url = _baseServiceUrl + _url;
				if (_parameters != null && _parameters.Any())
				{
					url += "?";
					parameterStrings = new List<string>();
					foreach (string key in _parameters.Keys)
					{
						parameterStrings.Add(string.Format("{0}={1}", key, _parameters[key]));
					}
					url += string.Join("&", parameterStrings);
				}
				return url;
			}
		}
	}
}
