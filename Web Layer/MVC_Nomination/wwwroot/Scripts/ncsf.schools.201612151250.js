$(document).ready(function () {
	$(document).on('click', '#List .View', function () { showDetail($(this), 3, '/Nomination/SchoolSummary/'); });
	$(document).on('click', '#List .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#List .Edit', function () { editRecord($(this), '/Nomination/School/'); });
	$(document).on('click', '#List .Delete', function () { deleteRecord($(this), 'DeleteSchool'); });
	$(document).on('click', '#List .Action', function () { handleRecord($(this)); });
	$(document).on('click', '#SchoolAddresses .Edit', function () { editAddress($(this)); });
	$(document).on('click', '#SchoolPhoneNumbers .Edit', function () { editPhoneNumber($(this)); });
	$(document).on('click', '#SchoolEmailAddresses .Edit', function () { editEmailAddress($(this)); });
	$(document).on('click', '#SchoolAddresses .Delete', function () { deleteAddress($(this)); });
	$(document).on('click', '#SchoolPhoneNumbers .Delete', function () { deletePhoneNumber($(this)); });
	$(document).on('click', '#SchoolEmailAddresses .Delete', function () { deleteEmailAddress($(this)); });
	$(document).on('click', '#SchoolAddresses .Primary', function () { setPrimaryAddress($(this)); });
	$(document).on('click', '#SchoolPhoneNumbers .Primary', function () { setPrimaryPhoneNumber($(this)); });
	$(document).on('click', '#SchoolEmailAddresses .Primary', function () { setPrimaryEmailAddress($(this)); });
});

function addSchool() {
	addRecord('AddSchool', '/Nomination/School/');
}

function handleRecord(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var label = e.text();
	switch (label) {
		case 'archive':
		case 'restore':
			toggleSchool(soid);
			break;
	}
}

function toggleSchool(soid) {
	var data = "{ schoolSoid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ToggleSchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#tr-" + soid).remove();
			$("#trDetails-" + soid).remove();
		}
	});
}

function accessSchool(schoolSoid) {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutSchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		var win = window.open("/School?soid=" + schoolSoid);
		win.focus();
	});
}

function addAddress() { addSchoolObject('AddSchoolAddress', 0, 'SchoolAddresses'); }
function editAddress(e) { editSchoolObject(e, 'SchoolAddress'); }
function deleteAddress(e) { deleteSchoolObject(e, 'DeleteSchoolAddress'); }
function setPrimaryAddress(e) { setPrimary(e, 'SetPrimarySchoolAddress', 0, 'SchoolAddresses'); }
function refreshAddresses() { $("#Panel-0").load("/Nomination/SchoolAddresses/" + $("#SchoolSoid").val()); }
function addPhoneNumber() { addSchoolObject('AddSchoolPhoneNumber', 1, 'SchoolPhoneNumbers'); }
function editPhoneNumber(e) { editSchoolObject(e, 'SchoolPhoneNumber'); }
function deletePhoneNumber(e) { deleteSchoolObject(e, 'DeleteSchoolPhoneNumber'); }
function setPrimaryPhoneNumber(e) { setPrimary(e, 'SetPrimarySchoolPhoneNumber', 1, 'SchoolPhoneNumbers'); }
function refreshPhoneNumbers() { $("#Panel-1").load("/Nomination/SchoolPhoneNumbers/" + $("#SchoolSoid").val()); }
function addEmailAddress() { addSchoolObject('AddSchoolEmailAddress', 2, 'SchoolEmailAddresses'); }
function editEmailAddress(e) { editSchoolObject(e, 'SchoolEmailAddress'); }
function deleteEmailAddress(e) { deleteSchoolObject(e, 'DeleteSchoolEmailAddress'); }
function setPrimaryEmailAddress(e) { setPrimary(e, 'SetPrimarySchoolEmailAddress', 2, 'SchoolEmailAddresses'); }
function refreshEmailAddresses() { $("#Panel-2").load("/Nomination/SchoolEmailAddresses/" + $("#SchoolSoid").val()); }

function addSchoolObject(method, tabIndex, url) {
	var schoolSoid = $("#SchoolSoid").val();
	var data = "{ schoolSoid: '" + schoolSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/" + method,
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#Panel-" + tabIndex).load("/Nomination/" + url + "/" + schoolSoid);
		}
	});
}

function editSchoolObject(e, url) {
	var schoolSoid = $("#SchoolSoid").val();
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - 2));
	e.text('close');
	e.removeClass('View').addClass('Close');
	$("#tdDetails-" + soid).load("/Nomination/" + url + "/" + schoolSoid + "-" + soid);
	return soid;
}

function deleteSchoolObject(e, method) {
	var schoolSoid = $("#SchoolSoid").val();
	var tr = e.closest('tr');
	tr.addClass('HighlightDelete');
	var soid = tr.prop('id').replace('tr-', '');
	var name = tr.attr('name');
	var msg = 'Are you sure you want to delete the record for ' + name + '?';
	if (name == undefined) {
		msg = 'Are you sure you want to delete this record?';
	}
	if (confirm(msg)) {
		var data = "{ schoolSoid: '" + schoolSoid + "', soid: '" + soid + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/" + method,
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			if (result.ok) {
				tr.remove();
				$("#trDetails-" + soid).remove();
			}
		});
	} else {
		tr.removeClass('HighlightDelete');
	}
}

function setPrimary(e, method, tabIndex, url) {
	var schoolSoid = $("#SchoolSoid").val();
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var data = "{ schoolSoid: '" + schoolSoid + "', soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/" + method,
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#Panel-" + tabIndex).load("/Nomination/" + url + "/" + schoolSoid);
		}
	});
}

function resetSchools() {
	$("#Wait").html("<img src='/Content/Icons/ajax-loader.gif'> running...");
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ResetSchools",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
		}
		$("#Wait").html('');
	});
}

function downloadExcel() {
	var btn = $("#Download");
	btn.removeClass('BtnActive');
	btn.unbind('click');
	$("#Wait").html("<img src='/Content/Icons/ajax-loader.gif'> running...");
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ExportSchoolList",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		btn.addClass('BtnActive');
		btn.on('click', function () { downloadExcel(); });
		$("#Wait").html('');
		if (result.ok) {
			window.location = result.data;
		}
	});
}

function verifySchool(schoolSoid) {
	var data = "{ schoolSoid: '" + schoolSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/VerifySchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = result.data;
		}
	});
}

function showSchoolInfo() {
	$("#SchoolShow").hide();
	$("#SchoolInfo").show();
}

function hideSchoolInfo() {
	$("#SchoolShow").show();
	$("#SchoolInfo").hide();
}

function createNomination(schoolSoid) {
	var data = "{ schoolSoid: '" + schoolSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateNomination",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = result.data;
		}
	});
}

function saveNomination() {
	window.location = "/School";
}

function logout() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutSchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function importSchools() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportSchools",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function deleteAllSchools() {
	if (confirm('Are you sure that you want to delete all the Schools?')) {
		var data = "{ }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteAllSchools",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			window.location = window.location;
		});
	}
}

function refreshUserName(soid) {
	var data = "{ soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshSchoolUserName",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function refreshPassword(soid) {
	var data = "{ soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshSchoolPassword",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}
