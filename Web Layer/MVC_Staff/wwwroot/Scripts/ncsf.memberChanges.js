$(document).ready(function () {
	$(document).on('click', '.Archive', function () { archive($(this)); });
});

function archive(e) {
	var li = e.closest('li');
	var soid = li.prop('id');
	var data = "{ soid: '" + soid + "' }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Archive",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			li.remove();
		} else {
			$("#ErrorMessage").text(result.message);
		}
	});
}
