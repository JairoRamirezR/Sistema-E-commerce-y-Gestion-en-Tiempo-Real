var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        ajax: {
            "url": "/Customer/Home/GetAll"
        },
        "columns": [
            { "data": "name", "width": "40%" },
            { "data": "price", "width": "35%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <a href="/Customer/Home/Details/${data}" class="btn btn-primary d-block mb-2">
                             <i class="bi bi-info-circle"></i> Details
                        </a>
                    `;
                },
                "width": "25%"
            }
        ]
    });
}