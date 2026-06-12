var validPassword = false;
var validConfirm = false;

$(document).ready(function () {
	$(document).on('click', '#MemberAddresses .View', function () { editAddress($(this)); });
	$(document).on('click', '#MemberPhoneNumbers .View', function () { editPhoneNumber($(this)); });
	$(document).on('click', '#MemberEmailAddresses .View', function () { editEmailAddress($(this)); });
	$(document).on('click', '#MemberStudents .View', function () { viewStudent($(this)); });
	$(document).on('click', '#MemberAddresses .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberPhoneNumbers .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberEmailAddresses .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberStudents .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#MemberAddresses .Delete', function () { deleteAddress($(this)); });
	$(document).on('click', '#MemberPhoneNumbers .Delete', function () { deletePhoneNumber($(this)); });
	$(document).on('click', '#MemberEmailAddresses .Delete', function () { deleteEmailAddress($(this)); });
	$(document).on('click', '.PictureBox .Select', function () { assignPicture($(this)); });
	$(document).on('click', '#Documents .Edit', function () { editDocument($(this)); });
	$(document).on('click', '#Documents .Close', function () { closeDocument($(this)); });
	$("#Password").keyup(function () { checkPassword(); });
	$("#Confirm").keyup(function () { checkConfirm(); });
});

function refreshMemberInfo() { $('#Panels').find('.Selected').load("/Membership/MemberInfo/" + $("#MemberSoid").val()); }
function addAddress() { addMemberObject('AddMemberAddress', 2, 'MemberAddresses'); }
function editAddress(e) { editMemberObject(e, 'MemberAddress'); }
function deleteAddress(e) { deleteMemberObject(e, 'DeleteMemberAddress'); }
function refreshAddresses() { $('#Panels').find('.Selected').load("/Membership/MemberAddresses/" + $("#MemberSoid").val()); }
function addPhoneNumber() { addMemberObject('AddMemberPhoneNumber', 3, 'MemberPhoneNumbers'); }
function editPhoneNumber(e) { editMemberObject(e, 'MemberPhoneNumber'); }
function deletePhoneNumber(e) { deleteMemberObject(e, 'DeleteMemberPhoneNumber'); }
function refreshPhoneNumbers() { $('#Panels').find('.Selected').load("/Membership/MemberPhoneNumbers/" + $("#MemberSoid").val()); }
function addEmailAddress() { addMemberObject('AddMemberEmailAddress', 4, 'MemberEmailAddresses'); }
function editEmailAddress(e) { editMemberObject(e, 'MemberEmailAddress'); }
function deleteEmailAddress(e) { deleteMemberObject(e, 'DeleteMemberEmailAddress'); }
function refreshEmailAddresses() { $('#Panels').find('.Selected').load("/Membership/MemberEmailAddresses/" + $("#MemberSoid").val()); }
function refreshMemberPictures() { $('#Panels').find('.Selected').load("/Membership/MemberPictures/" + $("#MemberSoid").val()); }

function logoutMember() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutMember",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = "/Membership";
	});
}

function addMemberObject(method, tabIndex, url) {
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/" + method,
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$('#Panels').find('.Selected').load("/Membership/" + url + "/" + memberSoid);
		}
	});
}

function editMemberObject(e, url) {
	var memberSoid = $("#MemberSoid").val();
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - 2));
	e.text('close');
	e.removeClass('View').addClass('Close');
	$("#tdDetails-" + soid).load("/Membership/" + url + "/" + memberSoid + "-" + soid);
	return soid;
}

function deleteMemberObject(e, method) {
	var memberSoid = $("#MemberSoid").val();
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	var data = "{ memberSoid: '" + memberSoid + "', soid: '" + soid + "' }";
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
}

function setPrimaryAddress(soid) {
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "', soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetPrimaryAddress",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		refreshAddresses();
	});
}

function setPrimaryPhoneNumber(soid) {
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "', soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetPrimaryPhoneNumber",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		refreshPhoneNumbers();
	});
}

function setPrimaryEmailAddress(soid) {
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "', soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetPrimaryEmailAddress",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		refreshEmailAddresses();
	});
}

function viewStudent(e) {
	var memberSoid = $("#MemberSoid").val();
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - 1));
	e.text('close');
	e.removeClass('View').addClass('Close');
	$("#tdDetails-" + soid).load("/Membership/StudentInfo/" + soid);
}

function assignPicture(e) {
	var memberSoid = $("#MemberSoid").val();
	var pictureBox = e.closest('.PictureBox');
	var pictureSoid = pictureBox.prop('id').replace('pix-', '');
	var data = "{ memberSoid: '" + memberSoid + "', pictureSoid: '" + pictureSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AssignPicture",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$(".ProfilePicture").css('background-image', 'url("/Content/Pictures/' + result.data.PictureUrl + '.jpg")');
		} else {
			pictureBox.remove();
			$("#ErrorMessage").text(result.message);
		}
	});
}

function checkPassword() {
	var password = $("#Password").val();
	var confirm = $("#Confirm").val();
	var btnSave = $("#BtnChangePassword");
	validPassword = (password.length >= 6);
	validConfirm = (password == confirm);
	btnSave.removeClass("BtnAdd");
	btnSave.unbind('click');
	var validator = $("#Password").closest('tr').find('.FieldValidation');
	validator.removeClass('FldSuccess').removeClass('FldFailure');
	if (validPassword) {
		validator.addClass('FldSuccess');
	} else {
		validator.addClass('FldFailure');
	}
	if (validPassword && validConfirm) {
		btnSave.addClass("BtnAdd");
		btnSave.click(function () { changePassword(); });
	}
}

function checkConfirm() {
	var password = $("#Password").val();
	var confirm = $("#Confirm").val();
	var btnSave = $("#BtnChangePassword");
	validConfirm = (password == confirm);
	btnSave.removeClass("BtnAdd");
	btnSave.unbind('click');
	var validator = $("#Confirm").closest('tr').find('.FieldValidation');
	validator.removeClass('FldSuccess').removeClass('FldFailure');
	if (validConfirm) {
		validator.addClass('FldSuccess');
	} else {
		validator.addClass('FldFailure');
	}
	if (validPassword && validConfirm) {
		btnSave.addClass("BtnAdd");
		btnSave.click(function () { changePassword(); });
	}
}

function changePassword() {
	var memberSoid = $("#MemberSoid").val();
	var password = $("#Password").val();
	var data = "{ userSoid: '" + memberSoid + "', password: '" + password + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ChangePassword",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#PwdSucceed").text("Password changed");
			$("#Password").val('');
			$("#Confirm").val('');
		} else {
			$("#PwdError").text(result.message);
		}
	});
}

function editDocument(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - 1));
	e.text('close');
	e.removeClass('Edit').addClass('Close');
	$("#tdDetails-" + soid).load('/Member/BanquetInvitation/' + soid);
}

function closeDocument(e) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	e.text('edit');
	e.removeClass('Close').addClass('Edit');
	$("#tdDetails-" + soid).remove();
}

function rsvp(id, memberSoid, documentSoid) {
	$("#RSVP-" + id).prop('disabled', true);
	$("#Attending-" + id).prop('disabled', false);
	$("#Preference-" + id).prop('disabled', false);
	$("#Driver-" + id).prop('disabled', false);
	var data = "{ memberSoid: '" + memberSoid + "', documentSoid: '" + documentSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetDocumentRSVP",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Reply-" + documentSoid).text(result.data);
	});
}

function showAdvisor(advisorSoid) {
	$("#AdvisorInfo").show();
	$("#AdvisorInfo").load('/Membership/Advisor/' + advisorSoid);
}
