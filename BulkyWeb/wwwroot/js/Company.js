var datatable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    datatable = $('#tblData').DataTable({
        ajax: {
            url: '/admin/company/getall',
            type: 'GET',
            datatype: 'json'
        },
        columns: [
            { data: 'name', width: "14%" },
            { data: 'alamat', width: "14%" },
            { data: 'kota', width: "14%" },
            { data: 'provinsi', width: "14%" },
            { data: 'kodePos', width: "10%" },
            { data: 'phoneNumber', width: "10%" },
            {
                data: 'id',
                render: function (data) {
                    return `<div class="w-75 btn-group" role="group">
                    <a href="/Admin/Company/Upsert?id=${data}" class="btn btn-primary mx-2">
                        <i class="bi bi-pencil">Update</i> 
                    </a>
                    <a onClick="Delete('/Admin/Company/Delete?id=${data}')" class="btn btn-danger mx-2">
                        <i class="bi bi-trash-fill">Delete</i> 
                    </a>
                </div>`;

                },
                width: "22%"
            }
        ]
    });
}

function Delete(url) {
    const swalWithBootstrapButtons = Swal.mixin({
        customClass: {
            confirmButton: "btn btn-success",
            cancelButton: "btn btn-danger"
        },
        buttonsStyling: false
    });
    swalWithBootstrapButtons.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!",
        cancelButtonText: "No, cancel!",
        reverseButtons: true
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: "DELETE",

            });

            swalWithBootstrapButtons.fire({
                title: "Deleted!",
                text: "Your file has been deleted.",
                icon: "success"
            });
            datatable.ajax.reload();
        } else if (
            /* Read more about handling dismissals below */
            result.dismiss === Swal.DismissReason.cancel
        ) {
            swalWithBootstrapButtons.fire({
                title: "Cancelled",
                text: "Your imaginary file is safe :)",
                icon: "error"
            });
        }
    });
}



