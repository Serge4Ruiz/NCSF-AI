$(document).ready(function () {
	$("#RightBar").hide();
	$(document).on('click', '#List .View', function () { showDetail($(this), 2, '/Nomination/NominationSummary/'); });
	$(document).on('click', '#List .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#List .Edit', function () { accessNomination($(this).closest('tr').attr('schoolId')); });
	$(document).on('click', '#List .Delete', function () { deleteRecord($(this), 'DeleteNomination'); });
	$(document).on('click', '#List .Flag', function () { toggleFlag($(this)); });
	$(document).on('click', '.ImportFile', function () { importNominations($(this)); });
	$("#NavNominationNominations").addClass("Selected");
});

function toggleFlag(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var flag = e.attr('flag');
	var data = "{ nominationSoid: '" + soid + "', flag: '" + flag + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ToggleNomineeFlag",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			var className = 'Has' + flag;
			if (e.hasClass(className)) {
				e.removeClass(className);
			} else {
				e.addClass(className);
			}
		}
	});
}

function accessNomination(schoolSoid) {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutSchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.open('/School?soid=' + schoolSoid, 'Nomination');
	});
}

function importNominations(e) {
	$("#Buttons").hide();
	var data = "{ fileWebName: '" + e + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportNominations",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = window.location;
		} else {
			$("#ErrorMessage").text(result.message);
		}
	});
}

function deleteAllNominations() {
	if (confirm('Are you sure that you want to delete all the Nominations?')) {
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteAllNominations",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			window.location = window.location;
		});
	}
}

function docsSentOn() {
	var docsSentOn = $("#DocsSentOn").val();
	var data = "{ docsSentOn: '" + docsSentOn + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetDocsSentOn",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function createMasonicNomination() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateMasonicNomination",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = "/Nomination/Nomination/" + result.data + "?v=e";
	});
}
