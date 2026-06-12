$(document).ready(function () {
	$("#NavMembersYearChange").addClass('Selected');
});

function progress() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AdvanceCollegeYear",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		document.location = document.location;
	});
}
