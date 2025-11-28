var datatable;
//Method dari cdn yang berfungsi menciptakan table otomatis lewat API
$(document).ready(function () {
    var url = window.location.search;
    if (url.includes("Inprocess")) {
        loadDataTable("Inprocess");
    }
    else {
        if (url.includes("Pending")) {
            loadDataTable("Pending");
        }
        else {
            if (url.includes("Complete")) {
                loadDataTable("Complete");
            }
            else {
                if (url.includes("Aproved")) {
                    loadDataTable("Aproved");
                }
                else {
                    loadDataTable("all");
                }

            }

        }
    }

});



//LoadTable lewat cdn alias Table API dan otomatis tersusun
//Menambahkan/Modifikasi method load table CDN
function loadDataTable(status) {
        datatable = $('#tblData').DataTable({
            ajax: {
                //Bearti data didapatkan dari path tersebut
                //berada di admin view, Controller product, dan method product
                url: '/admin/order/getall?status=' + status,
                type: 'GET',
                datatype: 'json'
            },
            //Menambahkan kolum yang di inginkan
            //Jumlah columns tidak bisa melebihi <th> di page tujuan menggunakan nya
            columns: [
                { data: 'id', width: "13%" },
                { data: 'name', width: "13%" },
                { data: 'phoneNumber', width: "13%" },
                { data: 'applicationUser.email', width: "13%" },
                { data: 'orderStatus', width: "13%" },
                { data: 'orderTotal', width: "13%" },

                {
                    //menciptakan button di columns
                    data: "id",
                    render: function (data) {
                        return `<div class="w-75 btn-group" role="group">
                        <a href="/admin/order/details?id=${data}" class="btn btn-primary mx-2">
                            <i class="bi bi-pencil-square"></i>
                        </a>
                    </div>`;
                    },
                    width: "13%"
                }
            ]
        });
    }