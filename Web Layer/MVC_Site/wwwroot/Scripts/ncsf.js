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

function showError(message) {
	$("#errorMessage").html(message.replace('maroon', 'white'));
	$("#errorBox").show();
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
