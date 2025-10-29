using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using POSSystem.Models;
using Guna.UI2.WinForms;

namespace POSSystem
{
    public partial class AddProductForm : Form
    {
        public Product NewProduct { get; private set; }
        private List<Unit> _availableUnits;

        public AddProductForm()
        {
            InitializeComponent();
            _availableUnits = DataInitializer.GetUnits();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من البيانات
                if (string.IsNullOrWhiteSpace(txtProductName.Text))
                {
                    MessageBox.Show("يجب إدخال اسم الصنف", "تحذير",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtProductName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPrice.Text) || !decimal.TryParse(txtPrice.Text, out decimal price))
                {
                    MessageBox.Show("يجب إدخال سعر صحيح", "تحذير",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }

                if (price <= 0)
                {
                    MessageBox.Show("السعر يجب أن يكون أكبر من الصفر", "تحذير",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }

                // 🔥 التحقق من اختيار الوحدة
                if (cmbUnit.SelectedItem == null)
                {
                    MessageBox.Show("يجب اختيار وحدة للصنف", "تحذير",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbUnit.Focus();
                    return;
                }

                // 🔥 الحصول على UnitId من العنصر المحدد
                var selectedUnit = cmbUnit.SelectedItem as Unit;
                if (selectedUnit == null)
                {
                    MessageBox.Show("الوحدة المحددة غير صالحة", "تحذير",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // إنشاء المنتج جديد بدون قيم افتراضية
                NewProduct = new Product
                {
                    ProductId = GenerateProductId(),
                    ProductName = txtProductName.Text.Trim(),
                    ProductType = 1,
                    LocationId = 1,
                    BranchId = 1,
                    ProductUnits = new List<ProductUnit>
                    {
                        new ProductUnit
                        {
                            ProductId = GenerateProductId(),
                            UnitId = selectedUnit.UnitId, // 🔥 استخدام الوحدة المحددة
                            UnitSequence = 1,
                            UnitType = 1,
                            Packing = 1,
                            CostPrice = price * 0.8m,
                            SalePrice = price,
                            Barcode = string.IsNullOrWhiteSpace(txtBarcode.Text) ? GenerateBarcode() : txtBarcode.Text.Trim()
                        }
                    }
                };

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في حفظ الصنف: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private int GenerateProductId()
        {
            Random random = new Random();
            return random.Next(1000, 9999);
        }

        private string GenerateBarcode()
        {
            Random random = new Random();
            return "BR" + DateTime.Now.ToString("yyyyMMddHHmmss") + random.Next(100, 999).ToString();
        }

        private void AddProductForm_Load(object sender, EventArgs e)
        {
            // 🔥 تعبئة ComboBox بالوحدات الفعلية
            LoadUnitsComboBox();

            // جعل حقل اسم الصنف نشط
            txtProductName.Focus();
        }

        private void LoadUnitsComboBox()
        {
            try
            {
                cmbUnit.DataSource = null;
                cmbUnit.DataSource = _availableUnits;
                cmbUnit.DisplayMember = "UnitName";
                cmbUnit.ValueMember = "UnitId";

                // 🔥 لا نحدد عنصر افتراضي - المستخدم يختار
                cmbUnit.SelectedIndex = -1;
                cmbUnit.Text = "اختر الوحدة...";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الوحدات: {ex.Message}", "خطأ");
            }
        }

        private void txtPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح بالأرقام والنقطة فقط
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // السماح بنقطة واحدة فقط
            if ((e.KeyChar == '.') && ((sender as Guna2TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtProductName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                cmbUnit.Focus();
                e.Handled = true;
            }
        }

        private void cmbUnit_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtPrice.Focus();
                e.Handled = true;
            }
        }

        private void txtPrice_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                txtBarcode.Focus();
                e.Handled = true;
            }
        }

        private void txtBarcode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSave_Click(sender, e);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cmbUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            // يمكنك إضافة أي منطق إضافي هنا عند تغيير الوحدة
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        // 🔥 إضافة حدث DataError لمعالجة الأخطاء في DataGridView
        private void DataGridView_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            try
            {
                // تجاهل الخطأ أو معالجته بشكل مناسب
                e.ThrowException = false;

                // عرض رسالة خطأ للمستخدم (اختياري)
                // MessageBox.Show($"خطأ في البيانات: {e.Exception.Message}", "خطأ في الإدخال");

                Console.WriteLine($"DataError تم معالجته: {e.Exception.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في معالجة DataError: {ex.Message}");
            }
        }
    }
}