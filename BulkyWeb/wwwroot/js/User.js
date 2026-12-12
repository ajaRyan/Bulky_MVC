var datatable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    datatable = $('#tblData').DataTable({
        ajax: {
            url: '/Admin/UserManagement/GetAll',
            type: 'GET',
            datatype: 'json'
        },
        columns: [
            { data: 'fullName', width: "14%" },
            { data: 'email', width: "14%" },
            { data: 'phoneNumber', width: "14%" },
            { data: 'company.name', width: "14%" },
            { data: 'role', width: "10%" },
            {
                data: null,
                render: function (data) {
                    var today = new Date().getTime();
                    var lockoutEnd = data.lockoutEnd ? new Date(data.lockoutEnd).getTime() : 0;

                    if (lockoutEnd > today) {
                        // User is currently locked out -> show Unlock + Permission
                        return `<div class="text-center">
                                  <a href="javascript:void(0)" onclick="lockUnlockUser('${data.id}')" class="btn btn-success text-white" style="cursor:pointer; width:100px;">
                                        <i class="bi bi-unlock-fill"></i> Unlock
                                  </a>
                                  <a href="/Admin/UserManagement/ManageUserRole?Userid=${encodeURIComponent(data.id)}" class="btn btn-primary text-white" style="cursor:pointer; width:105px;">
                                        <i class="bi bi-pencil-square"></i> Permission
                                  </a>
                                </div>`;
                    } else {
                        // User is not locked out -> show Lock + Permission
                        return `<div class="text-center">
                                    <a href="javascript:void(0)" onclick="lockUnlockUser('${data.id}')" class="btn btn-danger text-white" style="cursor:pointer; width:100px;">
                                        <i class="bi bi-lock-fill"></i> Lock
                                    </a>
                                    <a href="/Admin/UserManagement/ManageUserRole?Userid=${encodeURIComponent(data.id)}" class="btn btn-primary text-white" style="cursor:pointer; width:105px;">
                                        <i class="bi bi-pencil-square"></i> Permission
                                    </a>
                                </div>`;
                    }
                },
                width: "22%"
            }
        ]
    });
}

function lockUnlockUser(id) {
    $.ajax({
        type: 'POST',
        url: '/Admin/UserManagement/LockUnlock',
        data: JSON.stringify(id),
        contentType: 'application/json',
        success: function (data) {
            if (data && data.success) {
                toastr.success(data.message);
                datatable.ajax.reload();
            } else {
                toastr.error((data && data.message) || 'Operation failed');
            }
        },
        error: function (xhr, status, error) {
            toastr.error('An error occurred: ' + (error || status));
        }
    });
}


