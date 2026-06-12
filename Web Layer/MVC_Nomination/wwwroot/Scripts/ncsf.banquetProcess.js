$(document).ready(function () {
	$(document).on('click', '.View', function () { showDetail($(this), 2, '/Banquet/Area/'); });
	$(document).on('click', '.Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '.Delete', function () { deleteRecord($(this), 'DeleteBanquetArea'); });
});

function resetProcesses() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ResetBanquetProcesses",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function relink() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RelinkMembersToBanquets",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		if (result.ok) {
			$("#RelinkMessage").text(result.data);
		}
	});
}

function exportDB2XML() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ExportBanquetDataToXml",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
	});
}

function importXML2DB() {
	if (confirm('Importing will remove all existing data! Do you want to proceed?')) {
		$("#Wait").show();
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/ImportBanquetDataFromXml",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			document.location = document.location;
		});
	}
}
