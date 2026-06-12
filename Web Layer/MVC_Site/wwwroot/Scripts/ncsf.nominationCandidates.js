$(document).ready(function () {
	$(document).on('click', '#List .View', function () { showDetail($(this), 2, '/Nomination/NomineeSummary/'); });
	$(document).on('click', '#List .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#List .Edit', function () { editRecord($(this), '/Nomination/Application/'); });
	$(document).on('click', '#List .Delete', function () { deleteRecord($(this), 'DeleteNominee'); });
	$(document).on('click', '#List .Flag', function () { toggleFlag($(this)); });
	$("#NavNominationCandidates").addClass("Selected");
});

function toggleFlag(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var flag = e.attr('flag');
	var data = "{ nomineeSoid: '" + soid + "', flag: '" + flag + "' }";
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

function importApplications(e) {
	$("#Buttons").hide();
	var data = "{ fileWebName: '" + e + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportCandidates",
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

var compute = function () {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AdjustTravelCost",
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

var downloadInterview = function () {
	window.location = "/Nomination/DownloadCandidatesInterview";
}

var downloadMailMerge = function () {
	window.location = "/Nomination/DownloadCandidatesMailMerge";
}

var downloadCandidates = function () {
	window.location = "/Nomination/DownloadCandidates";
}

var downloadMeals = function () {
	window.location = "/Nomination/DownloadMeals";
}

var downloadCosts = function () {
	window.location = "/Nomination/DownloadCosts";
}

var downloadGroups = function () {
	window.location = "/Nomination/DownloadGroups";
}

var downloadInterviewSheets = function () {
	window.location = "/Nomination/DownloadInterviewSheets";
}

var downloadInterviewTeams = function () {
	window.location = "/Nomination/DownloadInterviewTeams";
}

var downloadInterviewCheckIn = function () {
	window.location = "/Nomination/DownloadInterviewCheckIn";
}
