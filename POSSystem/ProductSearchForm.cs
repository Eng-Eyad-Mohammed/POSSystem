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
    public partial class ProductSearchForm : Form
    {
        public dynamic SelectedProduct { get; private set; }
        private List<dynamic> allProducts;
        private MainSalesForm mainForm;

        public ProductSearchForm(MainSalesForm parentForm)
        {
            InitializeComponent(); // 🔥 هذا ينشئ العناصر من المصمم
            this.mainForm = parentForm;
            InitializeSearchForm();
        }

        private void InitializeSearchForm()
        {
            // 🔧 تحميل البيانات
            LoadProducts();

            // 🔧 إعدادات إضافية للعناصر الموجودة في المصمم
            SetupExistingControls();
        }

        private void LoadProducts()
        {
            var products = DataInitializer.GetProducts();
            allProducts = new List<dynamic>();

            foreach (var product in products)
            {
                allProducts.Add(new
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    ProductUnits = product.ProductUnits
                });
            }
        }

        private void SetupExistingControls()
        {
            // 🔧 إعدادات إضافية للعناصر التي أنشأها المصمم
            this.KeyPreview = true;

            // 🔧 تحميل البيانات في الجدول
            DisplayProducts(allProducts);

            // 🔧 جعل حقل البحث نشط
            txtSearch.Focus();
        }
        private void EnsureGridViewColumns()
        {
            // 🔥 إذا لم تكن هناك أعمدة، أنشئها
            if (dgvResults.Columns.Count == 0)
            {
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colProductName",
                    HeaderText = "اسم الصنف",
                    FillWeight = 35
                });
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colPrice",
                    HeaderText = "السعر",
                    FillWeight = 20,
                    DefaultCellStyle = new DataGridViewCellStyle()
                    {
                        Format = "N2",
                        Alignment = DataGridViewContentAlignment.MiddleRight
                    }
                });
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colUnit",
                    HeaderText = "الوحدة",
                    FillWeight = 20
                });
                dgvResults.Columns.Add(new DataGridViewTextBoxColumn()
                {
                    Name = "colBarcode",
                    HeaderText = "الباركود",
                    FillWeight = 25
                });
            }
        }

            private void PerformSearch()
        {
            var searchText = txtSearch.Text.Trim().ToLower();

            if (string.IsNullOrWhiteSpace(searchText))
            {
                DisplayProducts(allProducts);
            }
            else
            {
                // البحث في اسم الصنف والباركود
                var filteredProducts = allProducts.Where(p =>
                    p.ProductName.ToLower().Contains(searchText) ||
                    ((List<ProductUnit>)p.ProductUnits).Any(u =>
                         u.Barcode != null && u.Barcode.ToLower().Contains(searchText))
                ).ToList();

                DisplayProducts(filteredProducts);
            }
        }

        private void DisplayProducts(List<dynamic> products)
        {
            try
            {
                // 🔥 تأكد من وجود الأعمدة أولاً
                EnsureGridViewColumns();

                dgvResults.Rows.Clear();

                foreach (var product in products)
                {
                    var mainUnit = ((List<ProductUnit>)product.ProductUnits).FirstOrDefault(u => u.UnitType == 1);
                    decimal price = mainUnit?.SalePrice ?? 0;
                    string unitName = GetUnitName(mainUnit?.UnitId ?? 0);
                    string barcode = mainUnit?.Barcode ?? "";

                    // 🔥 إضافة الصف مع التحقق من القيم
                    dgvResults.Rows.Add(
                        product.ProductName ?? "",
                        price.ToString("N2"),
                        unitName ?? "",
                        barcode ?? ""
                    );
                }

                // تحديد أول صف إذا كانت هناك نتائج
                if (dgvResults.Rows.Count > 0)
                {
                    dgvResults.Rows[0].Selected = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عرض المنتجات: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetUnitName(int unitId)
        {
            var units = DataInitializer.GetUnits();
            return units.FirstOrDefault(u => u.UnitId == unitId)?.UnitName ?? "";
        }

        private void SelectCurrentProduct()
        {
            if (dgvResults.CurrentRow != null)
            {
                var selectedProductName = dgvResults.CurrentRow.Cells["colProductName"].Value?.ToString();

                if (!string.IsNullOrEmpty(selectedProductName))
                {
                    SelectedProduct = allProducts.FirstOrDefault(p => p.ProductName == selectedProductName);

                    if (SelectedProduct != null)
                    {
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                }
            }
        }

        // 🔧 الأحداث
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && dgvResults.Rows.Count > 0)
            {
                dgvResults.Focus();
                dgvResults.Rows[0].Selected = true;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Enter && dgvResults.Rows.Count > 0)
            {
                SelectCurrentProduct();
                e.Handled = true;
            }
        }

        private void dgvResults_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectCurrentProduct();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Up && dgvResults.CurrentRow != null && dgvResults.CurrentRow.Index == 0)
            {
                txtSearch.Focus();
                e.Handled = true;
            }
        }

        private void dgvResults_DoubleClick(object sender, EventArgs e)
        {
            SelectCurrentProduct();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            PerformSearch();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SelectCurrentProduct();
        }

        private void ProductSearchForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                e.Handled = true;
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

        private void ProductSearchForm_Load(object sender, EventArgs e)
        {
            // يمكن تركها فارغة
        }

        private void btnAddNewProduct_Click(object sender, EventArgs e)
        {
            OpenAddProductFormFromSearch();
        }
        // دالة فتح نموذج الإضافة من شاشة البحث
        private void OpenAddProductFormFromSearch()
        {
            using (var addForm = new AddProductForm())
            {
                if (addForm.ShowDialog() == DialogResult.OK && addForm.NewProduct != null)
                {
                    // إضافة الصنف الجديد للقائمة المحلية
                    AddProductToSearchList(addForm.NewProduct);

                    // تحديث شاشة البحث لعرض الصنف الجديد
                    DisplayProducts(allProducts);

                    // تحديد الصنف الجديد في الجدول
                    SelectNewProduct(addForm.NewProduct.ProductName);

                    MessageBox.Show($"تم إضافة الصنف: {addForm.NewProduct.ProductName}", "تم",
                                   MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // إضافة الصنف للقائمة المحلية
        private void AddProductToSearchList(Product newProduct)
        {
            // إضافة الصنف للقائمة المحلية في شاشة البحث
            allProducts.Add(newProduct);
        }

        // تحديد الصنف الجديد في الجدول
        private void SelectNewProduct(string productName)
        {
            foreach (DataGridViewRow row in dgvResults.Rows)
            {
                if (row.Cells["colProductName"].Value?.ToString() == productName)
                {
                    row.Selected = true;
                    dgvResults.CurrentCell = row.Cells[0];
                    dgvResults.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void dgvResults_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}