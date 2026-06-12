$(document).ready(function () {
	$("#NavNomination").addClass("Selected");
});

function editProcess() {
	window.location = "/Nomination/Process";
}

function createApplications() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateApplications",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function rank() {
	$("#RankWait").html(wait);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RankApplicants",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#RankWait").html('');
	});
}

function downloadSelectionPackage() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/DownloadSelectionPackage",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = result.data;
	});
}

function downloadNotifications() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/DownloadNotifications",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = result.data;
	});
}

function createCandidates() {
	$("#CreateWait").html(wait);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateCandidates",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#CreateWait").html('');
		window.location = window.location;
	});
}

function resetCandidates() {
	$("#CreateWait").html(wait);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ResetCandidates",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#CreateWait").html('');
		window.location = window.location;
	});
}

function refreshStatuses() {
	$("#CreateWait").html(wait);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshStatuses",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#CreateWait").html('');
		window.location = window.location;
	});
}

var createSchedule = function () {
	if (confirm('This will reset the schedule? Do you want to proceed?')) {
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/CreateSchedule",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#CreateWait").html('');
		});
	}
}

var resetSchedule = function () {
	if (confirm('This will clear the schedule? Do you want to proceed?')) {
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/ResetSchedule",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#CreateWait").html('');
		});
	}
}

var resynch = function () {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Resynch",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#CreateWait").html('');
	});
}

function createMembers() {
	$("#CreateWait").html(wait);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateMembers",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#CreateWait").html('');
	});
}

function customPostProcessing(result) {
	switch (result.FieldName) {
		case 'MPG':
		case 'FuelPrice':
			var soid = result.Soid;
			var mpg = parseFloat($("#MPG-" + soid).val());
			var fuelPrice = parseFloat($("#FuelPrice-" + soid).val());
			if (mpg == 0) {
				$("#PricePerMile").text('$ / mile : 0.00');
			} else {
				$("#PricePerMile").text('$ / mile : ' + (fuelPrice / mpg).toFixed(3));
			}
			break;
	}
}
