$(document).ready(function () {
	$("#NavMembersReports").addClass("Selected");
});

function submitReport() {
	$("#Wait").show();
	$("#BtnSubmitReport").removeClass('BtnActive');
	$("#BtnSubmitReport").unbind('click');
	$("#Result").html('<h3>Report</h3><div>...</div>');
	var filter = JSON.stringify($("#ParametersCriteria").serializeArray());
	var columns = JSON.stringify($("#ParametersColumns").serializeArray());
	var data = "{ filter: '" + filter + "', columns: '" + columns + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SubmitReport",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		$("#BtnSubmitReport").addClass('BtnActive');
		$("#BtnSubmitReport").click(function () { submitReport(); });
		$("#Result").html(result.data);
		if (result.ok) {
			document.location = "/Member/DownloadReport/" + result.fileName;
		} else {
			$("#Result").html(result.message + '<br/>' + result.data);
		}
	});
}
