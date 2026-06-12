$(document).ready(function () {
	$(document).on('click', '.Tabs .Tab', function () { toggleTab($(this)); });
	var soid = $("#NominationSoid").val();
	$("#Panel0").load('/Nomination/NomineeView/' + soid);
	$("#Panel1").load('/Nomination/ApplicationView/' + soid);
	$("#Panel2").load('/Nomination/ApplicationSelf/' + soid);
	$("#Panel3").load('/Nomination/ApplicationParents/' + soid);
	$("#Panel4").load('/Nomination/ApplicationDependents/' + soid);
	$(document).on('click', '.Tabs .Button', function () { toggleTab($(this)); });
});

function submitNomination(nomineeSoid) {
	$("#ErrorMessage").text('');
	var errorMessage = "";
	if ($("#NameFirst-" + nomineeSoid).val().length == 0) { errorMessage += 'First Name, '; }
	if ($("#NameLast-" + nomineeSoid).val().length == 0) { errorMessage += 'Last Name, '; }
	if ($("#AddrStreet-" + nomineeSoid).val().length == 0) { errorMessage += 'Street, '; }
	if ($("#AddrCity-" + nomineeSoid).val().length == 0) { errorMessage += 'City, '; }
	if ($("#AddrZip-" + nomineeSoid).val().length == 0) { errorMessage += 'Zip Code, '; }
	if ($("#PhoneNumber-" + nomineeSoid).val().length == 0) { errorMessage += 'Phone Number, '; }
	if ($("#EmailAddress-" + nomineeSoid).val().length == 0) { errorMessage += 'Email Address, '; }
	//if (parseFloat($("#GPANonWeighted-" + nomineeSoid).val()) == 0) { errorMessage += 'GPA weighted, '; }
	//if (parseFloat($("#GPAWeighted-" + nomineeSoid).val()) == 0) { errorMessage += 'GPA non-weighted, '; }
	//if (parseInt($("#SATCriticalReading-" + nomineeSoid).val()) == 0) { errorMessage += 'SAT Critical Reading, '; }
	//if (parseInt($("#SATMath-" + nomineeSoid).val()) == 0) { errorMessage += 'SAT Math, '; }
	//if (parseInt($("#SATWriting-" + nomineeSoid).val()) == 0) { errorMessage += 'SAT Writing, '; }
	//if (parseInt($("#SATTotal-" + nomineeSoid).val()) == 0) { errorMessage += 'SAT Total, '; }
	if ($("#RecommendedBy-" + nomineeSoid).val().length == 0) { errorMessage += 'Recommended By, '; }
	if ($("#CounselorPhoneNumber-" + nomineeSoid).val().length == 0) { errorMessage += 'Counselor Phone, '; }
	if ($("#SchoolTitle-" + nomineeSoid).val().length == 0) { errorMessage += 'School Title, '; }
	if (errorMessage.length > 0) {
		errorMessage = 'You must fill the data for the following fields: ' + errorMessage;
		errorMessage = errorMessage.substring(0, errorMessage.length - 2);
		$("#ErrorMessage").text(errorMessage);
		$("#ErrorMessage").show();
		return;
	}
	var data = "{ soid: '" + nomineeSoid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SubmitNomination",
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

function deleteNomination() {
	var soid = $("#NominationSoid").val();
	msg = 'Are you sure you want to delete this record?';
	if (confirm(msg)) {
		var data = "{ soid: '" + soid + "' }";
		var request = $.ajax({
			type: "POST",
			url: "/Ajax/DeleteNomination",
			contentType: "application/json",
			data: data,
			dataType: "json"
		});
		request.done(function (result) {
			window.location = '/Nomination/Nominations';
		});
	}
}

function accessNomination(schoolSoid) {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/LogoutSchool",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.open('/School?soid=' + schoolSoid, 'Nomination');
	});
}

function revertNomination() {
	var soid = $("#NominationSoid").val();
	var data = "{ soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/RevertNomination",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}

function copyToApplication() {
	var soid = $("#NominationSoid").val();
	var data = "{ nominationSoid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/CopyToApplication",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = "/School?soid=" + schoolSoid;
	});
}
