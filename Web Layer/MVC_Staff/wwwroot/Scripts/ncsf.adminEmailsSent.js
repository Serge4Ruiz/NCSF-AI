function sendOneTimeBonusEmail() {
	$("#Wait").show();
	$("#ResultSuccess").text('').hide();
	$("#ResultError").text('').hide();
	var data = "{ }";
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SendEmailOneTimeBonus",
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
