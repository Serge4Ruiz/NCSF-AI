var totalLength = 0;

$(document).ready(function () {
	computeTotalLength();
	$(document).on('click', '.Tabs .Tab', function () { toggleTab($(this)); });
	$(document).on('keyup', '.Length', function (event) { computeTotalLength($(this)); });
	$(document).on('keypress', '.Length', function (event) { limitTotalLength($(this), event); });
	$(document).on('focus', '.Length', function () { showTotalLength(); });
	$(document).on('blur', '.Length', function () { hideTotalLength(); });

	$(document).on('focus', '.Editable input:text', function () { showInstructions($(this)); });
	$(document).on('focus', '.Editable input:checkbox', function () { showInstructions($(this)); });
	$(document).on('focus', '.Editable input:radio', function () { showInstructions($(this)); });
	$(document).on('focus', '.Editable select', function () { showInstructions($(this)); });
	$(document).on('focus', '.Editable textarea', function () { showInstructions($(this)); });
	$(document).on('blur', '.Editable input:text', function () { hideInstructions(); });
	$(document).on('blur', '.Editable input:checkbox', function () { hideInstructions(); });
	$(document).on('blur', '.Editable input:radio', function () { hideInstructions(); });
	$(document).on('blur', '.Editable select', function () { hideInstructions(); });
	$(document).on('blur', '.Editable textarea', function () { hideInstructions(); });

	$(document).on('click', '#Dependents .View', function () { showDetail($(this), 2, "/Application/Dependent/") });
	$(document).on('click', '#Dependents .Close', function () { closeDetail($(this), 'edit') });
	$(document).on('click', '#Dependents .Delete', function () { deleteDependent($(this)); });
});

function logout() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutApplicant",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function accessApplication() {
	var applicationSoid = $("#ApplicationSoid").val();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutApplicant",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.open('/Application?soid=' + applicationSoid, 'Application');
	});
}

function showTotalLength() {
	$("#TotalLengthPanel").show();
}

function hideTotalLength() {
	$("#TotalLengthPanel").hide();
}

function showInstructions(e) {
	var field = e.closest('.Field');
	var instructions = field.find('.Instructions').attr('title');
	if (instructions == undefined)
		return;
	$("#InstructionsPanel").show();
	$("#InstructionsText").text(instructions);
}

function hideInstructions() {
	$("#InstructionsPanel").hide();
	$("#InstructionsText").text('');
}

function computeTotalLength(e) {
	if (e != undefined) {
		$("#ThisLength").text(e.val().length);
		$("#ThisTotal").text(e.attr('maxlength'));
	}
	totalLength = 0;
	$(".Length").each(function () {
		totalLength += $(this).val().length;
	});
	$("#TotalLength").text(totalLength);
}

function limitTotalLength(e, event) {
	$("#TotalLengthPanel").removeClass('OverLengthLimit');
	if (event.keyCode == 8 || event.keyCode == 46) {
		computeTotalLength(e);
		return true;
	}
	if (totalLength >= 600) {
		$("#TotalLengthPanel").addClass('OverLengthLimit');
		event.preventDefault();
		return false;
	}
}

function addDependent() {
	var soid = $("#ApplicationSoid").val();
	var data = "{ applicationSoid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddDependent",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#PnlDependents").load("/Application/DependentsPanel");
	});
}

function deleteDependent(e) {
	var tr = e.closest('tr');
	tr.addClass('HighlightDelete');
	var dependentSoid = tr.prop('id').replace('tr-', '');
	msg = 'Are you sure you want to delete this dependent?';
	if (confirm(msg)) {
		var applicationSoid = $("#ApplicationSoid").val();
		var data = "{ applicationSoid: '" + applicationSoid + "', dependentSoid: '" + dependentSoid + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteDependent",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			$("#PnlDependents").load("/Application/DependentsPanel");
		});
	}
}

function submitApplication() {
	var applicationSoid = $("#ApplicationSoid").val();
	var data = "{ applicationSoid: '" + applicationSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SubmitApplication",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}
