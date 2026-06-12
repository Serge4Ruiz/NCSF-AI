var i = 0;
var buttons = [];
var fctProgress;

$(document).ready(function () {
	buttons = $('#SerializationButtons ul ul li');
	buttons.removeClass('Success').removeClass('Failure').prop('title', '');
	$("#ZipProgressBar td").remove();
	$.each(buttons, function (index, item) {
		var button = $(item);
		var method = button.text().replace(/ /g, '');
		var category = button.closest('ul').closest('li').find('span').text();
		var collectionPath = category + method;
		$("#ZipProgressBar tr").append('<td id="Zip' + collectionPath + '"></td>');
	});
	buttons.click(function () { backupCustom($(this)); });
	$("#MnuAdmin").addClass("Selected");
	$("#AdminBackup").addClass("Selected");
})

function backupCustom(e) {
	if (e.hasClass('Inactive')) {
		return;
	}
	var collectionName = e.text().replace(/ /g, '+');
	var category = e.closest('ul').closest('li').find('span').text();
	var collectionPath = category + collectionName;
	var label = category + ' >> ' + collectionName;
	$("#ResultSuccess").text('Running: ' + label);
	$("#Log").text('Running: ' + label);
	$("#ResultError").text('');
	$("#Wait").show();
	$("#PopupModal").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Backup" + collectionPath + "ToXml",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PopupModal").hide();
		if (result.ok) {
			$("#ResultSuccess").append(' - Done').fadeIn(100).delay(10000).fadeOut(200);
			$("#Log").append(' - Done</br>')
		} else {
			$("#ResultError").text(result.message).show();
			$("#Log").append(' - failed : ' + result.message + '</br>');
		}
		$("#Wait").hide();
	});
}


function backupAll() {
	i = 0;
	$("#Wait").show();
	$("#PopupModal").show();
	$("#ZipProgressBar td").removeClass('Success').removeClass('Failure');
	$("#ZipProgressBar").show();
	buttons.addClass('Inactive');
	runBackupToXml();
}

function runBackupToXml() {
	var button = $(buttons[i]);
	var method = button.text().replace(/ /g, '');
	var category = button.closest('ul').closest('li').find('span').text();
	var collectionPath = category + method;
	var label = category + ' >> ' + button.text();
	$("#ResultSuccess").text('Running: ' + label);
	$("#Log").append('Running: ' + label);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Backup" + collectionPath + "ToXml",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#Log").append(' - done</br>');
			$("#Zip" + collectionPath).addClass("Success");
		} else {
			$("#Log").append(' - failed : ' + result.message + '</br>');
			$("#Zip" + collectionPath).addClass("Failure");
		}
		i++;
		if (i >= buttons.length) {
			$("#ZipProgressBar td").removeClass('Success').removeClass('Failure');
			buttons.removeClass('Inactive');
			archive();
			return;
		}
		runBackupToXml();
	});
}

function archive() {
	$("#Wait").show();
	$("#PopupModal").show();
	$("#ResultSuccess").text('Archiving...').show();
	$("#ResultError").text('');
	$("#ZipProgressBar").show();
	fctProgress = setInterval(showZippingProgress, 1000);
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ArchiveBackup",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PopupModal").hide();
		$("#Wait").hide();
		$("#ZipProgressBar").hide();
		if (result.ok) {
			var label = 'Archived to file: ' + result.data;
			$("#ResultSuccess").html(label + '</br>' + result.message).fadeIn(100).delay(10000).fadeOut(200);
			$("#Log").append(label + '</br>' + result.message + '</br>');
		} else {
			$("#ResultError").text(result.message).show();
		}
		clearInterval(fctProgress);
	});
}

function showZippingProgress() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/GetZippingProgress",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#ResultSuccess").text('Archiving file: ' + result.message);
			var progress = parseInt(result.data);
			var tds = $("#ZipProgressBar td");
			for (j = 0; j < progress; j++) {
				$(tds[j]).addClass('Success');
			}
		} else {
		}
	});
}

function showLog() {
	$("#Log").show();
}
