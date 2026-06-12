$(document).ready(function () {
	$("#RightBar").hide();
	$(document).on('click', '#List .View', function () { showDetail($(this), 3, '/Nomination/ApplicationSummary/'); });
	$(document).on('click', '#List .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#List .Edit', function () { accessApplication($(this).closest('tr').prop('id').replace('tr-', '')); });
	$(document).on('click', '#List .Delete', function () { deleteRecord($(this), 'DeleteApplication'); });
	$(document).on('click', '#List .Flag', function () { toggleFlag($(this)); });
	$("#NavNominationApplications").addClass("Selected");
});

function toggleFlag(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var flag = e.attr('flag');
	var data = "{ applicationSoid: '" + soid + "', flag: '" + flag + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ToggleApplicationFlag",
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

function accessApplication(applicationSoid) {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutApplicant",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.open('/Application?soid=' + applicationSoid, 'Application');
	});
}

function importApplications(e) {
	$("#Buttons").hide();
	var data = "{ fileWebName: '" + e + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportApplications",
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

function deleteAllApplications() {
	if (confirm('Are you sure that you want to delete all the Applications?')) {
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteAllApplications",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			window.location = window.location;
		});
	}
}
