var dataTable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        ajax: {
            "url": "/Admin/UserManager/GetAll"
        },
        "columns": [
            { "data": "name", "width": "20%" },
            { "data": "lastName", "width": "20%" },
            { "data": "email", "width": "20%" },
            { "data": "role", "width": "20%" },
            {
                "data": "id",
                "render": function (data) {
                    return `
                        <a href="/Admin/userManager/modify/${data}" class="btn btn-primary d-block mb-2"> 
                            <i class="bi bi-pencil-square"> Edit </i>
                        </a>
                        <a onClick=Delete('${data}') class="btn btn-danger d-block">
                            <i class="bi bi-x-circle"></i> Delete 
                        </a>
                    `;
                },
                "width": "10%"
            }
        ]
    });
}

function Delete(_id) {
    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Yes, delete it!"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: "/Admin/userManager/delete/" + _id,
                type: "DELETE",
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message)
                        dataTable.ajax.reload();
                    }
                    else {
                        toastr.error(data.message)
                    }
                },
                error: function () {
                    toastr.error("Error connecting endpoint")
                }
            });
        }
    });
}