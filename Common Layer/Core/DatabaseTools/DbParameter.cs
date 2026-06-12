namespace NCSF.Portal.CommonLayer.Core.DatabaseTools
{
	/// <summary>
	/// Data class to hold stored procedure parameter information.
	/// </summary>
	public class DbParameter
	{
		public string Name { set; get; }
		public string SqlDataTypeAndSize { set; get; }
		public bool IsOutput { set; get; }
		public string DefaultValue { set; get; }
	}
}