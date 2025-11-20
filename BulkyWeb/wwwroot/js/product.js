var datatable;
//Method dari cdn yang berfungsi menciptakan table otomatis lewat API
$(document).ready(function () {
    loadDataTable();
});

//LoadTable lewat cdn alias Table API dan otomatis tersusun
//Menambahkan/Modifikasi method load table CDN
function loadDataTable() {
    datatable = $('#tblData').DataTable({
        ajax: {
            //Bearti data didapatkan dari path tersebut
            //berada di admin view, Controller product, dan method product
            url: '/admin/product/getall',
            type: 'GET',
            datatype: 'json'
        },
        //Menambahkan kolum yang di inginkan
        //Jumlah columns tidak bisa melebihi <th> di page tujuan menggunakan nya
        columns: [
            { data: 'title', width: "30%" },
            { data: 'author', width: "10%" },
            { data: 'isbn', width: "10%" },
            { data: 'listPrice', width: "10%" },
            { data: 'category.name', width: "10%" },
            {
                //menciptakan button di columns
                data: "id",
                render: function (data) {
                    return `<div class="w-75 btn-group" role="group">
                        <a href="/Admin/Product/Upsert?id=${data}" class="btn btn-primary mx-2">
                            <i class="bi bi-pencil">Update</i> 
                        </a>
                        <a onClick="Delete('/Admin/Product/Delete?id=${data}')" class="btn btn-danger mx-2">
                            <i class="bi bi-trash-fill">Delete</i> 
                        </a>
                    </div>`;
                },
                width: "25%"
            }
        ]
    });
}
//Method tamabahan Json
//Notification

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
//function Delete(url) {
//    Swal.fire({
//        title: "Are you sure?",
//        text: "You won't be able to revert this!",
//        icon: "warning",
//        showCancelButton: true,
//        confirmButtonColor: "#3085d6",
//        cancelButtonColor: "#d33",
//        confirmButtonText: "Yes, delete it!"
//    }).then((result) => {
//        if (result.isConfirmed) {
//            $.ajax({
//                url: url,
//                type: "DELETE",
//                success: function (data) {
//                    datatable.ajax.reload();
//                    toastr.success(data.message)
//                }
//            });
//        }
//    });
//}
