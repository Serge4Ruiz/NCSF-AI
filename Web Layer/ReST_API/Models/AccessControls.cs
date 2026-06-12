using System;
using System.Collections.Generic;
using NCSF.Portal.CommonLayer.Core.Utility;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Text.Json;
using NCSF.Portal.CommonLayer.Core.Serialization;

namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class AccessControl
	{
		public string UserSoid { get; private set; }
		public string UserName { get; private set; }
		public string IP { get; private set; }

		/// <summary>
		/// 
		/// </summary>
		/// <param name="request"></param>
		/// <param name="parameters"></param>
		/// <exception cref="Exception"></exception>
		public AccessControl(System.Net.Http.HttpRequestMessage request, params object[] parameters)
		{
			StackTrace stackTrace = new StackTrace();
			var callingClass = stackTrace.GetFrame(1).GetMethod().DeclaringType.Name;
			var callingMethod = stackTrace.GetFrame(1).GetMethod().Name;

			if (request.Headers.Contains("UserSoid"))
				UserSoid = request.Headers.GetValues("UserSoid").First();
			if (request.Headers.Contains("UserName"))
				UserName = request.Headers.GetValues("UserName").First();
			//IP = "::1";
			//if (request.Properties.ContainsKey("MS_CorsRequestContextKey"))
			//{
			//	var corsRequestContext = (System.Web.Cors.CorsRequestContext)request.Properties["MS_CorsRequestContextKey"];
			//	IP = corsRequestContext.Origin;
			//}
			string accessToken = null;
			if (request.Headers.Contains("Token"))
				accessToken = request.Headers.GetValues("Token").First();

			Log.Access.Record(request.Method, IP, accessToken, request.RequestUri.AbsolutePath, callingClass, callingMethod, UserName, UserSoid);
			if (parameters != null)
			{
				foreach (var parameter in parameters)
				{
					Log.Access.Record(JsonSerializer.Serialize(parameter));
				}
			}
			string authorizedIPs = Config.Instance.GetAppSetting("IPs");
			if (authorizedIPs.Split(',').Contains(IP))
				return;
			if (accessToken == null)
				throw new Exception("Missing Token");
			switch (accessToken)
			{
				case "{F0290832-DAAF-48B9-9A09-9C64CD824C2E}":
					return;
			}
			throw new Exception("Unauthorized");
		}
	}
}
