using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using POSSystem.Models;

namespace POSSystem.Services
{
    public class InvoiceService
    {
        private static List<Invoice> _invoices = new List<Invoice>();
        private static int _nextInvoiceId = 1;

        // كلاس مساعد للنتيجة بدلاً من ValueTuple
        public class SaveResult
        {
            public Invoice Invoice { get; set; }
            public bool IsSuccess { get; set; }
        }

        // 1. دالة الحفظ/التعديل
        public SaveResult SaveInvoice(Invoice invoice, int operationType)
        {
            try
            {
                if (operationType == 0) // جديد
                {
                    invoice.InvoiceId = _nextInvoiceId++;
                    invoice.Date = DateTime.Now;
                    _invoices.Add(invoice);
                }
                else if (operationType == 1) // تعديل
                {
                    var existingInvoice = _invoices.FirstOrDefault(i => i.InvoiceId == invoice.InvoiceId);
                    if (existingInvoice != null)
                    {
                        _invoices.Remove(existingInvoice);
                        _invoices.Add(invoice);
                    }
                    else
                    {
                        return new SaveResult { Invoice = null, IsSuccess = false };
                    }
                }

                return new SaveResult { Invoice = invoice, IsSuccess = true };
            }
            catch
            {
                return new SaveResult { Invoice = null, IsSuccess = false };
            }
        }

        // 2. دالة الحذف
        public bool DeleteInvoice(int invoiceId)
        {
            try
            {
                var invoice = _invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
                if (invoice != null)
                {
                    _invoices.Remove(invoice);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // 3. أكبر رقم فاتورة
        public int GetNextInvoiceNumber()
        {
            return _nextInvoiceId;
        }

        // 4. الحصول على فاتورة بالرقم
        public Invoice GetInvoiceById(int invoiceId)
        {
            return _invoices.FirstOrDefault(i => i.InvoiceId == invoiceId);
        }

        // 5. الحصول على جميع الفواتير
        public List<Invoice> GetAllInvoices()
        {
            return _invoices;
        }

        // 6. البحث في الفواتير بتاريخ
        public List<Invoice> SearchInvoices(DateTime fromDate, DateTime toDate)
        {
            return _invoices.Where(i => i.Date >= fromDate && i.Date <= toDate).ToList();
        }

        // 7. إنشاء QR (مؤقت - نص بديل)
        public string GenerateQRCode(string text)
        {
            return $"QR Code for: {text} (سيتم استبداله بمكتبة QR لاحقاً)";
        }

        // 8. دالة التقرير (مؤقتة)
        public string GenerateInvoiceReport(Invoice invoice)
        {
            return $"تقرير الفاتورة #{invoice.InvoiceId} - الإجمالي: {invoice.Total}";
        }
        // 🔧 دوال مساعدة
        private string GenerateInvoiceNumber()
        {
            return $"INV-{DateTime.Now:yyyyMMdd}-{_nextInvoiceId:0000}";
        }

        private void CalculateInvoiceTotals(Invoice invoice)
        {
            try
            {
                decimal total = 0;
                decimal tax = 0;
                decimal discount = 0;

                foreach (var detail in invoice.InvoiceDetails)
                {
                    // حساب القيم الأساسية
                    detail.Total = detail.Quantity * detail.UnitPrice;
                    detail.TaxAmount = detail.Total * (detail.TaxPercent / 100);
                    detail.DiscountAmount = detail.Total * (detail.DiscountPercent / 100);
                    detail.NetTotal = detail.Total + detail.TaxAmount - detail.DiscountAmount;

                    // جمع المجاميع
                    total += detail.Total;
                    tax += detail.TaxAmount;
                    discount += detail.DiscountAmount;
                }

                // 🔥 هذه الخصائص أصبحت موجودة الآن
                invoice.Total = total;
                invoice.Tax = tax;
                invoice.Discount = discount;
                invoice.NetTotal = total + tax - discount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في حساب المجموع: {ex.Message}");
            }
        }


    }
}