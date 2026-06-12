namespace NCSF.Portal.WebLayer.ReST_API.Models
{
	public class ExceptionReporter
	{
		public static void Report(Exception ex, params string[] parameters)
		{
			try
			{
				//var mgrMailClient = new ServiceLayer.MailClient.EmailManager();
				//mgrMailClient.SendError(ex.Source, ex, parameters);
			}
			catch { }
		}
	}
}
