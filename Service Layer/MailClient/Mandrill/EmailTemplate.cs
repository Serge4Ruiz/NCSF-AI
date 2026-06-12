using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NCSF.Portal.ServiceLayer.MailService.Mandrill
{
	public class EmailTemplate : BaseMessage
	{
		public string template_name;
		public List<TemplateContent> template_content = new List<TemplateContent>();
		public Message message = new Message();
		public bool async = true;
		private string _emailSentSoid;

		public EmailTemplate()
		{
			_group = "messages";
			_method = "send-template";
			var mgrEmailsSent = new DataAccessLayer.Communication.EmailSentManager();
			var emailSent = new CommonLayer.Data.Model.Communication.EmailSent();
			emailSent.From = "NCSF";
			_emailSentSoid = mgrEmailsSent.SaveEmailSent(emailSent, null, null);
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="name"></param>
		/// <param name="content"></param>
		internal void AddTemplateContent(string name, string content)
		{
			template_content.Add(new TemplateContent() { name = name, content = content });
		}

		//public string Resend(string emailSentSoid)
		//{
		//	_emailSentSoid = emailSentSoid;
		//	var mgrEmailsSent = new DataAccessLayer.Communication.EmailSentManager();
		//	var emailSent = mgrEmailsSent.GetEmailSent(emailSentSoid);
		//	var request = (HttpWebRequest)WebRequest.Create("https://mandrillapp.com/api/1.0/messages/send-template.json");
		//	string postData = emailSent.Body;
		//	var data = Encoding.ASCII.GetBytes(postData);
		//	request.Method = "POST";
		//	request.ContentType = "application/x-www-form-urlencoded";
		//	request.ContentLength = data.Length;
		//	using (var stream = request.GetRequestStream())
		//	{
		//		stream.Write(data, 0, data.Length);
		//	}
		//	var response = (HttpWebResponse)request.GetResponse();
		//	var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
		//	return HandleResponse(responseString);
		//}

		/// <summary>
		/// 
		/// </summary>
		/// <returns></returns>
		public override string ToString()
		{
			return ((JObject)JToken.FromObject(this)).ToString();
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="responseString"></param>
		/// <returns></returns>
		internal override string HandleResponse(string responseString)
		{
			base.HandleResponse(responseString);
			string json = responseString.Trim('[').Trim(']');
			var emailResponse = JsonConvert.DeserializeObject<EmailResponse>(json);
			var mgrEmailSent = new DataAccessLayer.Communication.EmailSentManager();
			var emailSent = mgrEmailSent.GetEmailSent(_emailSentSoid);
			emailSent.To = emailResponse.email;
			emailSent.Subject = template_name.Replace("NCSF ", "");
			emailSent.Body = this.ToString();
			emailSent.Sent = emailResponse.status == "sent";
			emailSent.SentOn = DateTime.UtcNow;
			emailSent.Receipt = emailResponse._id;
			return mgrEmailSent.SaveEmailSent(emailSent, null, null);
		}

		#region Classes
		public class TemplateContent
		{
			public string name;
			public string content;

			/// <summary>
			/// 
			/// </summary>
			/// <returns></returns>
			public override string ToString()
			{
				return ((JObject)JToken.FromObject(this)).ToString();
			}
		}

		public class Message
		{
			public string subject;
			public List<Recipient> to = new List<Recipient>();
			public bool important;
			public bool track_opens = true;
			public bool track_clicks = true;
			public bool inline_css;
			public bool merge = true;

			/// <summary>
			/// 
			/// </summary>
			/// <param name="email"></param>
			/// <param name="name"></param>
			public void AddRecipient(string email, string name)
			{
				to.Add(new Recipient() { email = email, name = name });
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

		public class Recipient
		{
			public string email;
			public string name;
			public string type = "to";

			/// <summary>
			/// 
			/// </summary>
			/// <returns></returns>
			public override string ToString()
			{
				return ((JObject)JToken.FromObject(this)).ToString();
			}
		}

		public class EmailResponse
		{
			public string email;
			public string status;
			public string reject_reason;
			public string _id;
		}
		#endregion
	}
}
