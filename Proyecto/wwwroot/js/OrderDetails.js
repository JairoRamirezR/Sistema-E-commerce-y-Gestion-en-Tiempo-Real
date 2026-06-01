var orderDetailsDataTable;

function loadOrderDetailsDataTable(orderId) {
    orderDetailsDataTable = $('#tblOrderDetails').DataTable({
        "ajax": {
            "url": `/Admin/OrderManager/GetOrderDetails?orderId=${orderId}`,
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { "data": "dishName", "width": "50%" },
            { "data": "quantity", "width": "25%" },
            {
                "data": "unitPrice",
                "width": "25%",
                "render": function (data) {
                    return data.toLocaleString('es-CR', { style: 'currency', currency: 'CRC' });
                }
            }
        ],
    });
}