var switchSlots = function () {
	$("#ErrorMessage").text('');
	var slot1 = $("#Slot1").val();
	var slot2 = $("#Slot2").val();
	var data = "{ slot1: " + slot1 + ", slot2: " + slot2 + " }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SwitchSlots",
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

var resynch = function () {
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/Resynch",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		window.location = window.location;
	});
}
