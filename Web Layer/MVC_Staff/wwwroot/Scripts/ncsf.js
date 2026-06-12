var wait = '<img src="/Content/Icons/ajax-loader.gif" />';
var hourglass = '<img src="/Content/Icons/ajax-loader.gif" /> loading...';
var trDetails = '<tr id="trDetails-soid" class="NoHighlight"><td id="tdDetails-soid" colspan="tdCount"><img src="/Content/Icons/ajax-loader.gif" /> loading...</td></tr>';

$(document).ready(function () {
	$(".Logo").click(function () { window.location = "/"; });
	$.ajaxSetup({
		cache: false,
		error: function (x, e) {
			if (x.status == 0) {
				alert('You are offline!!\n Please Check Your Network.');
			} else if (x.status == 404) {
				alert('Requested URL not found.');
			} else if (x.status == 500) {
				alert('Internal Server Error.');
			} else if (e == 'parsererror') {
				alert('Error.\nParsing JSON Request failed.');
			} else if (e == 'timeout') {
				alert('Request Time out.');
			} else {
				alert('Unknown Error.\n' + x.responseText);
			}
		}
	});
	$(document).on('click', '.Nav li', function () { activateMenu($(this)); });
	$("#DatePicker").datepicker();
	$(document).on('focus', '.Zip', function () { $(this).mask("99999"); });
	$(document).on('focus', '.Phone', function () { $(this).mask("(999) 999-9999") });
	$(".Year").mask("9999");
	$(".Date").datepicker({ onSelect: function (dateText, inst) { process(inst.id, dateText); } });
	$(".DateManual").mask("99/99/9999");
	$(".TableSorter").tablesorter();
	$(document).on('click', '.Modal', function () {
		hidePopups();
	});
	$(document).keyup(function (e) {
		if (e.keyCode == '27') {
			hidePopups();
		}
	});
	$(document).on('click', '.Tab', function () { toggleTab($(this)); });
});

function activateMenu(e) {
	switch (e.prop('id')) {
		case "NavHome": window.location = '/Admin'; break;
		case "NavMembers": window.location = '/Member'; break;
		case "NavMembersYearChange": window.location = '/Member/YearChange'; break;
		case "NavMembersProbations": window.location = '/Member/Probation'; break;
		case "NavMembersLeaves": window.location = '/Member/Leaves'; break;
		case "NavMembersExpertise": window.location = '/Member/Expertise'; break;
		case "NavMembersChecks": window.location = '/Member/Checks'; break;
		case "NavMembersUniversities": window.location = '/Member/Universities'; break;
		case "NavMembersReports": window.location = '/Member/Reports'; break;
		case "NavMembersChanges": window.location = '/Member/Changes'; break;
		case "NavMembersPictures": window.location = '/Member/Pictures'; break;
		case "NavMembersDirectory": window.location = '/Member/Directory'; break;
		case "NavNomination": window.location = '/Nomination'; break;
		case "NavNominationNominations": window.location = '/Nomination/Nominations'; break;
		case "NavNominationApplications": window.location = '/Nomination/Applications'; break;
		case "NavNominationCandidates": window.location = '/Nomination/Candidates'; break;
		case "NavNominationDocuments": window.location = '/Nomination/Documents'; break;
		case "NavNominationForm": window.location = '/Nomination/ApplicationFormParameters'; break;
		case "NavNominationSchools": window.location = '/Nomination/Schools'; break;
		case "NavBanquets": window.location = '/Banquet'; break;
		case "NavBanquetAreas": window.location = '/Banquet/AreaList'; break;
		case "NavReports": window.location = '/Reports'; break;
		case "NavAdmin": window.location = '/Admin'; break;
		case "NavAdminDocuments": window.location = '/Admin/Documents'; break;
		case "NavAdminEmails": window.location = '/Admin/EmailsSent'; break;
		case "NavAdminBackup": window.location = '/Admin/Backup'; break;
		case "NavAdminRestore": window.location = '/Admin/Restore'; break;
		case "NavHelp": window.location = '/Help'; break;
	}
}

function addRecord(method, url) {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/" + method,
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = url + result.data;
	});
}

function showDetail(e, colCount, url) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - colCount));
	e.text('close');
	e.removeClass('View').addClass('Close');
	$("#tdDetails-" + soid).load(url + soid);
	return soid;
}

function closeDetail(e, label) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	e.text(label);
	e.removeClass('Close').addClass('View');
	$("#trDetails-" + soid).remove();
}

function editRecord(e, url) {
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace('tr-', '');
	window.location = url + soid;
}

function deleteRecord(e, method) {
	var tr = e.closest('tr');
	tr.addClass('HighlightDelete');
	var soid = tr.prop('id').replace('tr-', '');
	var name = tr.attr('name');
	var msg = 'Are you sure you want to delete the record for ' + name + '?';
	if (name == undefined) {
		msg = 'Are you sure you want to delete this record?';
	}
	if (confirm(msg)) {
		var data = "{ soid: '" + soid + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/" + method,
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#tr-" + soid).remove();
			$("#trDetails-" + soid).remove();
		});
	} else {
		tr.removeClass('HighlightDelete');
	}
}

function expandAll(colCount, url) {
	var table = $("#List");
	if (table.length == 0)
		return;
	table.find('tr').each(function () {
		var tr = $(this);
		var soid = tr.prop('id').replace('tr-', '');
		if (soid.length > 0) {
			tr.after(trDetails.replace('soid', soid).replace('soid', soid).replace('tdCount', tr.find('td').length - colCount));
			$("#tdDetails-" + soid).load(url + soid);
		}
	});
}

function toggleTab(e) {
	$(".Tab").removeClass('Selected');
	$(e).addClass('Selected');
	var index = $(e).index();
	$(".Panel").hide();
	$(".Panel").removeClass('Selected');
	var pnl = $(".Panel")[index];
	$(pnl).show();
	$(pnl).addClass('Selected');
}

function Toggle(button, soid) {
	if ($(button).hasClass("Expanded")) {
		$(button).removeClass("Expanded").addClass("Collapsed");
		collapse(soid);
	} else {
		$(button).removeClass("Collapsed").addClass("Expanded");
		expand(soid);
	}
}

function hidePopups() {
	$(".Popup").hide();
	$(".PopupCentered").hide();
	$(".Modal").hide();
}

function showError(message) {
	$("#errorMessage").html(message.replace('maroon', 'white'));
	$("#errorBox").show();
}

function hideError() {
	$("#errorBox").hide();
}

function toggleUpdates() {
	var panel = $("#UpdatePanel");
	if (panel.height() < 40) {
		panel.height(200);
	} else {
		panel.height(20);
	}
}

function displayUpdate(update) {
	$("#Updates").prepend("<div class='Update'>" + update + "</div>");
}

function closeDetails(soid) {
	$("#rowDetails-" + soid).hide();
}

function showPopup() {
	$("#PopupContainer").show();
	$("#PopupModal").show();
}

function hidePopup() {
	$("#PopupContainer").hide();
	$("#PopupModal").hide();
}

function voidDate(objectName, fieldName, soid) {
	var data = "{ objectName: '" + objectName + "', fieldName: '" + fieldName + "', soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/VoidDate",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		var i = $("#" + fieldName + "-" + soid)
		i.val('');
		var widgetType = i.parent().prop('tagName');
		if (widgetType == 'DIV') {
			var div = i.closest('.Field');
			feedback = div.children('.Feedback');
			if (feedback.length == 0) {
				div.append("<div class='Feedback'></div>");
				feedback = div.children('.Feedback');
			}
		}
		if (feedback.html().indexOf('InFormSuccess') < 0) {
			feedback.append('<div class="InFormSuccess"></div>');
		}
		var outcome = feedback.children('.InFormSuccess');
		outcome.fadeIn(300).delay(1000).fadeOut(200);
	});
}

function process(id, value) {
	var i = $("#" + id);
	var pageName = i.closest('.Editable').prop('id');
	if (pageName == null) {
		pageName = document.location.pathname;
	}
	var data = "{ pageName: '" + pageName + "', fieldName: '" + id + "', data: '" + escape(value) + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Update",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			if (result.data == null) {
				displayUpdate(result.message);
			} else {
				displayUpdate(result.data);
				var type = i.prop("type");
				if (type == "select-one") {
					//i.val(result.data.Data);
				} else {
					i.val(result.data.Display);
				}
				if (result.data.Changed) {
					var widgetType = i.parent().prop('tagName');
					var feedback;
					var td = $("#td" + id);
					if (td.length > 0) {
						td.text(result.data.Display);
					}
					if (widgetType == 'TD') {
						var tr = i.closest('tr');
						feedback = tr.children('.Feedback');
						if (feedback.length == 0) {
							tr.append("<td class='Feedback'></td>");
							feedback = tr.children('.Feedback');
						}
					}
					if (widgetType == 'DIV') {
						var div = i.closest('.Field');
						feedback = div.children('.Feedback');
						if (feedback.length == 0) {
							div.append("<div class='Feedback'></div>");
							feedback = div.children('.Feedback');
						}
					}
					if (feedback.html().indexOf('InFormSuccess') < 0) {
						feedback.append('<div class="InFormSuccess"></div>');
					}
					var outcome = feedback.children('.InFormSuccess');
					outcome.fadeIn(300).delay(1000).fadeOut(200);
					customPostProcessing(result.data);
				}
			}
		} else {
			document.location = result.data;
		}
	});
	request.error(function (xhr, ajaxOptions, thrownError) {
		showError(xhr.responseText);
	});
};

function customPostProcessing() {
}

function toggleCheckbox(e) {
	var area = e.closest('.CheckBoxArea');
	var checkbox = area.find('input');
	var checked = checkbox.prop('checked');
	checkbox.prop('checked', !checked);
}

function logoutAdmin() {
	sessionStorage.clear();
	window.location.replace('/Credentials/Login');
}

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
