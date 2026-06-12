$(document).ready(function () {
	$(document).on('click', '.glyphicon-remove', function () { deleteInterviewer($(this)); });
	$("#Members li").draggable({
		appendTo: "body",
		helper: "clone"
	});
	$("#Teams ul").droppable({
		activeClass: "ui-state-default",
		hoverClass: "ui-state-hover",
		accept: ":not(.ui-sortable-helper)",
		drop: function (event, ui) {
			$(this).find(".placeholder").remove();
			var interviewer = $("<li></li>").text(ui.draggable.text()).appendTo(this);
			addInterviewer(ui.draggable, interviewer);
		}
	}).sortable({
		items: "li:not(.placeholder)",
		sort: function () {
			// gets added unintentionally by droppable interacting with sortable
			// using connectWithSortable fixes this, but doesn't allow you to customize active/hoverClass options
			$(this).removeClass("ui-state-default");
		}
	});
});

function addInterviewer(e, interviewer) {
	var memberName = e.text();
	var memberSoid = e.prop('id');
	var isTrustee = e.hasClass('Trustee');
	var isAdvisor = e.hasClass('Advisor');
	var teamSoid = interviewer.closest('ul').prop('id');
	$("#SuccessMessage").text('');
	$("#ErrorMessage").text('');
	var data = JSON.stringify({ interviewTeamSoid: teamSoid, memberSoid: memberSoid, memberName: memberName, isTrustee: isTrustee, isAdvisor: isAdvisor });
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddInterviewer",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#SuccessMessage").text(result.message);
			interviewer.prop('id', memberSoid);
			interviewer.attr('class', e.attr('class'));
			interviewer.append(" <span class='glyphicon glyphicon-remove'></span>");
		} else {
			$("#ErrorMessage").text(result.message);
			interviewer.remove();
		}
	});
}

var deleteInterviewer = function (e) {
	$("#SuccessMessage").text('');
	$("#ErrorMessage").text('');
	var interviewTeamSoid = e.closest('ul').prop('id');
	var interviewerSoid = e.closest('li').prop('id');
	var data = JSON.stringify({ interviewTeamSoid: interviewTeamSoid, interviewerSoid: interviewerSoid });
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/DeleteInterviewer",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			$("#SuccessMessage").text(result.message);
			e.closest('li').remove();
		} else {
			$("#ErrorMessage").text(result.message);
		}
	});
}

