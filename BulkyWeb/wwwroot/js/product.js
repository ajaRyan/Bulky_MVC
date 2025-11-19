$(document).ready(function () {
    loadDataTable();
});




function loadDataTable() {
    DataTable = $('#tblData').DataTable({

        ajax: {
            url: '/admin/product/getall',
            "type": 'GET',
            "datatype": 'json'
        },
        columns: [
            { data: 'title', "width": "30%" },
            { data: 'author', "width": "10%" },
            { data: 'isbn', "width": "10%" },
            { data: 'listPrice', "width": "10%" },
            { data: 'category.name', "width": "10%" },
            {
                data: "id",
                "render": function (data) {
                    return;
                    `<div class="w-75 btn-group" role="group">
                        <a href="/Admin/Product/Upsert?id=${data}" class="btn btn-primary mx-2">
                            <i class="bi bi-pencil">Update</i> 
                        </a>
                        <a href="/Admin/Product/Delete?id=${data}" class="btn btn-danger mx-2">
                            <i class="bi bi-trash-fill">Delete</i> 
                        </a>
                    </div>`
                },
                "width": "25%"
            }
        ]
    });
}
