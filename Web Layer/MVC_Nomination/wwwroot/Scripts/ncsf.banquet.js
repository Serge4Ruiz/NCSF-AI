$(document).ready(function () {
	$(document).on('click', '.View', function () { showDetail($(this), 2, '/Banquet/Attendance/'); });
	$(document).on('click', '.Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '.Delete', function () { removeMember($(this)); });
	$(document).on('click', 'div.Status', function () { setStatus($(this)); });
	$(document).on('click', '.Toggler', function () { toggleTable($(this)) });
	$(document).on('click', '.Email', function () { sendEmailBanquetInvitation1($(this)) });
});

function searchMembers() {
	var members = $("#Members");
	members.html('');
	var memberName = $("#MemberSearch").val();
	if (memberName.length < 3) { return; }
	var data = "{ memberName: '" + memberName + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SearchMember",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$.each(result.data, function (index, member) {
				members.append('<div class="MemberSelection" onclick="addMember(\'' + member.Soid + '\')">' + member.NameFull + '</div>');
			});
		}
	});
}

function resetAttendance() {
	if (confirm('This will delete all the guests to the banquet. Are you sure?')) {
		var banquetSoid = $("#BanquetSoid").val();
		var data = "{ banquetSoid: '" + banquetSoid + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/ResetAttendance",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#PnlParticipants").load("/Banquet/BanquetParticipants/" + banquetSoid);
			$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
		});
	}
}

function addMember(memberSoid) {
	var members = $("#Members");
	members.html('');
	var banquetSoid = $("#BanquetSoid").val();
	$("#MemberSearch").val('');
	var data = "{ banquetSoid: '" + banquetSoid + "', memberSoid: '" + memberSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddMemberToBanquet",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PnlParticipants").load("/Banquet/BanquetParticipants/" + banquetSoid);
		$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
	});
}

function removeMember(e) {
	var banquetSoid = $("#BanquetSoid").val();
	var memberSoid = e.closest('tr').attr('memberSoid');
	var data = "{ banquetSoid: '" + banquetSoid + "', memberSoid: '" + memberSoid + "' }";	
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RemoveMemberFromBanquet",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PnlParticipants").load("/Banquet/BanquetParticipants/" + banquetSoid);
		$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
	});
}

function addGuest(banquetProcessSoid, banquetSoid, attendanceSoid) {
	var data = "{ banquetSoid: '" + banquetSoid + "', attendanceSoid: '" + attendanceSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddGuest",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		var details = $("#tdDetails-" + banquetProcessSoid + "-" + banquetSoid + "-" + attendanceSoid);
		details.load("/Banquet/Attendance/" + banquetProcessSoid + "-" + banquetSoid + "-" + attendanceSoid);
		$("#tdGuests-" + attendanceSoid).text(result.data);
		$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
	});
}

function removeGuest(banquetProcessSoid, banquetSoid, attendanceSoid, guestSoid) {
	var data = "{ banquetSoid: '" + banquetSoid + "', attendanceSoid: '" + attendanceSoid + "', guestSoid: '" + guestSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RemoveGuest",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		var details = $("#tdDetails-" + banquetProcessSoid + "-" + banquetSoid + "-" + attendanceSoid);
		details.load("/Banquet/Attendance/" + banquetProcessSoid + "-" + banquetSoid + "-" + attendanceSoid);
		$("#tdGuests-" + attendanceSoid).text(result.data);
		$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
	});
}

function customPostProcessing(result) {
	var banquetSoid = $("#BanquetSoid").val();
	$("#QuickSummary").load('/Banquet/QuickSummary/' + banquetSoid);
}

function addTable(banquetProcessSoid, banquetSoid, attendanceSoid, guestSoid) {
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddTable",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PnlTables").load("/Banquet/BanquetTables/" + banquetSoid);
	});
}

function removeTable(banquetProcessSoid, banquetSoid, attendanceSoid, guestSoid) {
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RemoveTable",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#PnlTables").load("/Banquet/BanquetTables/" + banquetSoid);
		} else {
			alert(result.message);
		}
	});
}

var moveAttendee = function (e) {
	var ids = $(e).sortable("toArray");
	var tableIndex = e.id.replace("Table-", "");
	if (tableIndex.length == 0) { return; }
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ banquetSoid: '" + banquetSoid + "', attendanceSoids: '" + ids + "', tableIndex: " + tableIndex + " }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AssignTable",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		var count = $("#Table-" + tableIndex).find('li').length;
		$("#Header-" + tableIndex).text("Table " + (parseInt(tableIndex) + 1) + " (" + count +")");
	});
};

function setStatus(e) {
	var banquetSoid = $("#BanquetSoid").val();
	var attendanceSoid = e.closest('tr').prop('id');
	var present = e.text() == 'Present';
	e.closest('tr').find('.Status').removeClass('StatusApproved').removeClass('StatusRejected');
	var data = "{ banquetSoid: '" + banquetSoid + "', attendanceSoid: '" + attendanceSoid + "', present: '" + present + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SetStatus",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			if (present) {
				e.addClass('StatusApproved');
			} else {
				e.addClass('StatusRejected');
			}
		} else {
			alert(result.message);
		}
	});
}

function createDocument() {
	$("#Wait").show();
	var banquetSoid = $("#BanquetSoid").val();
	$("#ResultSuccess").text('').hide();
	$("#ResultError").text('').hide();
	var data = "{ banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CreateDocuments",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		if (result.ok) {
			$("#ResultSuccess").text('Done');
			$("#ResultSuccess").fadeIn(100).delay(10000).fadeOut(200);
		} else {
			$("#ResultError").text(result.message);
			$("#ResultError").show();
		}
	});
}

function sendEmailBanquetInvitation() {
	$("#Wait").show();
	$("#ResultSuccess").text('').hide();
	$("#ResultError").text('').hide();
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SendEmailBanquetInvitation",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		if (result.ok) {
			$("#ResultSuccess").text(result.data);
			$("#ResultSuccess").fadeIn(100).delay(10000).fadeOut(200);
		} else {
			$("#ResultError").text(result.message);
			$("#ResultError").show();
			$("#ErrorContent").text(result.data);
		}
	});
}

function sendEmailBanquetInvitation1(e) {
	$("#Wait").show();
	$("#ResultSuccess").text('').hide();
	$("#ResultError").text('').hide();
	var memberSoid = e.closest('tr').attr('memberSoid');
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ memberSoid: '" + memberSoid + "', banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SendEmailBanquetInvitation1",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		if (result.ok) {
			$("#ResultSuccess").text(result.data);
			$("#ResultSuccess").fadeIn(100).delay(10000).fadeOut(200);
		} else {
			$("#ResultError").text(result.message);
			$("#ResultError").show();
			$("#ErrorContent").text(result.data);
		}
	});
}

function sendEmailBanquetTest() {
	$("#Wait").show();
	$("#ResultSuccess").text('').hide();
	$("#ResultError").text('').hide();
	var banquetSoid = $("#BanquetSoid").val();
	var data = "{ banquetSoid: '" + banquetSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SentBanquetTestEmails",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").hide();
		if (result.ok) {
			$("#ResultSuccess").text(result.data);
			$("#ResultSuccess").fadeIn(100).delay(10000).fadeOut(200);
		} else {
			$("#ResultError").text(result.message);
			$("#ResultError").show();
		}
	});
}

function toggleTable(e) {
	var id = e.prop('id').replace('Toggle-', '');
	var table = $("#Table-" + id);
	if (table.hasClass('Collapsed')) {
		e.text('-');
		table.removeClass('Collapsed').addClass('Expanded');
	} else {
		e.text('+');
		table.addClass('Collapsed').removeClass('Expanded');
	}
}

function refreshTables() {
	var banquetSoid = $("#BanquetSoid").val();
	$("#PnlTables").load("/Banquet/BanquetTables/" + banquetSoid);
}
