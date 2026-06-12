$(document).ready(function () {
	$(document).on('click', '.Tabs .Tab', function () { toggleTab($(this)); });
	$(document).on('keyup', '.Cost', function () { compute(); });
});

var compute = function () {
	var mpg = $("#MPG").val();
	var fuelPrice = parseFloat($("#FuelPrice").val());
	var distance = parseFloat($(".Distance").val());
	var travel = parseFloat($(".Travel").val());
	var tolls = parseFloat($(".Tolls").val());
	var hotel = parseFloat($(".Hotel").val());
	var travel = parseFloat(fuelPrice / mpg * distance * 2);
	var payment = parseFloat(travel + tolls + hotel);
	$(".Travel").val(travel.toFixed(2));
	$(".Payment").val(payment.toFixed(2));
}
