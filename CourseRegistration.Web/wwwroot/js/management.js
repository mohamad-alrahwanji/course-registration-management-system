function initializeManagement(searchUrl, tableId) {

    var columnToSort = "Id";
    var sortDescending = false;

    async function loadUsers(pageNumber) {
        var searchText = document.getElementById("searchText").value;
        var pageSizeInput = document.getElementById("pageSize");
        var pageSize = parseInt(pageSizeInput.value, 10);

        if (isNaN(pageSize)) {
            pageSize = 10;
        }

        if (pageSize < 1) {
            pageSize = 1;
        }
        else if (pageSize > 100) {
            pageSize = 100;
        }

        pageSizeInput.value = pageSize;

        var response = await fetch(searchUrl + "?SearchText=" + encodeURIComponent(searchText) +
            "&PageNumber=" + pageNumber +
            "&PageSize=" + encodeURIComponent(pageSize) +
            "&ColumnToSort=" + encodeURIComponent(columnToSort) +
            "&SortDescending=" + sortDescending);

        if (response.ok) {
            document.getElementById(tableId).innerHTML = await response.text();
        }
    }

    document.getElementById("searchText").addEventListener("input", function () {
        loadUsers(1);
    });

    document.getElementById("pageSize").addEventListener("change", function () {
        loadUsers(1);
    });

    document.getElementById(tableId).addEventListener("click", function (event) {
        var pageButton = event.target.closest("button.page-link");

        if (pageButton != null) {
            loadUsers(pageButton.value);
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

            loadUsers(1);
        }
    });
}

