$(document).ready(function () {
	$("#Type").change(function () { search(); });
	$("#BanquetArea").change(function () { search(); });
	$("#Year").change(function () { search(); });
	$("#Name").keyup(function () { search(); });
	$(document).on('click', '#List .View', function () { showDetail($(this), 1, '/Member/MemberSummary/'); });
	$(document).on('click', '#List .Close', function () { closeDetail($(this), 'view'); });
	$(document).on('click', '#List .Edit', function () { editRecord($(this), '/Member/Member/'); });
	$(document).on('click', '#List .Delete', function () { deleteRecord($(this), 'DeleteMember'); });
	$(document).on('click', '#List .Filter', function () { filter($(this)); });
	$(document).on('click', '#List .Clear', function () { clearFilter($(this)); });
	$(document).on('click', '#MemberAddresses .View', function () { editAddress($(this)); });
	$(document).on('click', '#MemberPhoneNumbers .View', function () { editPhoneNumber($(this)); });
	$(document).on('click', '#MemberEmailAddresses .View', function () { editEmailAddress($(this)); });
	$(document).on('click', '#MemberProbations .View', function () { editProbation($(this)); });
	$(document).on('click', '#MemberLeaves .View', function () { editLeave($(this)); });
	$(document).on('click', '#MemberTranscripts .View', function () { editTranscript($(this)); });
	$(document).on('click', '#MemberChecks .View', function () { editCheck($(this)); });
	$(document).on('click', '#MemberAddresses .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberPhoneNumbers .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberEmailAddresses .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberProbations .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberLeaves .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberTranscripts .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberChecks .Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '#MemberAddresses .Delete', function () { deleteAddress($(this)); });
	$(document).on('click', '#MemberPhoneNumbers .Delete', function () { deletePhoneNumber($(this)); });
	$(document).on('click', '#MemberEmailAddresses .Delete', function () { deleteEmailAddress($(this)); });
	$(document).on('click', '#MemberProbations .Delete', function () { deleteProbation($(this)); });
	$(document).on('click', '#MemberLeaves .Delete', function () { deleteLeave($(this)); });
	$(document).on('click', '#MemberNotes .Delete', function () { deleteNote($(this)); });
	$(document).on('click', '#MemberTranscripts .Delete', function () { deleteTranscript($(this)); });
	$(document).on('click', '#MemberChecks .Delete', function () { deleteCheck($(this)); });
	$(document).on('click', '.PictureBox .Delete', function () { deletePicture($(this)); });
	$(document).on('click', '.PictureBox .Accept', function () { updatePicture($(this)); });
	$(document).on('click', '.PictureBox .Reject', function () { updatePicture($(this)); });
	$(document).on('click', '.PictureBox .Select', function () { assignPicture($(this)); });
	$(document).on('click', '#Documents .Edit', function () { editDocument($(this)); });
	$(document).on('click', '#Documents .Close', function () { closeDocument($(this)); });
});

function refreshCache() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshMembersCache",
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

function addMember() {
	addRecord('AddMember', '/Member/Member/');
}

function search() {
	$("#Wait").show();
	var type = $("#Type").val();
	var schoolYear = $("#Year").val();
	var name = $("#Name").val();
	var banquetArea = $("#BanquetArea").val();
	var queryString = '';
	if (type.length > 0) { queryString += '&type=' + escape(type); }
	if (schoolYear.length > 0) { queryString += '&yearInCollege=' + escape(schoolYear); }
	if (name.length > 0) { queryString += '&nameFull=' + escape(name); }
	if (banquetArea.length > 0) { queryString += '&banquetAreaName=' + escape(banquetArea); }
	if (queryString.length > 0) {
		queryString = queryString.substr(1);
		$("#List").load('/Member/MemberList?' + queryString);
		$("#Wait").hide();
	}
	$("#Type").val('');
	$("#Year").val('');
	//$("#Name").val('');
	$("#BanquetArea").val('');
}

function filter(e) {
	$("#Wait").show();
	var colIndex = e.index();
	var fieldName = '';
 	var data = e.text();
	switch (colIndex) {
		case 0: fieldName = 'type'; break;
		case 2: fieldName = 'advisorName'; break;
		case 3: fieldName = 'foundation'; break;
		case 4: fieldName = 'banquetAreaName'; break;
		case 5: fieldName = 'university'; break;
		case 6: fieldName = 'yearInCollege'; break;
	}
	$("#List").load('/Member/MemberList?' + fieldName + '=' + escape(data));
	$("#Wait").hide();
}

function clearFilters() {
	$("#Wait").show();
	$("#List").load('/Member/MemberList?clear=all');
	$("#Wait").hide();
}

function clearFilter(e) {
	$("#Wait").show();
	var fieldName = 'clear';
	var data = e.closest('.AppliedFilter').text();
	$("#List").load('/Member/MemberList?' + fieldName + '=' + escape(data));
	$("#Wait").hide();
}

function refreshMemberInfo() { $('#Panels').find('.Selected').load("/Member/MemberInfo/" + $("#MemberSoid").val()); }
function addAddress() { addMemberObject('AddMemberAddress', 2, 'MemberAddresses'); }
function editAddress(e) { editMemberObject(e, 'MemberAddress'); }
function deleteAddress(e) { deleteMemberObject(e, 'DeleteMemberAddress'); }
function refreshAddresses() { $('#Panels').find('.Selected').load("/Member/MemberAddresses/" + $("#MemberSoid").val()); }
function addPhoneNumber() { addMemberObject('AddMemberPhoneNumber', 3, 'MemberPhoneNumbers'); }
function editPhoneNumber(e) { editMemberObject(e, 'MemberPhoneNumber'); }
function deletePhoneNumber(e) { deleteMemberObject(e, 'DeleteMemberPhoneNumber'); }
function refreshPhoneNumbers() { $('#Panels').find('.Selected').load("/Member/MemberPhoneNumbers/" + $("#MemberSoid").val()); }
function addEmailAddress() { addMemberObject('AddMemberEmailAddress', 4, 'MemberEmailAddresses'); }
function editEmailAddress(e) { editMemberObject(e, 'MemberEmailAddress'); }
function deleteEmailAddress(e) { deleteMemberObject(e, 'DeleteMemberEmailAddress'); }
function refreshEmailAddresses() { $('#Panels').find('.Selected').load("/Member/MemberEmailAddresses/" + $("#MemberSoid").val()); }
function addTranscript() { addMemberObject('AddMemberTranscript', 7, 'MemberTranscripts'); }
function editTranscript(e) { editMemberObject(e, 'MemberTranscript'); }
function deleteTranscript(e) { deleteMemberObject(e, 'DeleteMemberTranscript'); }
function refreshTranscripts() { $('#Panels').find('.Selected').load("/Member/MemberTranscripts/" + $("#MemberSoid").val()); }
function editCheck(e) { editMemberObject(e, 'MemberCheck'); }
function deleteCheck(e) { deleteMemberObject(e, 'DeleteMemberCheck'); }
function refreshChecks() { $('#Panels').find('.Selected').load("/Member/MemberChecks/" + $("#MemberSoid").val()); }
function addProbation() { addMemberObject('AddMemberProbation', 6, 'MemberProbations'); }
function editProbation(e) { editMemberObject(e, 'MemberProbation'); }
function deleteProbation(e) { deleteMemberObject(e, 'DeleteMemberProbation'); }
function refreshProbations() { $('#Panels').find('.Selected').load("/Member/MemberProbations/" + $("#MemberSoid").val()); }
function addLeave() { addMemberObject('AddMemberLeave', 7, 'MemberLeaves'); }
function editLeave(e) { editMemberObject(e, 'MemberLeave'); }
function deleteLeave(e) { deleteMemberObject(e, 'DeleteMemberLeave'); }
function deleteNote(e) { deleteMemberObject(e, 'DeleteMemberNote'); }
function refreshStudents() { $('#Panels').find('.Selected').load("/Member/MemberStudents/" + $("#MemberSoid").val()); }
function refreshLeaves() { $('#Panels').find('.Selected').load("/Member/MemberLeaves/" + $("#MemberSoid").val()); }
function refreshNotes() { $('#Panels').find('.Selected').load("/Member/MemberNotes/" + $("#MemberSoid").val()); }
function refreshMemberPictures() { $('#Panels').find('.Selected').load("/Member/MemberPictures/" + $("#MemberSoid").val()); }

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
			$('#Panels').find('.Selected').load("/Member/" + url + "/" + memberSoid);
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
	$("#tdDetails-" + soid).load("/Member/" + url + "/" + memberSoid + "-" + soid);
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

function importMembers(e) {
	$("#Wait").show();
	$("#Buttons").hide();
	var data = "{ fileWebName: '" + e + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ImportMembers",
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

function exportMembers(filName) {
	window.location = "/Member/DownloadMembers";
}

function refreshFromSQLandCandidates() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ResetSQLDataAndCandidates",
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

function refreshMembers() {
	$("#Wait").show();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshAllMembers",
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

function refreshMember() {
	$("#Wait").show();
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RefreshMember",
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

function archiveMember() {
	$("#Wait").show();
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ArchiveMember",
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

function addNote() {
	var memberSoid = $("#MemberSoid").val();
	var content = $("#Content").val();
	var data = "{ memberSoid: '" + memberSoid + "', content: '" + escape(content) + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddNote",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$('#Panels').find('.Selected').load("/Member/MemberNotes/" + $("#MemberSoid").val());
	});
}

function deletePicture(e) {
	var pictureBox = e.closest('.PictureBox');
	var pictureSoid = pictureBox.prop('id').replace('pix-', '');
	var memberSoid = $("#MemberSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "', pictureSoid: '" + pictureSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/DeletePicture",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			pictureBox.remove();
			$(".ProfilePicture").css('background-image', 'url("/Content/Pictures/' + result.data.PictureUrl + '.jpg")');
		} else {
			$("#ErrorMessage").text(result.message);
		}
	});
}

function updatePicture(e) {
	var memberSoid = $("#MemberSoid").val();
	var pictureBox = e.closest('.PictureBox');
	var pictureSoid = pictureBox.prop('id').replace('pix-', '');
	var status = e.text();
	var staffSoid = $("#StaffSoid");
	var data = "{ memberSoid: '" + memberSoid + "', pictureSoid: '" + pictureSoid + "', status: '" + status + "', staffSoid: '" + staffSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/UpdatePicture",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#PixStatus-" + pictureSoid).text(result.data.Status);
			$(".ProfilePicture").css('background-image', 'url("/Content/Pictures/' + result.data.PictureUrl + '.jpg")');
			if (status.substr(0, 1) == 'A') {
				pictureBox.find('.Select').show();
			} else {
				pictureBox.find('.Select').hide();
			}
		} else {
			$("#ErrorMessage").text(result.message);
		}
	});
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
			$("#ErrorMessage").text(result.message);
		}
	});
}

function sendPasswordRecovery(emailAddress) {
	$("#EmailResult").text('');
	$("#EmailResult").hide();
	var data = "{ emailAddress: '" + emailAddress + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SendEmailPasswordRecovery",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#EmailResult").show();
		if (result.ok) {
			$("#EmailResult").text('Sent');
		} else {
			$("#EmailResult").text(result.message);
		}
	});
}

function sendEmailNewSiteCredentials(memberSoid) {
	$("#EmailResult").text('');
	$("#EmailResult").hide();
	var data = "{ memberSoid: '" + memberSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SendEmailNewSiteCredentials",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#EmailResult").show();
		if (result.ok) {
			$("#EmailResult").text('Sent');
		} else {
			$("#EmailResult").text(result.message);
		}
	});
}

function saveCredentials() {
	var soid = $("#MemberSoid").val();
	var userName = $("#UserName-" + soid).val();
	var password = $("#Password-" + soid).val();
	var data = "{ memberSoid: '" + soid + "', userName: '" + userName + "', password: '" + password + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SaveCredentials",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#UserName-" + soid).val(result.data);
			$('#PanelMemberInfo').load("/Member/MemberInfo/" + $("#MemberSoid").val());
		} else {
			$("#CredentialsError").text(result.message);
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

function fixMemberLinks() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/FixMemberLinks",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			document.location = document.location;
		} else {
			alert(result.message + '\n\n' + result.data);
		}
	});
}

function addCheck() {
	$("#AddCheck").show();
}

function createCheck() {
	var studentSoid = $("#MemberSoid").val();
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
			$('#Panels').find('.Selected').load("/Member/MemberChecks/" + $("#MemberSoid").val());
		} else {
			alert(result.message);
		}
	});
}
