$(document).ready(function () {
	$("#RightBar").hide();
	$(document).on('click', '.Status', function() { toggleStatus($(this)); });
});

function toggleStatus(e) {
	var table = e.closest('table');
	var method = table.attr('method');
	var tr = e.closest('tr');
	var soid = tr.prop('id').replace("tr-", "");
	var status = e.text();
	tr.find('.Status')
		.removeClass('StatusApproved')
		.removeClass('StatusPending')
		.removeClass('StatusRejected')
		.removeClass('StatusAlternate')
		.removeClass('StatusUnderachiever')
		.removeClass('StatusDeclined')
		.removeClass('StatusNotConsidered');
	var data = "{ soid: '" + soid + "', status: '" + status + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Toggle" + method + "Status",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		e.addClass("Status" + status.replace(" ", ""));
		$("#Sum-Approved").text(result.data.Approved.toString());
		$("#Sum-Pending").text(result.data.Pending);
		$("#Sum-Rejected").text(result.data.Rejected);
		$("#Sum-Alternate").text(result.data.Alternate);
		$("#Sum-Underachiever").text(result.data.Underachiever);
		$("#Sum-Declined").text(result.data.Declined);
		$("#Sum-NotConsidered").text(result.data.NotConsidered);
	});
}

function resetStatus() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ResetApplicantStatus",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Sum-Approved").text(result.data.Approved.toString());
		$("#Sum-Pending").text(result.data.Pending);
		$("#Sum-Rejected").text(result.data.Rejected);
		$("#Sum-Alternate").text(result.data.Alternate);
		$("#Sum-Underachiever").text(result.data.Underachiever);
		$("#Sum-Declined").text(result.data.Declined);
		$("#Sum-NotConsidered").text(result.data.NotConsidered);
		window.location = window.location;
	});
}
