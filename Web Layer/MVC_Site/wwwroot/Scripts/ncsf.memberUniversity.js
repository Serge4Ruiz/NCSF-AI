$(document).ready(function () {
	$("#NavMembersUniversities").addClass("Selected");
});

function refreshUniversities() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshUniversities",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		document.location = document.location;
	});
}
