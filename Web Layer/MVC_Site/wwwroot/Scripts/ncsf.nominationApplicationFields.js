$(document).ready(function () {
	$(document).on('click', '.View', function () { showDetail($(this), 1, '/Nomination/ApplicationFormEdit/'); });
	$(document).on('click', '.Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '.Delete', function () { deleteRecord($(this), 'DeleteApplicationField'); });
	$("#NavNominationForm").addClass('Selected');
	$("#RightBar").hide();
});

function importFields() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportApplicationForm",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function adjustFields() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AdjustApplicationForm",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}
