var dataTable;

$(document).ready(function () {
    loadDataTable();

    $('#applyFilters').click(function () {
        dataTable.ajax.reload();
    });

    $('#clearFilters').click(function () {
        $('#clientNameFilter').val('');
        $('#startDate').val('');
        $('#endDate').val('');
        $('#status').val('All');
        dataTable.ajax.reload();
    });
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": {
            "url": "/Admin/OrderManager/GetAll",
            "type": "GET",
            "datatype": "json",
            "data": function (d) {
                d.clientNameFilter = $('#clientNameFilter').val();
                d.startDate = $('#startDate').val();
                d.endDate = $('#endDate').val();
                d.status = $('#status').val();
            }
        },
        "columns": [
            { "data": "orderId", "width": "10%" },
            { "data": "clientFullName", "width": "25%" },
            {
                "data": "orderDate",
                "width": "20%",
                "render": function (data) {
                    let date = new Date(data);
                    let day = String(date.getDate()).padStart(2, '0');
                    let month = String(date.getMonth() + 1).padStart(2, '0');
                    let year = date.getFullYear();
                    let hours = String(date.getHours()).padStart(2, '0');
                    let minutes = String(date.getMinutes()).padStart(2, '0');
                    return `${day}/${month}/${year} ${hours}:${minutes}`;
                }
            },
            { "data": "status", "width": "15%" },
            {
                "data": "orderId",
                "render": function (data, type, row) {
                    let statusOptions = `
                        <option value="On Time" ${row.status === "On Time" ? "selected" : ""}>On Time</option>
                        <option value="Over Time" ${row.status === "Over Time" ? "selected" : ""}>Over Time</option>
                        <option value="Delayed" ${row.status === "Delayed" ? "selected" : ""}>Delayed</option>
                        <option value="Canceled" ${row.status === "Canceled" ? "selected" : ""}>Canceled</option>
                        <option value="Delivered" ${row.status === "Delivered" ? "selected" : ""}>Delivered</option>
                    `;
                    return `
                        <div class="d-flex justify-content-between align-items-center">
                            <select class="form-select form-select-sm me-2" onchange="changeOrderStatus(${data}, this.value)">
                                ${statusOptions}
                            </select>
                            <a href="/Admin/OrderManager/OrderDetails/${data}" class="btn btn-info btn-sm">
                                <i class="bi bi-info-circle"></i> Details
                            </a>
                        </div>
                    `;
                },
                "width": "30%"
            }
        ],
        "processing": true,
        "serverSide": true,
        "filter": true
    });
}

function changeOrderStatus(orderId, newStatus) {
    Swal.fire({
        title: 'Are you sure?',
        text: "Do you want to change the status of this order?",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Yes, change it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                type: "POST",
                url: "/Admin/OrderManager/ChangeOrderStatus",
                data: { orderId: orderId, newStatus: newStatus },
                success: function (response) {
                    if (response.success) {
                        toastr.success(response.message);
                        dataTable.ajax.reload();
                    } else {
                        toastr.error(response.message);
                    }
                },
                error: function (error) {
                    toastr.error("An error occurred while changing the status.");
                    console.log(error);
                }
            });
        } else {
            dataTable.ajax.reload(null, false);
        }
    });
}