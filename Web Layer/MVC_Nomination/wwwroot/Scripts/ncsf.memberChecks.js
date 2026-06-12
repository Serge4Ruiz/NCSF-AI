$(document).ready(function () {
	showBatches();
	$(document).on('click', '#Batches .Link', function () { showChecks($(this)); });
	$(document).on('click', '#Batch .Link', function () { showCheck($(this)); });
	$(document).on('click', '#Batches .Delete', function () { deleteBatch($(this)); });
	$(document).on('click', '#Batch .Delete', function () { deleteCheck($(this)); });
	$(document).on('click', '#Batch .Edit', function () { editCheck($(this)); });
	$(document).on('click', '#Batch .Close', function () { closeCheck($(this)); });
	$(document).on('click', '.ChecksFile .FileName', function () { sampleCheckFile($(this)); });
	$(document).on('click', '.ChecksFile .Delete', function () { deleteCheckFile($(this)); });
	$("#NavMembersChecks").addClass('Selected');
});

function showBatches() {
	$("#Batches").load('/Member/CheckBatches');
}

function showChecks(e) {
	var date = e.text().replace('/', '-').replace('/', '-');
	$("#BatchChecks").html('<img src="/Content/Icons/ajax-loader.gif" /> loading...');
	$("#Batch").show();
	$("#BatchChecks").load('/Member/ChecksForDate/' + date);
}

function showCheck(e) {
	var soid = e.closest('tr').prop('id');
	$("#CheckDetail").load('/Member/Check/' + soid);
	$("#Check").show();
}

function getCurrentStudents() {
	window.location = '/Member/DownloadStudents';
}

function importChecks(fileName) {
	$('#ImportMessage').html('<img src="/Content/icons/ajax-loader.gif" /> importing...');
	var fileName = $('#ImportFileName').text();
	var data = "{ fileName: '" + fileName + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportChecks",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = window.location;
		} else {
			$('#ImportMessage').text("ERROR: " + result.message);
		}
	});
}

function addCheck() {
	$('#NewCheck').show();
}

function createCheck() {
	var studentSoid = $("#StudentSoid").val();
	var checkDate = $("#CheckDate").val();
	var checkAmount = $("#CheckAmount").val();
	var checkNumber = $("#CheckNumber").val();
	var data = "{ studentSoid: '" + studentSoid + "', checkDate: '" + checkDate + "', checkAmount: " + checkAmount + ", checkNumber: '" + checkNumber + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateCheck",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = window.location;
		} else {
			alert(result.message);
		}
	});
}

function fixChecks() {
	var data = "{ }";
	$("#Wait").show();
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/FixChecks",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = window.location;
		} else {
			alert(result.message);
		}
	});
}

function refreshChecks() {
	var data = "{ }";
	$("#Wait").show();
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshChecks",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = window.location;
		} else {
			alert(result.message);
		}
	});
}

function deleteBatch(e) {
}

function deleteCheck(e) {
	var checkSoid = e.closest('tr').prop('id').replace('tr-', '');
	var data = "{ checkSoid: '" + checkSoid + "' }";
	$("#Wait").show();
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RemoveCheck",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			e.closest('tr').remove();
			$("#Wait").hide();
		} else {
			alert(result.message);
		}
	});
}

function editCheck(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', 4));
	$("#tdDetails-" + soid).load('/Member/Check/' + soid);
	e.text('close');
	e.removeClass('Edit').addClass('Close');
}

function closeCheck(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	$("#trDetails-" + soid).remove();
	e.text('edit');
	e.removeClass('Close').addClass('Edit');
}

function saveCheck(soid) {
	var checkDate = $("#CheckDate-" + soid).val();
	var checkAmount = $("#CheckAmount-" + soid).val();
	var checkNumber = $("#CheckNumber-" + soid).val();
	var data = "{ checkSoid: '" + soid + "', checkDate: '" + checkDate + "', checkAmount: '" + checkAmount + "', checkNumber: '" + checkNumber + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SaveCheck",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			
		} else {
			alert(result.message);
		}
	});
}

function sampleCheckFile(e) {
	$('#Sample').show();
	$('#SampleData').html('<img src="/Content/icons/ajax-loader.gif" /> loading...');
	var li = e.closest('li');
	var fileName = li.prop('id');
	var data = "{ fileName: '" + fileName + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SampleCheckFile",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$('#SampleData').html(result.data);
		} else {
			alert(result.message);
		}
	});
}

function deleteCheckFile(e) {
	var li = e.closest('li');
	var fileName = li.prop('id');
	if (confirm('Are you sure that you want to delete the file [' + fileName + '] ?')) {
		var data = "{ fileName: '" + fileName + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteCheckFile",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			if (result.ok) {
				li.remove();
			} else {
				alert(result.message);
			}
		});
	}
}
