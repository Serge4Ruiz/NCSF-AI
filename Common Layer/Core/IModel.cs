namespace NCSF.Portal.CommonLayer.Core
{
	public interface IModel
	{
		object GetValue(string fieldName);
		string ToCardString();
		string ToRowString();
	}
}
