var columnToSort = "Id";
var sortDescending = false;

async function loadReport(selectedCourseId, selectedClassName) {
    var response = await fetch("/RegistrationReports/Filter" +
        "?selectedCourseId=" + encodeURIComponent(selectedCourseId) +
        "&selectedClassName=" + encodeURIComponent(selectedClassName) +
        "&columnToSort=" + encodeURIComponent(columnToSort) +
        "&sortDescending=" + sortDescending);

    if (response.ok) {
        document.getElementById("registrationReport").innerHTML = await response.text();
    }
}

document.getElementById("registrationReport").addEventListener("change", function (event) {
    if (event.target.id == "selectedCourseId") {
        loadReport(event.target.value, "");
    }
    else if (event.target.id == "selectedClassName") {
        loadReport(document.getElementById("selectedCourseId").value, event.target.value);
    }
});

document.getElementById("registrationReport").addEventListener("click", function (event) {
    var sortButton = event.target.closest("button.table-sort");

    if (sortButton != null) {

        if (columnToSort == sortButton.value) {
            sortDescending = !sortDescending;
        }
        else {
            columnToSort = sortButton.value;
            sortDescending = false;
        }

        loadReport(
            document.getElementById("selectedCourseId").value,
            document.getElementById("selectedClassName").value
        );
    }

    var viewButton = event.target.closest("button.report-view-btn");

    if (viewButton != null) {
        loadClassRegistrations(viewButton.dataset.classId);
    }
});

async function loadClassRegistrations(classId) {
    var response = await fetch("/RegistrationReports/Details?classId=" + encodeURIComponent(classId))

    if (response.ok) {
        document.getElementById("classRegistrationsBody").innerHTML = await response.text();

        var modalElement = document.getElementById("classRegistrationsModal");
        var modal = tabler.Modal.getOrCreateInstance(modalElement);

        modal.show();
    }
}