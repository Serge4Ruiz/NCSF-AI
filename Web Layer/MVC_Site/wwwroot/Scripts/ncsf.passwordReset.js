$(document).ready(function () {
});

function reset() {
	$("#ErrorMessage").text('');
	$("#Wait").html(hourglass.replace('loading', 'retrieving your information'));
	$("#BtnSubmit").removeClass('BtnActive');
	$("#BtnSubmit").unbind('click');
	var memberSoid = $("#MemberSoid").val();
	var password = $("#Password").val();
	var data = "{ memberSoid: '" + memberSoid + "', password: '" + password + "' }";
		var request = $.ajax({
		type: "POST",
		url: "/Ajax/PasswordReset",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		$("#Wait").html('');
		if (result.ok) {
			window.location = "/Membership";
		} else {
			$("#ErrorMessage").text('Error setting the password.');
		}
		$("#BtnSubmit").click(function () { submit(); });
		$("#BtnSubmit").addClass('BtnActive');
	});
}
