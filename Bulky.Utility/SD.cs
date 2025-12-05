namespace BulkyBook.Utility
{
    /// <summary>
    /// Membuat Static Details yang dapat diakses di seluruh project
    /// Berfungsi menyimpan data konstan seperti Role user
    /// </summary>
    public static class SD
    {
        public const string Role_Admin = "Admin";
        public const string Role_Employee = "Employee";
        public const string Roole_Cust = "Customer";
        public const string Role_Comp = "Company";

        //Order Status
        public const string StatusPending = "Pending";
        public const string StatusApproved = "Approved";
        public const string InProcess = "Processing";
        public const string Shipped = "Shipped";
        public const string Cancelled = "Cancelled";
        public const string Refunded = "Refunded";

        //Payment Status
        public const string PaymentStatusPending = "Pending";
        public const string PaymentStatusApproved = "Approved";
        public const string PaymentStatusDelayedPayment = "ApprovedForDelayedPayment";
        public const string PaymentStatusRejected = "Rejected";

        //Digunakan untuk menyimpan session cart agar key nya konsisten di seluruh project
        public const string SessionCart = "SessionShoppingCart";

    }
}
