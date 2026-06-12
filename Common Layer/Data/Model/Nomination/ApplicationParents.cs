using NCSF.Portal.CommonLayer.Core.Extensions;
using NCSF.Portal.CommonLayer.Core.Utility;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NCSF.Portal.CommonLayer.Data.Model.Nomination
{
	public partial class ApplicationParents
	{
		public string FatherAddress
		{
			get
			{
				return string.Format("{0} - {1}, {2} {3}", FatherAddrStreet, FatherAddrCity, FatherAddrState, FatherAddrZip);
			}
		}

		public string MotherAddress
		{
			get
			{
				return string.Format("{0} - {1}, {2} {3}", MotherAddrStreet, MotherAddrCity, MotherAddrState, MotherAddrZip);
			}
		}

		public void Sign(string signer, string decision)
		{
			switch (decision)
			{
				case "Agree":
					DateTime timestamp = DateTime.UtcNow.ToPST();
					switch (signer)
					{
						case "Father":
							FatherSigned = true;
							FatherSignFlag = "Yes";
							FatherSignDate = $"{timestamp:MMMM d, yyyy} at {timestamp:hh:mm tt}";
							break;
						case "Mother":
							MotherSigned = true;
							MotherSignFlag = "Yes";
							MotherSignDate = $"{timestamp:MMMM d, yyyy} at {timestamp:hh:mm tt}";
							break;
					}
					break;
				case "Disagree":
					switch (signer)
					{
						case "Father":
							FatherSigned = false;
							FatherSignFlag = "No";
							FatherSignDate = null;
							break;
						case "Mother":
							MotherSigned = false;
							MotherSignFlag = "No";
							MotherSignDate = null;
							break;
					}
					break;
			}
		}

		/// <summary>
		/// 
		/// </summary>
		/// <param name="fieldName"></param>
		/// <param name="data"></param>
		/// <returns></returns>
		internal UpdateResult Update(string fieldName, string data)
		{
			var updateResult = new UpdateResult();
			updateResult.Data = data;
			updateResult.Display = data;
			switch (fieldName)
			{
				case "ParentMaritalStatus": updateResult.Changed = ParentMaritalStatus != data; ParentMaritalStatus = data; break;
				case "FatherRelationship": updateResult.Changed = FatherRelationship != data; FatherRelationship = data; break;
				case "FatherName": updateResult.Changed = FatherName != data; FatherName = data; break;
				case "FatherBirthPlace": updateResult.Changed = FatherBirthPlace != data; FatherBirthPlace = data; break;
				case "FatherIsUS": updateResult.Changed = FatherIsUS.ToString() != data; FatherIsUS = Convert.ToBoolean(data); break;
				case "FatherAddrStreet": updateResult.Changed = FatherAddrStreet != data; FatherAddrStreet = data; break;
				case "FatherAddrCity": updateResult.Changed = FatherAddrCity != data; FatherAddrCity = data; break;
				case "FatherAddrState": updateResult.Changed = FatherAddrState != data; FatherAddrState = data; break;
				case "FatherAddrZip": updateResult.Changed = FatherAddrZip != data; FatherAddrZip = data; break;
				case "FatherPhoneNumber": updateResult.Changed = FatherPhoneNumber != data; FatherPhoneNumber = data; break;
				case "FatherProfession": updateResult.Changed = FatherProfession != data; FatherProfession = data; break;
				case "FatherAGI":
					float fatherAGI = .0f;
					if (float.TryParse(data, out fatherAGI))
					{
						updateResult.Changed = FatherAGI != fatherAGI;
						FatherAGI = fatherAGI;
					}
					else
					{
						updateResult.Changed = FatherAGI != .0f;
						FatherAGI = .0f;
					}
					updateResult.Data = fatherAGI.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "FatherSupports": updateResult.Changed = FatherSupports.ToString() != data; FatherSupports = Convert.ToBoolean(data); break;
				case "FatherSupportAmount":
					float fatherSupportAmount = .0f;
					if (float.TryParse(data, out fatherSupportAmount))
					{
						updateResult.Changed = FatherSupportAmount != fatherSupportAmount;
						FatherSupportAmount = fatherSupportAmount;
					}
					else
					{
						updateResult.Changed = FatherSupportAmount != .0f;
						FatherSupportAmount = .0f;
					}
					updateResult.Data = FatherSupportAmount.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MotherRelationship": updateResult.Changed = MotherRelationship != data; MotherRelationship = data; break;
				case "MotherName": updateResult.Changed = MotherName != data; MotherName = data; break;
				case "MotherBirthPlace": updateResult.Changed = MotherBirthPlace != data; MotherBirthPlace = data; break;
				case "MotherIsUS": updateResult.Changed = MotherIsUS.ToString() != data; MotherIsUS = Convert.ToBoolean(data); break;
				case "MotherAddrStreet": updateResult.Changed = MotherAddrStreet != data; MotherAddrStreet = data; break;
				case "MotherAddrCity": updateResult.Changed = MotherAddrCity != data; MotherAddrCity = data; break;
				case "MotherAddrState": updateResult.Changed = MotherAddrState != data; MotherAddrState = data; break;
				case "MotherAddrZip": updateResult.Changed = MotherAddrZip != data; MotherAddrZip = data; break;
				case "MotherPhoneNumber": updateResult.Changed = MotherPhoneNumber != data; MotherPhoneNumber = data; break;
				case "MotherProfession": updateResult.Changed = MotherProfession != data; MotherProfession = data; break;
				case "MotherAGI":
					float motherAGI = .0f;
					if (float.TryParse(data, out motherAGI))
					{
						updateResult.Changed = MotherAGI != motherAGI;
						MotherAGI = motherAGI;
					}
					else
					{
						updateResult.Changed = MotherAGI != .0f;
						MotherAGI = .0f;
					}
					updateResult.Data = MotherAGI.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MotherSupports": updateResult.Changed = MotherSupports.ToString() != data; MotherSupports = Convert.ToBoolean(data); break;
				case "MotherSupportAmount":
					float motherSupportAmount = .0f;
					if (float.TryParse(data, out motherSupportAmount))
					{
						updateResult.Changed = MotherSupportAmount != motherSupportAmount;
						MotherSupportAmount = motherSupportAmount;
					}
					else
					{
						updateResult.Changed = MotherSupportAmount != .0f;
						MotherSupportAmount = .0f;
					}
					updateResult.Data = MotherSupportAmount.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "JointAGI":
					float jointAGI = .0f;
					if (float.TryParse(data, out jointAGI))
					{
						updateResult.Changed = JointAGI != jointAGI;
						JointAGI = jointAGI;
					}
					else
					{
						updateResult.Changed = JointAGI != .0f;
						JointAGI = .0f;
					}
					updateResult.Data = JointAGI.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncWelfare":
					float moIncWelfare = .0f;
					if (float.TryParse(data, out moIncWelfare))
					{
						updateResult.Changed = MoIncWelfare != moIncWelfare;
						MoIncWelfare = moIncWelfare;
					}
					else
					{
						updateResult.Changed = MoIncWelfare != .0f;
						MoIncWelfare = .0f;
					}
					updateResult.Data = MoIncWelfare.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncAFDC":
					float moIncAFDC = .0f;
					if (float.TryParse(data, out moIncAFDC))
					{
						updateResult.Changed = MoIncAFDC != moIncAFDC;
						MoIncAFDC = moIncAFDC;
					}
					else
					{
						updateResult.Changed = MoIncAFDC != .0f;
						MoIncAFDC = .0f;
					}
					updateResult.Data = MoIncAFDC.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncPension":
					float moIncPension = .0f;
					if (float.TryParse(data, out moIncPension))
					{
						updateResult.Changed = MoIncPension != moIncPension;
						MoIncPension = moIncPension;
					}
					else
					{
						updateResult.Changed = MoIncPension != .0f;
						MoIncPension = .0f;
					}
					updateResult.Data = MoIncPension.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncInvestments":
					float moIncInvestments = .0f;
					if (float.TryParse(data, out moIncInvestments))
					{
						updateResult.Changed = MoIncInvestments != moIncInvestments;
						MoIncInvestments = moIncInvestments;
					}
					else
					{
						updateResult.Changed = MoIncInvestments != .0f;
						MoIncInvestments = .0f;
					}
					updateResult.Data = MoIncInvestments.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncWorkerComp":
					float moIncWorkerComp = .0f;
					if (float.TryParse(data, out moIncWorkerComp))
					{
						updateResult.Changed = MoIncWorkerComp != moIncWorkerComp;
						MoIncWorkerComp = moIncWorkerComp;
					}
					else
					{
						updateResult.Changed = MoIncWorkerComp != .0f;
						MoIncWorkerComp = .0f;
					}
					updateResult.Data = MoIncWorkerComp.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncChildSupport":
					float moIncChildSupport = .0f;
					if (float.TryParse(data, out moIncChildSupport))
					{
						updateResult.Changed = MoIncChildSupport != moIncChildSupport;
						MoIncChildSupport = moIncChildSupport;
					}
					else
					{
						updateResult.Changed = MoIncChildSupport != .0f;
						MoIncChildSupport = .0f;
					}
					updateResult.Data = MoIncChildSupport.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoIncOther":
					float moIncOther = .0f;
					if (float.TryParse(data, out moIncOther))
					{
						updateResult.Changed = MoIncOther != moIncOther;
						MoIncOther = moIncOther;
					}
					else
					{
						updateResult.Changed = MoIncOther != .0f;
						MoIncOther = .0f;
					}
					updateResult.Data = MoIncOther.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "MoInOtherDetail": updateResult.Changed = MoInOtherDetail != data; MoInOtherDetail = data; break;
				case "HomeStatus": updateResult.Changed = HomeStatus != data; HomeStatus = data; break;
				case "RentOrOwn": updateResult.Changed = RentOrOwn != data; RentOrOwn = data; break;
				case "HomeValue":
					float homeValue = .0f;
					if (float.TryParse(data, out homeValue))
					{
						updateResult.Changed = HomeValue != homeValue;
						HomeValue = homeValue;
					}
					else
					{
						updateResult.Changed = HomeValue != .0f;
						HomeValue = .0f;
					}
					updateResult.Data = HomeValue.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "Mortgage":
					float mortgage = .0f;
					if (float.TryParse(data, out mortgage))
					{
						updateResult.Changed = Mortgage != mortgage;
						Mortgage = mortgage;
					}
					else
					{
						updateResult.Changed = Mortgage != .0f;
						Mortgage = .0f;
					}
					updateResult.Data = Mortgage.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "YearlyContribution":
					float yearlyContribution = .0f;
					if (float.TryParse(data, out yearlyContribution))
					{
						updateResult.Changed = YearlyContribution != yearlyContribution;
						YearlyContribution = yearlyContribution;
					}
					else
					{
						updateResult.Changed = YearlyContribution != .0f;
						YearlyContribution = .0f;
					}
					updateResult.Data = YearlyContribution.ToString("0.00");
					updateResult.Display = updateResult.Data;
					break;
				case "NeedComment": updateResult.Changed = NeedComment != data; NeedComment = data; break;
				case "FatherSignedName": updateResult.Changed = FatherSignedName != data; FatherSignedName = data; break;
				case "FatherSigned": updateResult.Changed = FatherSigned.ToString() != data; FatherSigned = Convert.ToBoolean(data); break;
				case "FatherDate":
					DateTime fatherDate = new DateTime();
					if (DateTime.TryParse(data, out fatherDate))
					{
						if (FatherDate.HasValue)
							updateResult.Changed = FatherDate.Value.Date != fatherDate;
						else
							updateResult.Changed = true;
						FatherDate = fatherDate;
						updateResult.Display = data;
					}
					else
					{
						if (FatherDate.HasValue)
							updateResult.Changed = true;
						FatherDate = null;
						updateResult.Display = "";
					}
					break;
				case "MotherSigned": updateResult.Changed = MotherSigned.ToString() != data; MotherSigned = Convert.ToBoolean(data); break;
				case "MotherSignedName": updateResult.Changed = MotherSignedName != data; MotherSignedName = data; break;
				case "MotherDate":
					DateTime motherDate = new DateTime();
					if (DateTime.TryParse(data, out motherDate))
					{
						if (MotherDate.HasValue)
							updateResult.Changed = MotherDate.Value.Date != motherDate;
						else
							updateResult.Changed = true;
						MotherDate = motherDate;
						updateResult.Display = data;
					}
					else
					{
						if (MotherDate.HasValue)
							updateResult.Changed = true;
						MotherDate = null;
						updateResult.Display = "";
					}
					break;
			}
			return updateResult;
		}
	}
}
