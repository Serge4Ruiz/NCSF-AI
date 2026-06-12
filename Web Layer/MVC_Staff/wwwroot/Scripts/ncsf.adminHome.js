var nominationLimit1 = 0;
var nominationLimit2 = 0;
var nominationMax = 0;
var optionsNominations;
var dataNominations;
var chartNominations;
var applicationLimit1 = 0;
var applicationLimit2 = 0;
var applicationMax = 0;
var optionsApplications;
var dataApplications;
var chartApplications;
var optionsSelections;
var dataSelections;
var chartSelections;

$(document).ready(function () {
	$("#NavHome").addClass('Selected');
});

google.load("visualization", "1", { packages: ["gauge"] });
google.load("visualization", "1", { packages: ["corechart"] });
google.setOnLoadCallback(drawChart);

function drawChart() {
	// Nomination
	dataNominations = google.visualization.arrayToDataTable([['Label', 'Value'], ['Nominations', 0]]);
	optionsNominations = { width: 200, height: 200, greenFrom: 0, max: 100, minorTicks: 5 };
	chartNominations = new google.visualization.Gauge(document.getElementById('ChartNominations'));
	chartNominations.draw(dataNominations, optionsNominations);
	// Application
	dataApplications = google.visualization.arrayToDataTable([['Label', 'Value'], ['Applications', 0]]);
	optionsApplications = { width: 200, height: 200, greenFrom: 0, max: 100, minorTicks: 5 };
	chartApplications = new google.visualization.Gauge(document.getElementById('ChartApplications'));
	chartApplications.draw(dataApplications, optionsApplications);
	// Selection
	dataSelections = google.visualization.arrayToDataTable([['Label', 'Value'], ['Selections', 0]]);
	optionsSelections = { width: 400, height: 200, title: "Selection", bar: { groupWidth: "95%" }, legend: { position: "none" }, hAxis: { minValue: "0" } };
	chartSelections = new google.visualization.BarChart(document.getElementById('ChartSelections'));
	chartSelections.draw(dataSelections, optionsSelections);
	// get the data
	getMetrics();
}

function getMetrics() {
	getNominationMetrics();
	getApplicationMetrics();
	getSelectionMetrics();
}

function getNominationMetrics() {
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/NominationMetrics",
		contentType: "application/json",
		data: "{ }",
		dataType: "json"
	});
	request.done(function (result) {
		nominationLimit1 = result.data.GreenSize;
		nominationLimit2 = result.data.GreenSize + result.data.YellowSize;
		nominationMax = result.data.GreenSize + result.data.YellowSize + result.data.RedSize;
		dataNominations.setValue(0, 1, nominationLimit1);
		optionsNominations.max = nominationMax;
		optionsNominations.greenTo = nominationLimit1;
		optionsNominations.yellowFrom = nominationLimit1;
		optionsNominations.yellowTo = nominationLimit2;
		optionsNominations.redFrom = nominationLimit2;
		optionsNominations.redTo = nominationMax;
		chartNominations.draw(dataNominations, optionsNominations);
	});
}

function getApplicationMetrics() {
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/ApplicationMetrics",
		contentType: "application/json",
		data: "{ }",
		dataType: "json"
	});
	request.done(function (result) {
		applicationLimit1 = result.data.GreenSize;
		applicationLimit2 = result.data.GreenSize + result.data.YellowSize;
		applicationMax = result.data.GreenSize + result.data.YellowSize + result.data.RedSize;
		dataApplications.setValue(0, 1, applicationLimit1);
		optionsApplications.max = applicationMax;
		optionsApplications.greenTo = applicationLimit1;
		optionsApplications.yellowFrom = applicationLimit1;
		optionsApplications.yellowTo = applicationLimit2;
		optionsApplications.redFrom = applicationLimit2;
		optionsApplications.redTo = applicationMax;
		chartApplications.draw(dataApplications, optionsApplications);
	});
}

function getSelectionMetrics() {
	var request = $.ajax({
		type: "POST",
		url: "/Ajax/SelectionMetrics",
		contentType: "application/json",
		data: "{ }",
		dataType: "json"
	});
	request.done(function (result) {
		var data = google.visualization.arrayToDataTable([
			["Status", "Count", { role: "style"}],
			["Approved", result.data.Approved, "#008000"],
			["Pending", result.data.Pending, "#9900ff"],
			["Rejected", result.data.Rejected, "#ff0000"],
			["Alternate", result.data.Alternate, "#ffff00"],
			["Underachiever", result.data.Underachiever, "#ffa500"],
			["Declined", result.data.Declined, "#808080"],
			["Not Considered", result.data.NotConsidered, "#808000"]
		]);
		var view = new google.visualization.DataView(data);
		view.setColumns([0, 1, { calc: "stringify", sourceColumn: 1, type: "string", role: "annotation" }, 2]);
		//optionsSelections = {};
		chartSelections.draw(view, optionsSelections);
	});
}
