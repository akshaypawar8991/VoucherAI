namespace VoucherAI.Models
{
    public class VoucherRecord
    {
        // Common fields
        public int ID { get; set; }
        public int VoucherID { get; set; }
        public string? VoucherDID { get; set; }
        public DateTime? VoucherDate { get; set; }
        public string? VoucherName { get; set; }
        public string? VoucherStatus { get; set; }
        public string? DocumentStatus { get; set; }
        public string? CompanyName { get; set; }

        // Employee fields
        public int EmployeeID { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeGrade { get; set; }
        public string? EmployeeDivision { get; set; }
        public string? EmployeeDepartment { get; set; }
        public string? EmployeeLocation { get; set; }

        // Amount fields
        public string? TotalAmount { get; set; }
        public string? Amount { get; set; }
        public string? BalanceAmount { get; set; }
        public string? AppliedAmount { get; set; }
        public string? AVAppliedAmt { get; set; }
        public string? AccountAmt { get; set; }
        public string? PaymentType { get; set; }

        // Approval fields
        public string? ApprovedName { get; set; }
        public string? ApprovedDate { get; set; }
        public string? CheckedByName { get; set; }
        public string? RejectedRemarks { get; set; }

        // Voucher type specific
        public string? AdvanceTypeName { get; set; }
        public string? ChequeNumber { get; set; }
        public string? Remarks { get; set; }

        // Tour specific
        public DateTime? TourStartdate { get; set; }
        public DateTime? TourEnddate { get; set; }
        public string? TotalTourdays { get; set; }

        // Mobile specific
        public string? MobileNumber { get; set; }
        public string? BillAmount { get; set; }
        public string? BillDescription { get; set; }
        public string? DDL_BillMonths { get; set; }

        // Dates
        public DateTime? VoucherClosedDate { get; set; }
        public string? VoucherSubmittedDate { get; set; }
        public DateTime? CreatedDate { get; set; }

        // Voucher Type label (we add this manually)
        public string? VoucherType { get; set; }
    }
}