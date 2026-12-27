function initializeManagement(searchUrl, tableId) {

    var columnToSort = document.getElementById("columnToSort").value;
    var sortDescending = document.getElementById("sortDescending").value === "True";

    async function loadTable(pageNumber) {
        var searchInput = document.getElementById("searchText");
        var searchText = searchInput != null ? searchInput.value : "";
        var pageSizeInput = document.getElementById("pageSize");
        var pageSize = pageSizeInput != null ? parseInt(pageSizeInput.value, 10) : 10;

        if (isNaN(pageSize)) {
            pageSize = 10;
        }

        if (pageSize < 1) {
            pageSize = 1;
        }
        else if (pageSize > 100) {
            pageSize = 100;
        }

        if (pageSizeInput != null) {
            pageSizeInput.value = pageSize;
        }

        var response = await fetch(searchUrl + "?SearchText=" + encodeURIComponent(searchText) +
            "&PageNumber=" + pageNumber +
            "&PageSize=" + encodeURIComponent(pageSize) +
            "&ColumnToSort=" + encodeURIComponent(columnToSort) +
            "&SortDescending=" + sortDescending);

        if (response.ok) {
            document.getElementById(tableId).innerHTML = await response.text();
        }
    }

    var searchInput = document.getElementById("searchText");

    if (searchInput != null) {
        searchInput.addEventListener("input", function () {
            loadTable(1);
        });
    }

    var pageSizeInput = document.getElementById("pageSize");

    if (pageSizeInput != null) {
        pageSizeInput.addEventListener("change", function () {
            loadTable(1);
        });
    }

    document.getElementById(tableId).addEventListener("click", function (event) {
        var pageButton = event.target.closest("button.page-link");

        if (pageButton != null) {
            loadTable(pageButton.value);
        }

        var sortButton = event.target.closest("button.table-sort");

        if (sortButton != null) {
            if (columnToSort == sortButton.value) {
                sortDescending = !sortDescending;
            }
            else {
                columnToSort = sortButton.value;
                sortDescending = false;
            }

            loadTable(1);
        }
    });
}

