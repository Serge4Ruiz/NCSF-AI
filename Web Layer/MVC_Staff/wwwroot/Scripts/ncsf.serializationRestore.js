var i = 0;
var buttons = [];
var fctProgress;

$(document).ready(function () {
	buttons = $("#SerializationButtons ul ul li");
	buttons.removeClass('Success').removeClass('Failure').prop('title', '');
	$("#ZipProgressBar td").remove();
	$.each(buttons, function (index, item) {
		var button = $(item);
		var method = button.text().replace(/ /g, '');
		var category = button.closest('ul').closest('li').find('span').text();
		var collectionPath = category + method;
		$("#ZipProgressBar tr").append('<td id="Zip' + collectionPath + '"></td>');
	});
	buttons.click(function () { restoreCustom($(this)); });
	getArchives();
	$(document).on('click', '#Files span', function () { extract($(this).text()); });
	$("#MnuAdmin").addClass("Selected");
	$('#AdminRestore').addClass('Selected');
});

function getArchives() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/GetBackupArchives",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$.each(result.data, function (index, item) {
				$("#Files").append('<li><span>' + item + '</span></li>');
			})
		}
	});
}

function restoreCustom(e) {
	if (e.hasClass('Inactive')) {
		return;
	}
	var collectionName = e.text().replace(/ /g, '');
	var category = e.closest('ul').closest('li').find('span').text();
	var collectionPath = category + collectionName;
	var label = category + ' >> ' + collectionName;
	$("#ResultSuccess").text('Running: ' + label);
	$("#Log").text('Running: ' + label);
	$("#ResultError").text('');
	$("#Wait").show();
	$("#PopupModal").show();
	if (confirm('You are about to delete all your data for [' + collectionPath + '] and load the data in the xml file.\nDo you want to proceed?')) {
		$("#PopupModal").show();
		var data = "{ clearExisting: true }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/Restore" + collectionPath + "FromXml",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#PopupModal").hide();
			if (result.ok) {
				$("#ResultSuccess").text('Done').fadeIn(100).delay(10000).fadeOut(200);
				$("#Log").append(' - Done</br>')
			} else {
				$("#ResultError").text(result.message).show();
				$("#Log").append(' - failed : ' + result.message + '</br>');
			}
		});
	}
}

function extract(e) {
	$("#Wait").show();
	$("#PopupModal").show();
	$("#ResultSuccess").text('Extracting...').show();
	$("#ResultError").text('');
	$("#ZipProgressBar").show();
	fctProgress = setInterval(showZippingProgress, 1000);
	var data = "{ fileName: '" + e + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ExtractBackup",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		clearInterval(fctProgress);
		if (result.ok) {
			var label = 'Extract from file: ' + result.data;
			$("#ResultSuccess").html(label + '</br>' + result.message);
			$("#Log").append(label + '</br>' + result.message + '</br>');
		} else {
			$("#ResultError").text(result.message).show();
			$("#Log").append(result.message + '</br>');
		}
		//$("#PopupModal").hide();
		//$("#Wait").hide();
		//$("#ZipProgressBar").hide();
		//$("#ResultSuccess").text('').hide();
		//$("#ResultError").text('').hide();
		restoreAll();
	});
	request.error(function (xhr, ajaxOptions, thrownError) {
		$("#Log").append(xhr.responseText + '</br>');
		$("#Zip" + collectionPath).addClass("Failure");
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
			$("#ResultSuccess").text('Extracting file: ' + result.message);
			var progress = parseInt(result.data);
			var tds = $("#ZipProgressBar").find('td');
			for (j = 0; j < progress; j++) {
				$(tds[j]).addClass('Success');
			}
		} else {
		}
	});
}

function restoreAll() {
	i = 0;
	$("#Wait").show();
	$("#PopupModal").show();
	$("#ZipProgressBar td").removeClass('Success').removeClass('Failure');
	$("#ZipProgressBar").show();
	buttons.addClass('Inactive');
	runRestoreFromXml();
}

function runRestoreFromXml() {
	var button = $(buttons[i]);
	var method = button.text().replace(/ /g, '');
	var category = button.closest('ul').closest('li').find('span').text();
	var collectionPath = category + method;
	var label = category + ' >> ' + button.text();
	$("#ResultSuccess").text('Restoring: ' + label).show();
	$("#Log").append('Restoring: ' + label);
	var data = "{ clearExisting: true }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Restore" + collectionPath + "FromXml",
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
			$("#ZipProgressBar").hide();
			$("#ZipProgressBar td").removeClass('Success').removeClass('Failure');
			buttons.removeClass('Inactive');
			$("#Wait").hide();
			$("#PopupModal").hide();
			$("#ResultSuccess").text('').hide();
			$("#ResultError").text('').hide();
			return;
		}
		runRestoreFromXml();
	});
	request.error(function (xhr, ajaxOptions, thrownError) {
		$("#Log").append(' - failed : ' + xhr.responseText + '</br>');
		$("#Zip" + collectionPath).addClass("Failure");
	});
}

function showLog() {
	$("#Log").show();
}
