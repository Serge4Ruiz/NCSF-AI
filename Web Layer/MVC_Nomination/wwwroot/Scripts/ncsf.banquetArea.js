$(document).ready(function () {
	$(document).on('click', '.View', function () { showDetail($(this), 2, '/Banquet/Area/'); });
	$(document).on('click', '.Close', function () { closeDetail($(this), 'edit'); });
	$(document).on('click', '.Delete', function () { deleteRecord($(this), 'DeleteBanquetArea'); });
});

function addArea() {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/AddBanquetArea",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}
