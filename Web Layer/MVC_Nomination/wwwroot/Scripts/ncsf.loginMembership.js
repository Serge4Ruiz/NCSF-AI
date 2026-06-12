$(document).ready(function () {
	$("#UserName").focus();
	$("#UserName").keyup(function (e) {
		$("#ErrorMessage").text('');
		$("#Password").val('');
	});
	$("#Password").keyup(function (e) {
		$("#ErrorMessage").text('');
		if (e.keyCode == 13) {
			login();
		}
	});
	$("#BtnLogin").click(function () { login(); });
});

function login() {
	$("#ErrorMessage").text('');
	$("#Wait").html(hourglass.replace('loading', 'retrieving your information'));
	$("#BtnLogin").removeClass('BtnActive');
	$("#BtnLogin").unbind('click');
	var userName = $("#UserName").val();
	var password = $("#Password").val();
	var data = "{ userName: '" + userName + "', password: '" + password + "' }";
		var request = $.ajax({
		type: "POST",
		url: "/Ajax/LoginMembership",
		contentType: "application/json",
		data: data,
		dataType: "json"
	});
	request.done(function (result) {
		if (result.ok) {
			window.location = "/Membership/";
		} else {
			$("#Wait").html('');
			$("#ErrorMessage").text('Invalid Credentials');
			$("#BtnLogin").click(function () { login(); });
			$("#BtnLogin").addClass('BtnActive');
		}
	});
}
