using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Models
{
    // 1. كلاس الفروع
    public class Branch
    {
        public int BranchId { get; set; }
        public string BranchName { get; set; }
        public string ForeignName { get; set; }
        public string Address { get; set; }
        public string EnglishAddress { get; set; }
        public string PhoneNumber { get; set; }
        public string MobileNumber { get; set; }
    }

    // 2. كلاس العملات
    public class Currency
    {
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public decimal ConversionRate { get; set; }
        public decimal ExchangeRate { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }

    // 3. كلاس الوحدات
    public class Unit
    {
        public int UnitId { get; set; }
        public string UnitName { get; set; }
        public string ForeignName { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }

    // 4. كلاس المواقع
    public class Location
    {
        public int LocationId { get; set; }
        public string LocationName { get; set; }
        public string ForeignName { get; set; }
        public int BranchId { get; set; }
        public string ReportPrinterName { get; set; }
        public string PrinterName { get; set; }
        public Branch Branch { get; set; }
    }

    // 5. كلاس وحدات الأصناف
    public class ProductUnit
    {
        public int ProductId { get; set; }
        public int UnitId { get; set; }
        public int UnitSequence { get; set; }
        public int UnitType { get; set; } // 1 رئيسي, 0 فرعي
        public decimal Packing { get; set; }
        public decimal CostPrice { get; set; }
        public decimal SalePrice { get; set; }
        public string Barcode { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }

    // 6. كلاس الأصناف
    public class Product
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ForeignName { get; set; }
        public int ProductType { get; set; } // 0 مجموعة, 1 صنف
        public int LocationId { get; set; }
        public int BranchId { get; set; }
        public List<ProductUnit> ProductUnits { get; set; }
        public Location Location { get; set; }
        public Branch Branch { get; set; }

        public Product()
        {
            ProductUnits = new List<ProductUnit>();
        }
    }

    // 7. كلاس المستودعات
    public class Warehouse
    {
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public string ForeignName { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }

    // 8. كلاس العملاء
    public class Customer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string ForeignName { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }

    public class Invoice
    {
        public int InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public DateTime Date { get; set; }
        public Customer Customer { get; set; }
        public int CustomerId { get; set; }

        // 🔥 هذه الخصائص كانت مفقودة
        public decimal Total { get; set; }
        public decimal Tax { get; set; }
        public decimal Discount { get; set; }
        public decimal NetTotal { get; set; }

        public string Notes { get; set; }
        public int BranchId { get; set; }
        public List<InvoiceDetail> InvoiceDetails { get; set; }

        public Invoice()
        {
            Date = DateTime.Now;
            InvoiceDetails = new List<InvoiceDetail>();
            Total = 0;
            Tax = 0;
            Discount = 0;
            NetTotal = 0;
        }
    }

    public class InvoiceDetail
    {
        public int InvoiceDetailId { get; set; }
        public int InvoiceId { get; set; }
        public int LineNumber { get; set; }
        public int ProductId { get; set; }
        public Product Product { get; set; }
        public string ProductName { get; set; }
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        // 🔥 هذه الخصائص كانت مفقودة
        public decimal Total { get; set; }
        public decimal TaxPercent { get; set; }
        public decimal TaxAmount { get; set; }
        public decimal DiscountPercent { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal NetTotal { get; set; }

        public string UnitName { get; set; }
        public string Notes { get; set; }
        public int BranchId { get; set; }

        public InvoiceDetail()
        {
            TaxPercent = 15; // قيمة افتراضية
            DiscountPercent = 0;
            Total = 0;
            TaxAmount = 0;
            DiscountAmount = 0;
            NetTotal = 0;
        }
    }
}
