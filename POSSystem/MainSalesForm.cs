using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POSSystem.Models;
using Guna.UI2.WinForms;
using Microsoft.VisualBasic;
using POSSystem.Services;
using System.Media;

namespace POSSystem
{
    public partial class MainSalesForm : Form
    {
        private List<string> products = new List<string> { "أرز بسمتي", "سكر أبيض", "زيت زيتون", "دقيق", "مكرونة" };
        private List<string> units = new List<string> { "كرتون", "كيلو", "لتر", "علبة","كيس", "حبة" };

        private InvoiceService _invoiceService = new InvoiceService();
        private Invoice _currentInvoice = new Invoice();
        private List<Invoice> _openInvoices = new List<Invoice>();
        private string _currentUserName = "محمد أحمد"; // بيانات وهمية مؤقتة
        private string _currentUserRole = "مدير النظام"; // بيانات وهمية مؤقتة

        private int _currentInvoiceIndex = 0;

        private void InitializeUserInfo()
        {
            try
            {
                // تحديث الـ Label باسم المستخدم
                if (lblCurrentUser != null)
                {
                    lblCurrentUser.Text = $"مرحباً، {_currentUserName}";

                    // إضافة تلميح يظهر معلومات أكثر
                    var toolTip = new ToolTip();
                    toolTip.SetToolTip(lblCurrentUser,
                        $"المستخدم: {_currentUserName}\nالصلاحية: {_currentUserRole}\nوقت الدخول: {DateTime.Now:hh:mm tt}");
                }

                // تلوين حسب نوع المستخدم
                SetUserLabelColor();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تهيئة بيانات المستخدم: {ex.Message}");
            }
        }

        private void SetUserLabelColor()
        {
            if (lblCurrentUser != null)
            {
                // تلوين مختلف حسب نوع الصلاحية
                switch (_currentUserRole)
                {
                    case "مدير النظام":
                        lblCurrentUser.ForeColor = Color.FromArgb(192, 57, 43); // أحمر داكن
                        break;
                    case "مشرف":
                        lblCurrentUser.ForeColor = Color.FromArgb(211, 84, 0); // برتقالي
                        break;
                    case "مستخدم":
                        lblCurrentUser.ForeColor = Color.FromArgb(39, 174, 96); // أخضر
                        break;
                    default:
                        lblCurrentUser.ForeColor = Color.MidnightBlue;
                        break;
                }
            }
        }

        // دالة لتحديث بيانات المستخدم (ستأتي من قاعدة البيانات لاحقاً)
        private void SetupSampleUsers()
        {
            // قائمة مستخدمين وهميين للتجربة
            var sampleUsers = new[]
            {
        new { Name = "محمد أحمد", Role = "مدير النظام" },
        new { Name = "أحمد سالم", Role = "مشرف" },
        new { Name = "فاطمة علي", Role = "مستخدم" },
        new { Name = "خالد عبدالله", Role = "مدير مبيعات" }
    };

            // إنشاء قائمة منسدلة صغيرة لاختبار المستخدمين المختلفين
            var userCombo = new ComboBox
            {
                Location = new Point(15, 45),
                Size = new Size(180, 25),
                Font = new Font("Tahoma", 8),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            userCombo.Items.AddRange(sampleUsers.Select(u => $"{u.Name} ({u.Role})").ToArray());
            userCombo.SelectedIndexChanged += (s, e) =>
            {
                if (userCombo.SelectedIndex >= 0)
                {
                    var selectedUser = sampleUsers[userCombo.SelectedIndex];
                    SetCurrentUser(selectedUser.Name, selectedUser.Role);
                }
            };

            // إضافة للوحة العنوان إذا أردت تجربة المستخدمين المختلفين
            // pnlTitleDashboard.Controls.Add(userCombo);
        }
        public void SetCurrentUser(string userName, string userRole)
        {
            _currentUserName = userName;
            _currentUserRole = userRole;

            // تحديث الواجهة
            InitializeUserInfo();
        }
        private void SetupUserLabelEffects()
        {
            if (lblCurrentUser != null)
            {
                // تأثير عند التمرير
                lblCurrentUser.MouseEnter += (s, e) =>
                {
                    lblCurrentUser.Font = new Font(lblCurrentUser.Font, FontStyle.Underline);
                    lblCurrentUser.Cursor = Cursors.Hand;
                };

                lblCurrentUser.MouseLeave += (s, e) =>
                {
                    lblCurrentUser.Font = new Font(lblCurrentUser.Font, FontStyle.Bold);
                    lblCurrentUser.Cursor = Cursors.Default;
                };

                // حدث النقر لعرض معلومات المستخدم
                lblCurrentUser.Click += (s, e) =>
                {
                    MessageBox.Show(
                        $"معلومات المستخدم:\n\nالاسم: {_currentUserName}\nالصلاحية: {_currentUserRole}\nرقم المستخدم: USR-001\nآخر نشاط: {DateTime.Now:yyyy/MM/dd HH:mm}",
                        "معلومات المستخدم",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                };
            }
        }
        public MainSalesForm()
        {
            InitializeComponent();
        }

        private void InitializeAdvancedInvoiceGrid()
        {
            try
            {
                // 🔧 1. الإعدادات الأساسية
                dgvInvoice.Dock = DockStyle.Fill;
                dgvInvoice.AllowUserToAddRows = false;
                dgvInvoice.EditMode = DataGridViewEditMode.EditOnEnter;
                dgvInvoice.AutoGenerateColumns = false;
                dgvInvoice.ScrollBars = ScrollBars.Both;

                // 🔧 2. إنشاء الأعمدة يدوياً
                CreateInvoiceColumns();

                // 🔧 3. إعدادات المظهر - شبه Excel
                SetupExcelLikeAppearance();

                // 🔧 4. الأحداث
                dgvInvoice.CellValueChanged += DgvInvoice_CellValueChanged;
                dgvInvoice.KeyDown += DgvInvoice_KeyDown;
                dgvInvoice.CellEndEdit += DgvInvoice_CellEndEdit;

                // 🔧 5. القائمة المنسدلة (يمين)
                SetupContextMenu();
                

                //MessageBox.Show("✅ تم إنشاء الجدول المتكامل بنجاح!", "تم",
                //               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ خطأ: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateInvoiceColumns()
        {
            // مسح الأعمدة القديمة
            dgvInvoice.Columns.Clear();

            // 1. رقم الفاتورة
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colInvoiceNo",
                HeaderText = "رقم الفاتورة",
                Width = 100,
                ReadOnly = true
            });

            // 2. الصنف (ComboBox)
            DataGridViewComboBoxColumn productCol = new DataGridViewComboBoxColumn();
            productCol.Name = "colProduct";
            productCol.HeaderText = "الصنف";
            productCol.Width = 150;
            productCol.DataSource = products;
            dgvInvoice.Columns.Add(productCol);

            // 3. الكمية
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colQuantity",
                HeaderText = "الكمية",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 4. الوحدة (ComboBox)
            DataGridViewComboBoxColumn unitCol = new DataGridViewComboBoxColumn();
            unitCol.Name = "colUnit";
            unitCol.HeaderText = "الوحدة";
            unitCol.Width = 80;
            unitCol.DataSource = units;
            dgvInvoice.Columns.Add(unitCol);

            // 5. السعر للوحدة
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colUnitPrice",
                HeaderText = "السعر للوحدة",
                Width = 100,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 6. الإجمالي 1
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTotal1",
                HeaderText = "الإجمالي 1",
                Width = 100,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });

            // 7. الضريبة
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colTax",
                HeaderText = "الضريبة %",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N1", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 8. الخصم
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colDiscount",
                HeaderText = "الخصم %",
                Width = 80,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N1", Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            // 9. الإجمالي النهائي
            dgvInvoice.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colFinalTotal",
                HeaderText = "الإجمالي النهائي",
                Width = 120,
                ReadOnly = true,
                DefaultCellStyle = new DataGridViewCellStyle() { Format = "N2", Alignment = DataGridViewContentAlignment.MiddleRight }
            });
        }

        private void SetupExcelLikeAppearance()
        {
            // ألوان وشكل Excel
            dgvInvoice.BackgroundColor = Color.White;
            dgvInvoice.BorderStyle = BorderStyle.Fixed3D;
            dgvInvoice.GridColor = Color.FromArgb(217, 217, 217);

            // عناوين الأعمدة
            dgvInvoice.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(0, 70, 130); // أزرق Excel
            dgvInvoice.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInvoice.ColumnHeadersDefaultCellStyle.Font = new Font("Tahoma", 10, FontStyle.Bold);
            dgvInvoice.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInvoice.ColumnHeadersHeight = 35;
            dgvInvoice.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            // الصفوف
            dgvInvoice.RowHeadersVisible = false;
            dgvInvoice.RowTemplate.Height = 30;
            dgvInvoice.DefaultCellStyle.Font = new Font("Tahoma", 9);
            dgvInvoice.DefaultCellStyle.BackColor = Color.White;
            dgvInvoice.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 248, 248); // تناوب الألوان

            // إعدادات التمرير
            dgvInvoice.ScrollBars = ScrollBars.Both;
            dgvInvoice.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

            // منع تغيير الحجم
            dgvInvoice.AllowUserToResizeColumns = true;
            dgvInvoice.AllowUserToResizeRows = false;
        }

        private void SetupContextMenu()
        {
            ContextMenuStrip contextMenu = new ContextMenuStrip();

            // حذف الصنف
            ToolStripMenuItem deleteItem = new ToolStripMenuItem("حذف الصنف");
            deleteItem.Click += (s, e) => DeleteSelectedItem();
            contextMenu.Items.Add(deleteItem);

            // عرض بيانات الصنف
            ToolStripMenuItem viewItem = new ToolStripMenuItem("عرض بيانات الصنف");
            viewItem.Click += (s, e) => ViewItemDetails();
            contextMenu.Items.Add(viewItem);

            // خط فاصل
            contextMenu.Items.Add(new ToolStripSeparator());

            // إضافة صنف جديد
            ToolStripMenuItem addItem = new ToolStripMenuItem("إضافة صنف جديد");
            addItem.Click += (s, e) => AddNewItem();
            contextMenu.Items.Add(addItem);

            dgvInvoice.ContextMenuStrip = contextMenu;
        }

        //private void SetupColumnVisibilityMenu()
        //{
        //    // إضافة زر في الواجهة لإظهار/إخفاء الأعمدة
        //    var btnColumns = new Button();
        //    btnColumns.Text = "👁️ الأعمدة";
        //    btnColumns.Size = new Size(100, 30);
        //    btnColumns.Location = new Point(10, 10);
        //    btnColumns.Click += (s, e) => ShowColumnVisibilityMenu();
        //    pnlInvoice.Controls.Add(btnColumns);
        //}

        private void ShowColumnVisibilityMenu()
        {
            ContextMenuStrip columnMenu = new ContextMenuStrip();

            foreach (DataGridViewColumn column in dgvInvoice.Columns)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(column.HeaderText);
                item.Checked = column.Visible;
                item.Click += (s, e) =>
                {
                    column.Visible = !column.Visible;
                    ((ToolStripMenuItem)s).Checked = column.Visible;
                };
                columnMenu.Items.Add(item);
            }

            columnMenu.Show(Cursor.Position);
        }

        // 🔧 الأحداث والحسابات
        private void DgvInvoice_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                CalculateRowTotals(e.RowIndex);
            }
        }

        private void DgvInvoice_KeyDown(object sender, KeyEventArgs e)
        {
            // التنقل بـ Enter بين الخلايا
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                MoveToNextCell();
            }
        }

        private void DgvInvoice_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            CalculateRowTotals(e.RowIndex);
        }

        private void CalculateRowTotals(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvInvoice.Rows.Count) return;

            var row = dgvInvoice.Rows[rowIndex];

            try
            {
                // الحصول على القيم
                decimal quantity = GetCellDecimalValue(row, "colQuantity");
                decimal unitPrice = GetCellDecimalValue(row, "colUnitPrice");
                decimal tax = GetCellDecimalValue(row, "colTax");
                decimal discount = GetCellDecimalValue(row, "colDiscount");

                // الحسابات
                decimal total1 = quantity * unitPrice;
                decimal taxAmount = total1 * (tax / 100);
                decimal discountAmount = total1 * (discount / 100);
                decimal finalTotal = total1 + taxAmount - discountAmount;

                // تعيين القيم المحسوبة
                row.Cells["colTotal1"].Value = total1;
                row.Cells["colFinalTotal"].Value = finalTotal;

                UpdateSummaryCard();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في الحساب: {ex.Message}");
            }
        }

        private decimal GetCellDecimalValue(DataGridViewRow row, string columnName)
        {
            if (row.Cells[columnName].Value == null) return 0;
            try
            {
                return Convert.ToDecimal(row.Cells[columnName].Value);
            }
            catch
            {
                return 0;
            }
        }

        private void MoveToNextCell()
        {
            int currentRow = dgvInvoice.CurrentCell.RowIndex;
            int currentCol = dgvInvoice.CurrentCell.ColumnIndex;

            int nextCol = currentCol + 1;
            int nextRow = currentRow;

            if (nextCol >= dgvInvoice.Columns.Count)
            {
                nextCol = 0;
                nextRow++;
            }

            if (nextRow < dgvInvoice.Rows.Count)
            {
                dgvInvoice.CurrentCell = dgvInvoice.Rows[nextRow].Cells[nextCol];
            }
        }

        private void DeleteSelectedItem()
        {
            if (dgvInvoice.CurrentRow != null && !dgvInvoice.CurrentRow.IsNewRow)
            {
                dgvInvoice.Rows.RemoveAt(dgvInvoice.CurrentRow.Index);
                UpdateSummaryCard();
            }
        }

        private void ViewItemDetails()
        {
            if (dgvInvoice.CurrentRow != null)
            {
                var row = dgvInvoice.CurrentRow;
                string details = $"بيانات الصنف:\n\n";
                details += $"الصنف: {row.Cells["colProduct"].Value}\n";
                details += $"الكمية: {row.Cells["colQuantity"].Value}\n";
                details += $"السعر: {row.Cells["colUnitPrice"].Value}\n";
                details += $"الإجمالي: {row.Cells["colFinalTotal"].Value}";

                MessageBox.Show(details, "تفاصيل الصنف", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void AddNewItem()
        {
            dgvInvoice.Rows.Add();
        }

        private void AddSampleData()
        {
            // إضافة بيانات تجريبية
            dgvInvoice.Rows.Add("INV-001", "أرز بسمتي", 2, "كيس", 25.0, 50.0, 15, 5, 54.63);
            dgvInvoice.Rows.Add("INV-001", "سكر أبيض", 5, "كيلو", 4.0, 20.0, 15, 0, 23.0);
        }




        private void btnNewInvoice_Click(object sender, EventArgs e)
        {
            ShowColumnVisibilityMenu();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد حقاً إغلاق البرنامج؟", "تأكيد الإغلاق",
                   MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


        private void MainSalesForm_Load(object sender, EventArgs e)
        {
            btnClose.Click += btnClose_Click;
            BtnMinimize.Click += BtnMinimize_Click;
            BtnMaximize.Click += BtnMaximize_Click;

            // 🔧 أحداث لوحة المفاتيح - تأكد من تفعيل KeyPreview
            this.KeyPreview = true; // ⚠️ مهم جداً لاستقبال أحداث لوحة المفاتيح
            this.KeyDown += MainSalesForm_KeyDown;

            UpdateDateTime();
            timerDateTime.Start();
            LoadComboBoxes();
            InitializeAdvancedInvoiceGrid();
            UpdateCustomerButtonText();

            // 🔥 أحداث الأزرار
            btnCustomerAction.Click += BtnCustomerAction_Click;
            btnSaveInvoice.Click += btnSaveInvoice_Click;

            // 🔥 إضافة بيانات المستخدم
            InitializeUserInfo();
            SetupUserLabelEffects();

            // إنشاء فاتورة أولية
            CreateNewInvoice();
            UpdateSummaryCard();
            SetupKeyboardHints();
            // ربط حدث حساب الباقي تلقائياً
            if (txtAmountPaid != null)
            {
                txtAmountPaid.TextChanged += txtAmountPaid_TextChanged;
                SetupAmountPaidDoubleClick();
            }

            ResetPaymentFields();
            SetupPaymentEvents();

            // حدث طباعة الفاتورة
            if (btnPrintInvoice != null)
                btnPrintInvoice.Click += btnPrintInvoice_Click;
            
        }
        private void SetupKeyboardHints()
        {
            // إضافة تلميحات للمستخدم حول الاختصارات
            var toolTip = new ToolTip();

            // تلميح لزر Esc
            toolTip.SetToolTip(cmbOpenInvoices, "💡 اضغط Esc لإغلاق الفاتورة الحالية");
            toolTip.SetToolTip(dgvInvoice, "💡 اضغط Esc لإغلاق الفاتورة الحالية");

            // تلميحات أخرى للاختصارات
            toolTip.SetToolTip(btnSaveInvoice, "💡 F4 - حفظ الفاتورة");
            toolTip.SetToolTip(btnPrintInvoice, "💡 F5 - طباعة الفاتورة");
            toolTip.SetToolTip(btnOpenSearchItems, "💡 F1 - بحث عن منتج");
        }
        private void CreateNewInvoice()
        {
            try
            {
                // حفظ الفاتورة الحالية قبل إنشاء جديدة
                SaveCurrentInvoiceToOpenList();

                // الحصول على الرقم التالي أولاً
                int nextNumber = _invoiceService.GetNextInvoiceNumber();

                // إنشاء فاتورة جديدة
                var newInvoice = new Invoice();
                newInvoice.InvoiceNumber = $"INV-{DateTime.Now:yyyyMMdd}-{nextNumber:0000}";
                newInvoice.Date = DateTime.Now;
                newInvoice.BranchId = nextNumber;
                newInvoice.InvoiceDetails = new List<InvoiceDetail>();

                // إضافة الفاتورة الجديدة للقائمة
                AddInvoiceToOpenList(newInvoice);

                // مسح الجدول للفاتورة الجديدة
                dgvInvoice.Rows.Clear();

                // إعادة تعيين العميل
                if (cmbCustomers != null)
                {
                    cmbCustomers.SelectedIndex = -1;
                    cmbCustomers.Text = "🔍 ابحث عن عميل...";
                }

                Console.WriteLine($"✅ تم إنشاء فاتورة جديدة: {newInvoice.InvoiceNumber} - BranchId: {newInvoice.BranchId}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء فاتورة: {ex.Message}", "خطأ");
            }
        }
        private void AddInvoiceToOpenList(Invoice invoice)
        {
            try
            {
                // التحقق من أن الفاتورة ليست null
                if (invoice == null)
                {
                    Console.WriteLine("⚠️ الفاتورة فارغة - لا يمكن إضافتها للقائمة");
                    return;
                }

                // التحقق من عدم وجود الفاتورة مسبقاً في القائمة
                if (!_openInvoices.Any(i => i.InvoiceNumber == invoice.InvoiceNumber))
                {
                    _openInvoices.Add(invoice);
                    Console.WriteLine($"✅ تم إضافة الفاتورة للقائمة: {invoice.InvoiceNumber}");
                }
                else
                {
                    Console.WriteLine($"ℹ️ الفاتورة موجودة مسبقاً في القائمة: {invoice.InvoiceNumber}");
                }

                // جعلها الفاتورة الحالية
                _currentInvoice = invoice;

                // تحديث القائمة المنسدلة
                RefreshInvoicesDropdown();

                // تحديث واجهة المستخدم
                UpdateInvoiceDisplay();
               
               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في إضافة الفاتورة للقائمة: {ex.Message}");
                MessageBox.Show($"خطأ في إضافة الفاتورة للقائمة: {ex.Message}", "خطأ");
            }
        }
        private void UpdateInvoiceDisplay()
        {
            try
            {
                // تحديث عنوان النافذة
                UpdateWindowTitle();

                // تحديث بطاقة الملخص
                UpdateSummaryCard();

              
                Console.WriteLine("✅ تم تحديث واجهة المستخدم");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في تحديث الواجهة: {ex.Message}");
            }
        }
        private void RefreshInvoicesDropdown()
        {
            try
            {
                if (cmbOpenInvoices == null)
                {
                    Console.WriteLine("⚠️ عنصر cmbOpenInvoices غير موجود");
                    return;
                }

                // فصل الحدث مؤقتاً لمنع التكرار
                cmbOpenInvoices.SelectedIndexChanged -= cmbOpenInvoices_SelectedIndexChanged;

                // حفظ العنصر المحدد حالياً
                var currentSelection = cmbOpenInvoices.SelectedItem as Invoice;

                // تحديث مصدر البيانات
                cmbOpenInvoices.DataSource = null;
                cmbOpenInvoices.DataSource = _openInvoices;
                cmbOpenInvoices.DisplayMember = "InvoiceNumber";
                cmbOpenInvoices.ValueMember = "InvoiceId";

                // إعادة ربط الحدث
                cmbOpenInvoices.SelectedIndexChanged += cmbOpenInvoices_SelectedIndexChanged;

                // إعادة تحديد العنصر السابق إذا كان لا يزال موجوداً
                if (currentSelection != null && _openInvoices.Contains(currentSelection))
                {
                    cmbOpenInvoices.SelectedItem = currentSelection;
                }
                else if (_currentInvoice != null && _openInvoices.Contains(_currentInvoice))
                {
                    cmbOpenInvoices.SelectedItem = _currentInvoice;
                }
                else if (_openInvoices.Count > 0)
                {
                    cmbOpenInvoices.SelectedIndex = 0;
                }
                else
                {
                    cmbOpenInvoices.SelectedIndex = -1;
                }

                UpdateWindowTitle();
                Console.WriteLine($"✅ تم تحديث القائمة - عدد الفواتير: {_openInvoices.Count}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في تحديث القائمة: {ex.Message}");
                // إعادة ربط الحدث في حالة الخطأ
                cmbOpenInvoices.SelectedIndexChanged += cmbOpenInvoices_SelectedIndexChanged;
            }
        }
        private void LoadInvoice(Invoice invoice)
        {
            try
            {
                if (invoice == null)
                {
                    Console.WriteLine("⚠️ لا يمكن تحميل فاتورة فارغة");
                    return;
                }

                // حفظ الفاتورة الحالية قبل التبديل (اختياري)
                SaveCurrentInvoiceToOpenList();

                // تعيين الفاتورة الجديدة كحالية
                _currentInvoice = invoice;

                // مسح الجدول الحالي
                dgvInvoice.Rows.Clear();

                // تعبئة الجدول من الفاتورة المحددة
                if (invoice.InvoiceDetails != null && invoice.InvoiceDetails.Count > 0)
                {
                    foreach (var detail in invoice.InvoiceDetails)
                    {
                        int rowIndex = dgvInvoice.Rows.Add();
                        var row = dgvInvoice.Rows[rowIndex];

                        row.Cells["colInvoiceNo"].Value = invoice.InvoiceNumber;
                        row.Cells["colProduct"].Value = detail.ProductName;
                        row.Cells["colQuantity"].Value = detail.Quantity;
                        row.Cells["colUnit"].Value = detail.UnitName;
                        row.Cells["colUnitPrice"].Value = detail.UnitPrice;
                        row.Cells["colTotal1"].Value = detail.Total;
                        row.Cells["colTax"].Value = detail.TaxPercent;
                        row.Cells["colDiscount"].Value = detail.DiscountPercent;
                        row.Cells["colFinalTotal"].Value = detail.NetTotal;
                    }
                }

                // تحديث العميل إذا كان موجوداً
                if (invoice.Customer != null && cmbCustomers != null)
                {
                    var customer = cmbCustomers.Items.Cast<Customer>()
                        .FirstOrDefault(c => c.CustomerId == invoice.CustomerId);
                    if (customer != null)
                    {
                        cmbCustomers.SelectedItem = customer;
                    }
                }

                // تحديث الملخص
                UpdateSummaryCard();

                // تحديث العنوان
                UpdateWindowTitle();

                Console.WriteLine($"✅ تم تحميل الفاتورة: {invoice.InvoiceNumber} - الأصناف: {invoice.InvoiceDetails?.Count ?? 0}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في تحميل الفاتورة: {ex.Message}");
                MessageBox.Show($"خطأ في تحميل الفاتورة: {ex.Message}", "خطأ");
            }
        }
        private void UpdateWindowTitle()
        {
            try
            {
                // تحديث نص Label عنوان الفاتورة فقط
                if (lblinvoiceTitle != null && _currentInvoice != null)
                {
                    lblinvoiceTitle.Text = $"فاتورة بيع - {_currentInvoice.InvoiceNumber}";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث عنوان الفاتورة: {ex.Message}");
            }
        }
        private void SaveCurrentInvoiceToOpenList()
        {
            try
            {
                if (_currentInvoice != null && dgvInvoice.Rows.Count > 0)
                {
                    // تحويل البيانات الحالية من الجدول إلى الفاتورة
                    var updatedInvoice = ConvertGridToInvoice();

                    // البحث عن الفاتورة في القائمة المفتوحة وتحديثها
                    var existingInvoice = _openInvoices.FirstOrDefault(i => i.InvoiceNumber == _currentInvoice.InvoiceNumber);
                    if (existingInvoice != null)
                    {
                        existingInvoice.InvoiceDetails = updatedInvoice.InvoiceDetails;
                        existingInvoice.Customer = updatedInvoice.Customer;
                        existingInvoice.CustomerId = updatedInvoice.CustomerId;
                        // تحديث أي خصائص أخرى تحتاجها
                    }

                    Console.WriteLine($"💾 تم حفظ التغييرات للفاتورة: {_currentInvoice.InvoiceNumber}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ خطأ في حفظ الفاتورة الحالية: {ex.Message}");
            }
        }
        private void btnCloseInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                if (_currentInvoice != null && _openInvoices.Count > 1)
                {
                    var result = MessageBox.Show($"هل تريد إغلاق الفاتورة {_currentInvoice.InvoiceNumber}؟",
                                               "إغلاق الفاتورة",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // حفظ الفاتورة الحالية أولاً
                        SaveCurrentInvoiceToOpenList();

                        // إزالة الفاتورة من القائمة المفتوحة
                        _openInvoices.Remove(_currentInvoice);

                        // تحميل فاتورة أخرى (الأولى مثلاً)
                        if (_openInvoices.Count > 0)
                        {
                            LoadInvoice(_openInvoices[0]);
                        }
                        else
                        {
                            // إنشاء فاتورة جديدة إذا لم يتبقى أي فواتير
                            CreateNewInvoice();
                        }

                        RefreshInvoicesDropdown();
                    }
                }
                else if (_openInvoices.Count == 1)
                {
                    MessageBox.Show("لا يمكن إغلاق الفاتورة الوحيدة المفتوحة", "تنبيه");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إغلاق الفاتورة: {ex.Message}", "خطأ");
            }
        }
        private void CloseCurrentInvoice()
        {
            try
            {
                if (_currentInvoice != null && _openInvoices.Count > 1)
                {
                    var result = MessageBox.Show($"هل تريد إغلاق الفاتورة {_currentInvoice.InvoiceNumber}؟",
                                               "إغلاق الفاتورة",
                                               MessageBoxButtons.YesNo,
                                               MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // حفظ الفاتورة الحالية أولاً
                        SaveCurrentInvoiceToOpenList();

                        // إزالة الفاتورة من القائمة المفتوحة
                        _openInvoices.Remove(_currentInvoice);

                        // تحميل فاتورة أخرى (الأولى مثلاً)
                        if (_openInvoices.Count > 0)
                        {
                            LoadInvoice(_openInvoices[0]);
                        }
                        else
                        {
                            // إنشاء فاتورة جديدة إذا لم يتبقى أي فواتير
                            CreateNewInvoice();
                        }

                        RefreshInvoicesDropdown();

                        MessageBox.Show($"تم إغلاق الفاتورة: {_currentInvoice.InvoiceNumber}",
                                      "تم الإغلاق",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);
                    }
                }
                else if (_openInvoices.Count == 1)
                {
                    MessageBox.Show("لا يمكن إغلاق الفاتورة الوحيدة المفتوحة", "تنبيه",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("لا توجد فواتير مفتوحة", "تنبيه",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إغلاق الفاتورة: {ex.Message}", "خطأ");
            }
        }
        private void MainSalesForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                OpenProductSearch();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape) // 🔥 حدث جديد لزر Esc
            {
                CloseCurrentInvoice();
                e.Handled = true;
            }
        }
        // حدث زر إضافة/تعديل العميل
        private void BtnCustomerAction_Click(object sender, EventArgs e)
        {
            if (btnCustomerAction.Text == "إضافة عميل")
            {
                // فتح شاشة إضافة عميل جديد
                AddNewCustomer();
            }
            else
            {
                // فتح شاشة تعديل العميل المحدد
                EditSelectedCustomer();
            }
        }

        // دالة إضافة عميل جديد
        private void AddNewCustomer()
        {
            using (var inputForm = new InputDialogForm("إضافة عميل جديد", "أدخل اسم العميل"))
            {
                if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(inputForm.InputText))
                {
                    MessageBox.Show($"سيتم إضافة العميل: {inputForm.InputText}",
                                    "إضافة عميل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        // دالة تعديل العميل المحدد
        private void EditSelectedCustomer()
        {
            if (cmbCustomers.SelectedItem is Customer selectedCustomer)
            {
                using (var inputForm = new InputDialogForm("تعديل العميل", "عدل اسم العميل", selectedCustomer.CustomerName))
                {
                    if (inputForm.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(inputForm.InputText))
                    {
                        // استخدام InputText مباشرة بدلاً من newName
                        selectedCustomer.CustomerName = inputForm.InputText;

                        // تحديث الكومبو باستخدام الدالة الجديدة
                        RefreshCustomersCombo();

                        MessageBox.Show($"تم تعديل العميل إلى: {inputForm.InputText}",
                                        "تم التعديل", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
        private void RefreshCustomersCombo()
        {
            try
            {
                var customers = DataInitializer.GetCustomers();
                cmbCustomers.DataSource = null;
                cmbCustomers.DataSource = customers;
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerId";

                // إعادة تعيين النص الافتراضي
                cmbCustomers.SelectedIndex = -1;
                cmbCustomers.Text = "🔍 ابحث عن عميل...";
                UpdateCustomerButtonText();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحديث العملاء: {ex.Message}", "خطأ",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadComboBoxes()
        {
            try
            {
                // 1. تعبئة كومبو العملاء
                var customers = DataInitializer.GetCustomers();
                cmbCustomers.DataSource = customers;
                cmbCustomers.DisplayMember = "CustomerName";
                cmbCustomers.ValueMember = "CustomerId";

                // 2. إعداد النص الافتراضي بعد تعيين DataSource
                cmbCustomers.SelectedIndex = -1;
                cmbCustomers.Text = "🔍 ابحث عن عميل...";

                // 3. أحداث بسيطة
                cmbCustomers.Enter += CmbCustomers_Enter;
                cmbCustomers.Leave += CmbCustomers_Leave;
                cmbCustomers.SelectedIndexChanged += CmbCustomers_SelectedIndexChanged;

                // 4. تحديث الزر أول مرة
                UpdateCustomerButtonText();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ خطأ في تحميل البيانات: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // عندما يدخل المستخدم إلى الكومبو
        private void CmbCustomers_Enter(object sender, EventArgs e)
        {
            if (cmbCustomers.Text == "🔍 ابحث عن عميل...")
            {
                cmbCustomers.Text = "";
            }
        }

        // عندما يخرج المستخدم من الكومبو
        private void CmbCustomers_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbCustomers.Text) || cmbCustomers.SelectedIndex == -1)
            {
                cmbCustomers.Text = "🔍 ابحث عن عميل...";
            }
        }

        // حدث اختيار العميل
        private void CmbCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateCustomerButtonText();
        }

        // دالة تحديث الزر
        private void UpdateCustomerButtonText()
        {
            if (cmbCustomers.SelectedIndex >= 0 && cmbCustomers.Text != "🔍 ابحث عن عميل...")
            {
                btnCustomerAction.Text = "تعديل العميل";
                btnCustomerAction.FillColor = Color.FromArgb(255, 128, 0);
            }
            else
            {
                btnCustomerAction.Text = "إضافة عميل";
                btnCustomerAction.FillColor = Color.FromArgb(76, 175, 80);
            }
        }
        private void CmbCustomers_DropDownClosed(object sender, EventArgs e)
        {
            UpdateCustomerButtonText();
        }
        private void CmbCustomers_KeyUp(object sender, KeyEventArgs e)
        {
            var combo = sender as Guna2ComboBox;
            string searchText = combo.Text.ToLower();

            var allCustomers = DataInitializer.GetCustomers();

            if (!string.IsNullOrWhiteSpace(searchText) && searchText != "🔍 ابحث عن عميل...")
            {
                var filteredCustomers = allCustomers.Where(c =>
                    c.CustomerName.ToLower().Contains(searchText)).ToList();

                combo.DataSource = null;
                combo.DataSource = filteredCustomers;
                combo.DisplayMember = "CustomerName";
                combo.ValueMember = "CustomerId";
                combo.DroppedDown = true; // إظهار القائمة أثناء الكتابة
            }
            else
            {
                // إعادة تعيين البيانات الأصلية
                var allWithDefault = new List<Customer>();
                allWithDefault.Add(new Customer { CustomerId = 0, CustomerName = "🔍 ابحث عن عميل..." });
                allWithDefault.AddRange(allCustomers);

                combo.DataSource = allWithDefault;
                combo.SelectedIndex = 0;
            }
        }
        // حدث عند فتح القائمة
        private void CmbCustomers_DropDown(object sender, EventArgs e)
        {
            if (cmbCustomers.SelectedIndex == 0)
            {
                cmbCustomers.SelectedIndex = -1;
                cmbCustomers.Text = "";
            }
        }



        private void BtnMinimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                BtnMaximize.Text = "□"; // أيقونة التكبير
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                BtnMaximize.Text = "❐"; // أيقونة الاستعادة
            }
        }

        private void lblDateTime_Click(object sender, EventArgs e)
        {

        }

        private void txtDateTime_TextChanged(object sender, EventArgs e)
        {
            string currentDate = DateTime.Now.ToString("yyyy/MM/dd");
            string currentTime = DateTime.Now.ToString("hh:mm:ss tt");
            txtDateTime.Text = $"{currentTime} - {currentDate}";
        }
        private void UpdateDateTime()
        {
            string currentDate = DateTime.Now.ToString("yyyy/MM/dd");
            string currentTime = DateTime.Now.ToString("hh:mm:ss tt");


            txtDateTime.Text = $"{currentTime} - {currentDate}";
        }

        private void timerDateTime_Tick(object sender, EventArgs e)
        {
            UpdateDateTime();
        }
        // 🔧 فتح شاشة البحث
        private void OpenProductSearch()
        {
            using (var searchForm = new ProductSearchForm(this))
            {
                if (searchForm.ShowDialog() == DialogResult.OK && searchForm.SelectedProduct != null)
                {
                    AddProductToInvoice(searchForm.SelectedProduct);
                }
            }
        }

        // 🔧 إضافة الصنف للفاتورة

        private void AddProductToInvoice(dynamic product)
        {
            try
            {
                var productUnits = (List<ProductUnit>)product.ProductUnits;
                var mainUnit = productUnits.FirstOrDefault(u => u.UnitType == 1);

                string productName = product.ProductName;

                // البحث إذا كان الصنف موجوداً مسبقاً
                bool productExists = false;
                foreach (DataGridViewRow row in dgvInvoice.Rows)
                {
                    if (!row.IsNewRow && row.Cells["colProduct"].Value?.ToString() == productName)
                    {
                        decimal currentQty = GetCellDecimalValue(row, "colQuantity");
                        row.Cells["colQuantity"].Value = currentQty + 1;
                        productExists = true;
                        CalculateRowTotals(row.Index);
                        break;
                    }
                }

                if (!productExists)
                {
                    int newRowIndex = dgvInvoice.Rows.Add();
                    var newRow = dgvInvoice.Rows[newRowIndex];

                    // 🔥 جميع القيم مأخوذة من البيانات الفعلية
                    newRow.Cells["colInvoiceNo"].Value = _currentInvoice?.InvoiceNumber;
                    newRow.Cells["colProduct"].Value = productName;
                    newRow.Cells["colQuantity"].Value = 1;
                    newRow.Cells["colUnit"].Value = mainUnit != null ? GetUnitName(mainUnit.UnitId) : "";
                    newRow.Cells["colUnitPrice"].Value = mainUnit?.SalePrice;
                    newRow.Cells["colTax"].Value = 0; // يبدأ من صفر - المستخدم يعدلها
                    newRow.Cells["colDiscount"].Value = 0; // يبدأ من صفر - المستخدم يعدلها

                    CalculateRowTotals(newRowIndex);
                }

                UpdateSummaryCard();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إضافة الصنف: {ex.Message}", "خطأ");
            }
        }
        private string GetUnitName(int unitId)
        {
            var units = DataInitializer.GetUnits();
            return units.FirstOrDefault(u => u.UnitId == unitId)?.UnitName ?? "";
        }

        private void dgvInvoiceItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pnlInvoice_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnOpenSearchItems_Click(object sender, EventArgs e)
        {
            OpenProductSearch();
        }

        private Invoice ConvertGridToInvoice()
        {
            var invoice = new Invoice();
            invoice.Date = DateTime.Now;

            // تعيين العميل إذا كان محدداً
            if (cmbCustomers.SelectedItem is Customer selectedCustomer)
            {
                invoice.Customer = selectedCustomer;
                invoice.CustomerId = selectedCustomer.CustomerId;
            }

            invoice.InvoiceDetails = new List<InvoiceDetail>();
            invoice.BranchId = 1; // فرع افتراضي

            // تحويل صفوف DataGridView إلى InvoiceDetails
            for (int i = 0; i < dgvInvoice.Rows.Count; i++)
            {
                var row = dgvInvoice.Rows[i];
                if (row.IsNewRow) continue;

                var detail = new InvoiceDetail
                {
                    LineNumber = i + 1,
                    ProductName = row.Cells["colProduct"].Value?.ToString() ?? "",
                    Quantity = GetDecimalValue(row.Cells["colQuantity"].Value),
                    UnitPrice = GetDecimalValue(row.Cells["colUnitPrice"].Value),
                    Total = GetDecimalValue(row.Cells["colTotal1"].Value),
                    TaxPercent = GetDecimalValue(row.Cells["colTax"].Value),
                    DiscountPercent = GetDecimalValue(row.Cells["colDiscount"].Value),
                    NetTotal = GetDecimalValue(row.Cells["colFinalTotal"].Value),
                    UnitName = row.Cells["colUnit"].Value?.ToString() ?? "",
                    BranchId = 1
                };

                invoice.InvoiceDetails.Add(detail);
            }

            return invoice;
        }

        // دالة مساعدة لتحويل القيم
        private decimal GetDecimalValue(object value)
        {
            if (value == null) return 0;
            try
            {
                return Convert.ToDecimal(value);
            }
            catch
            {
                return 0;
            }
        }
        private void btnSaveInvoice_Click(object sender, EventArgs e)
        {
            SaveCurrentInvoiceToOpenList();
            CreateNewInvoice();
            UpdateSummaryCard();
        }
        private void lblVAT_Click(object sender, EventArgs e)
        {

        }
        private void UpdateSummaryCard()
        {
            try
            {
                decimal subtotal = 0;
                decimal discount = 0;
                decimal vat = 0;
                decimal total = 0;

                // حساب المجاميع من الجدول
                foreach (DataGridViewRow row in dgvInvoice.Rows)
                {
                    if (row.IsNewRow) continue;

                    decimal rowTotal = GetCellDecimalValue(row, "colTotal1");
                    decimal rowDiscount = GetCellDecimalValue(row, "colDiscount");
                    decimal rowTax = GetCellDecimalValue(row, "colTax");

                    subtotal += rowTotal;
                    discount += rowTotal * (rowDiscount / 100);
                    vat += rowTotal * (rowTax / 100);
                }

                total = subtotal - discount + vat;

                // تحديث العناصر
                if (lblSubtotal != null)
                    lblSubtotal.Text = $"السعر الكامل: {subtotal:N2} ر.س";

                if (lblDiscount != null)
                    lblDiscount.Text = $"الخصم: {discount:N2} ر.س";

                if (lblVAT != null)
                    lblVAT.Text = $"VAT (15%): {vat:N2} ر.س";

                if (lblTotal != null)
                    lblTotal.Text = $"الإجمالي النهائي: {total:N2} ر.س";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث بطاقة الملخص: {ex.Message}");
            }
        }

        private void cmbOpenInvoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (cmbOpenInvoices.SelectedItem is Invoice selectedInvoice)
                {
                    // تحميل الفاتورة المحددة
                    LoadInvoice(selectedInvoice);

                    Console.WriteLine($"✅ تم تحميل الفاتورة: {selectedInvoice.InvoiceNumber}");
                }
                else if (cmbOpenInvoices.SelectedIndex == -1)
                {
                    Console.WriteLine("⚠️ لم يتم اختيار فاتورة");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تحميل الفاتورة: {ex.Message}", "خطأ");
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pnlCardDetails_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtCardNumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtExpiryDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCVV_TextChanged(object sender, EventArgs e)
        {

        }

        //احداث قائمة طرق الدفع والمبلغ المدفوع 
        private void SetupPaymentEvents()
        {
            // ربط أحداث تغيير الاختيار
            rbCash.CheckedChanged += PaymentMethod_CheckedChanged;
            rbCard.CheckedChanged += PaymentMethod_CheckedChanged;
            rbBankTransfer.CheckedChanged += PaymentMethod_CheckedChanged;
            rbLater.CheckedChanged += PaymentMethod_CheckedChanged;
        }

        private void PaymentMethod_CheckedChanged(object sender, EventArgs e)
        {
            // إخفاء جميع الـ Panels أولاً
            pnlCardDetails.Visible = false;
            pnlBankDetails.Visible = false;
            pnlLaterPayment.Visible = false;

            // إظهار الـ Panel المناسب حسب الاختيار
            if (rbCard.Checked)
            {
                pnlCardDetails.Visible = true;
                AdjustPanelPositions();
            }
            else if (rbBankTransfer.Checked)
            {
                pnlBankDetails.Visible = true;
                AdjustPanelPositions();
            }
            else if (rbLater.Checked)
            {
                pnlLaterPayment.Visible = true;
                AdjustPanelPositions();
            }
        }

        private void AdjustPanelPositions()
        {
            // ضبط موقع زر التنفيذ حسب الـ Panel الظاهر
            int baseY = 130;

            if (pnlCardDetails.Visible)
                baseY += pnlCardDetails.Height + 10;
            else if (pnlBankDetails.Visible)
                baseY += pnlBankDetails.Height + 10;
            else if (pnlLaterPayment.Visible)
                baseY += pnlLaterPayment.Height + 10;

            btnProcessPayment.Location = new Point(80, baseY);

            // تعديل حجم الـ Panel الرئيسي
            pnlPaymentOptions.Height = baseY + 50;
        }
        private bool ValidatePaymentData()
        {
            // التحقق من المبلغ المدفوع
            decimal paid = GetDecimalValue(txtAmountPaid.Text);
            if (paid <= 0)
            {
                MessageBox.Show("يرجى إدخال مبلغ مدفوع صحيح", "مبلغ غير صحيح");
                txtAmountPaid.Focus();
                return false;
            }

            // التحقق من بيانات البطاقة
            if (rbCard.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtCardNumber.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم البطاقة", "بيانات ناقصة");
                    txtCardNumber.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtExpiryDate.Text))
                {
                    MessageBox.Show("يرجى إدخال تاريخ الانتهاء", "بيانات ناقصة");
                    txtExpiryDate.Focus();
                    return false;
                }

                // تحقق إضافي من تنسيق رقم البطاقة
                if (txtCardNumber.Text.Replace(" ", "").Length < 16)
                {
                    MessageBox.Show("رقم البطاقة يجب أن يكون 16 رقم على الأقل", "رقم بطاقة غير صحيح");
                    txtCardNumber.Focus();
                    return false;
                }
            }

            // التحقق من بيانات التحويل البنكي
            if (rbBankTransfer.Checked)
            {
                if (cmbBanks.SelectedIndex == -1)
                {
                    MessageBox.Show("يرجى اختيار البنك", "بيانات ناقصة");
                    cmbBanks.Focus();
                    return false;
                }

                if (string.IsNullOrWhiteSpace(txtAccountNumber.Text))
                {
                    MessageBox.Show("يرجى إدخال رقم الحساب", "بيانات ناقصة");
                    txtAccountNumber.Focus();
                    return false;
                }
            }

            // التحقق من الدفع الآجل
            if (rbLater.Checked)
            {
                if (dtpDueDate.Value <= DateTime.Today)
                {
                    MessageBox.Show("يرجى اختيار تاريخ مستقبلي للاستحقاق", "تاريخ غير صحيح");
                    dtpDueDate.Focus();
                    return false;
                }
            }

            return true;
        }
        //حذث حساب الباقي من القيمة 
        private void txtAmountPaid_TextChanged(object sender, EventArgs e)
        {
            CalculateChange();
        }
        private void ResetPaymentFields()
        {
            try
            {
                // إعادة تعيين حقول المبالغ
                if (txtAmountPaid != null)
                    txtAmountPaid.Text = "0.00";

                if (txtChange != null)
                    txtChange.Text = "0.00";

                // إعادة تعيين حقول البطاقة
                if (txtCardNumber != null)
                    txtCardNumber.Text = "";

                if (txtExpiryDate != null)
                    txtExpiryDate.Text = "";

                if (txtCVV != null)
                    txtCVV.Text = "";

                // إعادة تعيين حقول التحويل البنكي
                if (cmbBanks != null)
                    cmbBanks.SelectedIndex = -1;

                if (txtAccountNumber != null)
                    txtAccountNumber.Text = "";

                // إعادة تعيين تاريخ الاستحقاق
                if (dtpDueDate != null)
                    dtpDueDate.Value = DateTime.Today.AddDays(7); // أسبوع من اليوم

                // العودة للدفع النقدي كخيار افتراضي
                if (rbCash != null)
                    rbCash.Checked = true;

                // إخفاء جميع الـ Panels التفصيلية
                if (pnlCardDetails != null)
                    pnlCardDetails.Visible = false;

                if (pnlBankDetails != null)
                    pnlBankDetails.Visible = false;

                if (pnlLaterPayment != null)
                    pnlLaterPayment.Visible = false;

                // إعادة ضبط حجم الـ Panel الرئيسي
                if (pnlPaymentOptions != null && btnProcessPayment != null)
                {
                    btnProcessPayment.Location = new Point(80, 130);
                    pnlPaymentOptions.Height = 200;
                }

                Console.WriteLine("✅ تم إعادة تعيين حقول الدفع");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في إعادة تعيين حقول الدفع: {ex.Message}");
            }
        }
        private void CalculateChange()
        {
            try
            {
                decimal NetTotal = CalculateTotal();
                decimal paid = GetDecimalValue(txtAmountPaid.Text);
                decimal change = paid - NetTotal;

                if (txtChange != null)
                {
                    txtChange.Text = change >= 0 ? change.ToString("N2") : "0.00";

                    // تغيير لون النص حسب القيمة
                    if (change < 0)
                        txtChange.ForeColor = Color.Red;
                    else
                        txtChange.ForeColor = Color.Green;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في حساب الباقي: {ex.Message}");
            }
        }
        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من وجود أصناف في الفاتورة أولاً
                if (dgvInvoice.Rows.Count == 0 || (dgvInvoice.Rows.Count == 1 && dgvInvoice.Rows[0].IsNewRow))
                {
                    MessageBox.Show("لا توجد أصناف في الفاتورة", "فاتورة فارغة");
                    return;
                }

                // التحقق من بيانات الدفع
                if (!ValidatePaymentData())
                    return;

                // حساب الإجمالي والباقي
                decimal total = CalculateTotal();
                decimal paid = GetDecimalValue(txtAmountPaid.Text);
                decimal change = paid - total;

                // التحقق من أن المبلغ المدفوع كافي
                if (paid < total)
                {
                    MessageBox.Show($"المبلغ المدفوع غير كافي\nالإجمالي: {total:N2} ر.س\nالمدفوع: {paid:N2} ر.س", "خطأ في الدفع");
                    txtAmountPaid.Focus();
                    return;
                }

                // تنفيذ عملية الدفع
                ProcessPayment(total, paid, change);

                // رسالة نجاح
                string paymentMethod = GetSelectedPaymentMethod();
                MessageBox.Show($"تم عملية الدفع بنجاح!\nالطريقة: {paymentMethod}\nالباقي: {change:N2} ر.س", "تم الدفع");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في عملية الدفع: {ex.Message}", "خطأ");
            }
        }//دالة حساب الاجمالي الخاصة بطرق الدفع 
        private decimal CalculateTotal()
        {
            try
            {
                decimal total = 0;

                // حساب الإجمالي من الجدول
                foreach (DataGridViewRow row in dgvInvoice.Rows)
                {
                    if (row.IsNewRow) continue;

                    // استخدام القيمة من عمود الإجمالي النهائي
                    decimal rowTotal = GetCellDecimalValue(row, "colFinalTotal");
                    total += rowTotal;
                }

                return total;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في حساب الإجمالي: {ex.Message}");
                return 0;
            }
        }
        private void ProcessPayment(decimal total, decimal paid, decimal change)
        {
            try
            {
                // الحصول على طريقة الدفع المختارة
                string paymentMethod = GetSelectedPaymentMethod();

                // الحصول على البيانات الإضافية حسب طريقة الدفع
                string paymentDetails = GetPaymentDetails();

                // تحديث الباقي
                if (txtChange != null)
                    txtChange.Text = change.ToString("N2");

                // هنا يمكنك إضافة منطق حفظ بيانات الدفع في قاعدة البيانات
                SavePaymentToDatabase(total, paid, change, paymentMethod, paymentDetails);

                // إعادة تعيين الحقول بعد اكتمال الدفع
                ResetPaymentFields();

                // إعادة تعيين الفاتورة بعد الدفع (اختياري)
                ResetInvoiceAfterPayment();

                Console.WriteLine($"✅ تمت عملية الدفع: {paymentMethod} - المبلغ: {total:N2}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في معالجة الدفع: {ex.Message}");
            }
        }
        private string GetPaymentDetails()
        {
            var details = new List<string>();

            if (rbCard.Checked)
            {
                if (!string.IsNullOrWhiteSpace(txtCardNumber.Text))
                    details.Add($"البطاقة: {MaskCardNumber(txtCardNumber.Text)}");

                if (!string.IsNullOrWhiteSpace(txtExpiryDate.Text))
                    details.Add($"الانتهاء: {txtExpiryDate.Text}");
            }
            else if (rbBankTransfer.Checked)
            {
                if (cmbBanks.SelectedItem != null)
                    details.Add($"البنك: {cmbBanks.SelectedItem}");

                if (!string.IsNullOrWhiteSpace(txtAccountNumber.Text))
                    details.Add($"الحساب: {txtAccountNumber.Text}");
            }
            else if (rbLater.Checked)
            {
                details.Add($"الاستحقاق: {dtpDueDate.Value:yyyy/MM/dd}");
            }

            return string.Join(" - ", details);
        }
        private string MaskCardNumber(string cardNumber)
        {
            // إخفاء أرقام البطاقة للأمان (إظهار أول 4 وأخر 4 أرقام فقط)
            if (cardNumber.Length >= 8)
            {
                string firstFour = cardNumber.Substring(0, 4);
                string lastFour = cardNumber.Substring(cardNumber.Length - 4);
                return $"{firstFour} **** **** {lastFour}";
            }
            return cardNumber;
        }
        private void SavePaymentToDatabase(decimal total, decimal paid, decimal change, string method, string details)
        {
            // TODO: هنا يمكنك إضافة كود لحفظ بيانات الدفع في قاعدة البيانات
            // هذا كود مؤقت للعرض فقط

            Console.WriteLine($"💾 حفظ بيانات الدفع:");
            Console.WriteLine($"   - الإجمالي: {total:N2}");
            Console.WriteLine($"   - المدفوع: {paid:N2}");
            Console.WriteLine($"   - الباقي: {change:N2}");
            Console.WriteLine($"   - الطريقة: {method}");
            Console.WriteLine($"   - التفاصيل: {details}");
        }
        private void ResetInvoiceAfterPayment()
        {
            try
            {
                // مسح الجدول بعد اكتمال الدفع
                dgvInvoice.Rows.Clear();

                // إعادة تعيين العميل
                if (cmbCustomers != null)
                {
                    cmbCustomers.SelectedIndex = -1;
                    cmbCustomers.Text = "🔍 ابحث عن عميل...";
                }

                // تحديث بطاقة الملخص
                UpdateSummaryCard();

                // إنشاء فاتورة جديدة تلقائياً (اختياري)
                // CreateNewInvoice();

                Console.WriteLine("✅ تم إعادة تعيين الفاتورة بعد الدفع");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في إعادة تعيين الفاتورة: {ex.Message}");
            }
        }
        // الحدث الخاص عند اختيار طريقة الدفع 
        private string GetSelectedPaymentMethod()
            {
                if (rbCash.Checked) return "نقدي";
                if (rbCard.Checked) return "بطاقة ائتمان";
                if (rbBankTransfer.Checked) return "تحويل بنكي";
                if (rbLater.Checked) return "دفع آجل";
                return "غير محدد";
            }
        private void SetupAmountPaidDoubleClick()
        {
            if (txtAmountPaid != null)
            {
                // إضافة حدث النقر المزدوج
                txtAmountPaid.DoubleClick += TxtAmountPaid_DoubleClick;

                // إضافة تلميح للمستخدم
                var toolTip = new ToolTip();
                toolTip.SetToolTip(txtAmountPaid, "💡 انقر نقرتين لتعيين المبلغ الكامل تلقائياً");
            }
        }

        private void TxtAmountPaid_DoubleClick(object sender, EventArgs e)
        {
            FillWithTotalAmount();
        }

        private void FillWithTotalAmount()
        {
            try
            {
                decimal total = CalculateTotal();

                if (total > 0)
                {
                    txtAmountPaid.Text = total.ToString("N2");

                    // تحريك المؤشر لنهاية النص
                    txtAmountPaid.SelectionStart = txtAmountPaid.Text.Length;

                    // رسالة توضيحية سريعة
                    ShowQuickMessage($"✅ تم تعبئة المبلغ الكامل: {total:N2} ر.س");

                    // صوت تنبيه لطيف (اختياري)
                    SystemSounds.Beep.Play();
                }
                else
                {
                    ShowQuickMessage("⚠️ لا يوجد مبلغ في الفاتورة");
                }
            }
            catch (Exception ex)
            {
                ShowQuickMessage($"❌ خطأ: {ex.Message}");
            }
        }
        private void ShowQuickMessage(string message)
        {
            // عرض رسالة سريعة لمدة ثانيتين
            var toolTip = new ToolTip();
            toolTip.Show(message, txtAmountPaid, 0, -30, 2000);
        }
        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnPrintInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من وجود أصناف في الفاتورة
                if (!HasInvoiceItems())
                {
                    MessageBox.Show("لا توجد أصناف في الفاتورة للطباعة", "فاتورة فارغة");
                    return;
                }

                // عرض خيارات الطباعة
                ShowPrintOptions();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ");
            }
        }

        private bool HasInvoiceItems()
        {
            return dgvInvoice.Rows.Count > 0 &&
                   !(dgvInvoice.Rows.Count == 1 && dgvInvoice.Rows[0].IsNewRow);
        }
        //دالة خيارات الطباعة 
        private void ShowPrintOptions()
        {
            // إنشاء قائمة الخيارات
            var printMenu = new ContextMenuStrip();

            // معاينة قبل الطباعة
            var previewItem = new ToolStripMenuItem("👁️ معاينة قبل الطباعة");
            previewItem.Click += (s, e) => PrintInvoice(true);
            printMenu.Items.Add(previewItem);

            // طباعة مباشرة
            var printItem = new ToolStripMenuItem("🖨️ طباعة مباشرة");
            printItem.Click += (s, e) => PrintInvoice(false);
            printMenu.Items.Add(printItem);

            // عرض القائمة
            printMenu.Show(Cursor.Position);
        }//دالةالطباعة
        private void PrintInvoice(bool showPreview)
        {
            try
            {
                // إنشاء مستند الطباعة
                PrintDocument printDoc = new PrintDocument();
                printDoc.PrintPage += new PrintPageEventHandler(PrintInvoicePage);

                // إعداد إعدادات الطباعة
                printDoc.DocumentName = $"فاتورة - {_currentInvoice.InvoiceNumber}";

                if (showPreview)
                {
                    // معاينة قبل الطباعة
                    PrintPreviewDialog preview = new PrintPreviewDialog();
                    preview.Document = printDoc;
                    preview.ShowDialog();
                }
                else
                {
                    // طباعة مباشرة
                    PrintDialog printDialog = new PrintDialog();
                    printDialog.Document = printDoc;

                    if (printDialog.ShowDialog() == DialogResult.OK)
                    {
                        printDoc.Print();
                        MessageBox.Show("تمت طباعة الفاتورة بنجاح", "تم الطباعة");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في الطباعة: {ex.Message}", "خطأ");
            }
        }

        private void PrintInvoicePage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics graphics = e.Graphics;
                Font titleFont = new Font("Tahoma", 16, FontStyle.Bold);
                Font headerFont = new Font("Tahoma", 12, FontStyle.Bold);
                Font normalFont = new Font("Tahoma", 10);
                Font smallFont = new Font("Tahoma", 9);

                float yPos = 50;
                float leftMargin = 50;
                float rightMargin = e.PageBounds.Width - 50;

                // 🎯 رأس الفاتورة
                DrawHeader(graphics, titleFont, normalFont, ref yPos, leftMargin, rightMargin);

                // 📋 جدول الأصناف - 🔥 صححت هنا بتمرير e
                yPos += 20;
                DrawItemsTable(graphics, headerFont, normalFont, smallFont, ref yPos, leftMargin, rightMargin, e);

                // 💰 الملخص والمجموع
                yPos += 20;
                DrawSummary(graphics, headerFont, normalFont, ref yPos, leftMargin, rightMargin);

                // 🏁 التذييلة
                yPos += 30;
                DrawFooter(graphics, smallFont, ref yPos, leftMargin, rightMargin, e.PageBounds.Height);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في تصميم الفاتورة: {ex.Message}", "خطأ");
            }
        }
        private void DrawItemsTable(Graphics graphics, Font headerFont, Font normalFont, Font smallFont, ref float yPos, float leftMargin, float rightMargin, PrintPageEventArgs e)
        {
            // عناوين الجدول
            float[] columnWidths = { 40, 150, 60, 60, 70, 70 };
            string[] headers = { "م", "الصنف", "الكمية", "السعر", "الخصم", "الإجمالي" };

            float xPos = leftMargin;
            for (int i = 0; i < headers.Length; i++)
            {
                graphics.DrawString(headers[i], headerFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[i];
            }
            yPos += 25;

            // خط تحت العناوين
            graphics.DrawLine(new Pen(Color.Black, 1), leftMargin, yPos, rightMargin, yPos);
            yPos += 10;

            // بيانات الأصناف
            int rowNumber = 1;
            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;

                if (yPos > 700)
                {
                    e.HasMorePages = true;
                    return;
                }

                xPos = leftMargin;

                graphics.DrawString(rowNumber.ToString(), normalFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[0];

                graphics.DrawString(row.Cells["colProduct"].Value?.ToString() ?? "", smallFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[1];

                graphics.DrawString(GetCellDecimalValue(row, "colQuantity").ToString("N0"), normalFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[2];

                graphics.DrawString(GetCellDecimalValue(row, "colUnitPrice").ToString("N2"), normalFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[3];

                graphics.DrawString(GetCellDecimalValue(row, "colDiscount").ToString("N1") + "%", normalFont, Brushes.Black, xPos, yPos);
                xPos += columnWidths[4];

                graphics.DrawString(GetCellDecimalValue(row, "colFinalTotal").ToString("N2"), normalFont, Brushes.Black, xPos, yPos);

                yPos += 20;
                rowNumber++;
            }

            e.HasMorePages = false;
        }

        private void DrawSummary(Graphics graphics, Font headerFont, Font normalFont, ref float yPos, float leftMargin, float rightMargin)
        {
            graphics.DrawLine(new Pen(Color.Black, 1), leftMargin, yPos, rightMargin, yPos);
            yPos += 15;

            decimal total = CalculateTotal();
            decimal discount = CalculateTotalDiscount();
            decimal vat = CalculateTotalVAT();
            decimal netTotal = total + vat - discount;

            graphics.DrawString("الإجمالي:", headerFont, Brushes.Black, rightMargin - 500, yPos);
            graphics.DrawString(total.ToString("N2") + " ر.س", normalFont, Brushes.Black, rightMargin - 400, yPos);
            yPos += 20;

            graphics.DrawString("الخصم:", headerFont, Brushes.Black, rightMargin - 500, yPos);
            graphics.DrawString(discount.ToString("N2") + " ر.س", normalFont, Brushes.Black, rightMargin - 400, yPos);
            yPos += 20;

            graphics.DrawString("الضريبة:", headerFont, Brushes.Black, rightMargin - 500, yPos);
            graphics.DrawString(vat.ToString("N2") + " ر.س", normalFont, Brushes.Black, rightMargin -400, yPos);
            yPos += 20;

            graphics.DrawString("الصافي:", headerFont, Brushes.Black, rightMargin - 500, yPos);
            graphics.DrawString(netTotal.ToString("N2") + " ر.س", headerFont, Brushes.Black, rightMargin - 400, yPos);
        }
        private void DrawHeader(Graphics graphics, Font titleFont, Font normalFont, ref float yPos, float leftMargin, float rightMargin)
        {
            // عنوان الفاتورة
            string title = $"فاتورة بيع - {_currentInvoice.InvoiceNumber}";
            graphics.DrawString(title, titleFont, Brushes.Black, leftMargin, yPos);
            yPos += 30;

            // معلومات المتجر
            graphics.DrawString("متجر الأمل للتجارة", normalFont, Brushes.Black, leftMargin, yPos);
            graphics.DrawString(DateTime.Now.ToString("yyyy/MM/dd HH:mm"), normalFont, Brushes.Black, rightMargin - 100, yPos);
            yPos += 20;

            // معلومات العميل
            if (_currentInvoice.Customer != null)
            {
                graphics.DrawString($"العميل: {_currentInvoice.Customer.CustomerName}", normalFont, Brushes.Black, leftMargin, yPos);
                if (!string.IsNullOrEmpty(_currentInvoice.Customer.PhoneNumber))
                {
                    graphics.DrawString($"هاتف: {_currentInvoice.Customer.PhoneNumber}", normalFont, Brushes.Black, rightMargin - 150, yPos);
                }
            }
            yPos += 25;

            // خط فاصل
            graphics.DrawLine(new Pen(Color.Black, 2), leftMargin, yPos, rightMargin, yPos);
        }

       private void DrawFooter(Graphics graphics, Font smallFont, ref float yPos, float leftMargin, float rightMargin, float pageHeight)
        {
            // تذييلة الصفحة
            string footer = "شكراً لتعاملكم معنا - للاستفسار: 0551234567";
            graphics.DrawString(footer, smallFont, Brushes.Black, leftMargin, pageHeight - 50);
        }
        private decimal CalculateTotalDiscount()
        {
            decimal discount = 0;
            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;
                decimal rowTotal = GetCellDecimalValue(row, "colTotal1");
                decimal rowDiscount = GetCellDecimalValue(row, "colDiscount");
                discount += rowTotal * (rowDiscount / 100);
            }
            return discount;
        }

        private decimal CalculateTotalVAT()
        {
            decimal vat = 0;
            foreach (DataGridViewRow row in dgvInvoice.Rows)
            {
                if (row.IsNewRow) continue;
                decimal rowTotal = GetCellDecimalValue(row, "colTotal1");
                decimal rowTax = GetCellDecimalValue(row, "colTax");
                vat += rowTotal * (rowTax / 100);
            }
            return vat;
        }

        private void btnAddNewInvoice_Click(object sender, EventArgs e)
        {
            try
            {
                // التحقق من عدد الفواتير المفتوحة
                if (_openInvoices.Count >= 6)
                {
                    MessageBox.Show("يمكنك فتح maximum 6 فواتير في نفس الوقت", "حد أقصى",
                                   MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // التحقق إذا كانت الفاتورة الحالية تحتوي على بيانات
                bool hasCurrentInvoiceData = HasInvoiceItems();

                if (hasCurrentInvoiceData)
                {
                    // سؤال المستخدم إذا كان يريد حفظ الفاتورة الحالية
                    var result = MessageBox.Show("الفاتورة الحالية تحتوي على بيانات. هل تريد حفظها قبل إنشاء فاتورة جديدة؟",
                                                "حفظ الفاتورة الحالية",
                                                MessageBoxButtons.YesNoCancel,
                                                MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // حفظ الفاتورة الحالية
                        SaveCurrentInvoice();
                    }
                    else if (result == DialogResult.Cancel)
                    {
                        // إلغاء العملية
                        return;
                    }
                    // إذا قال "No" نستمر بدون حفظ
                }

                // إنشاء فاتورة جديدة
                CreateNewInvoice();

                // رسالة تأكيد
                MessageBox.Show($"تم إنشاء فاتورة جديدة: {_currentInvoice.InvoiceNumber}",
                               "فاتورة جديدة",
                               MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في إنشاء فاتورة جديدة: {ex.Message}", "خطأ",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveCurrentInvoice()
        {
            try
            {
                if (_currentInvoice != null && HasInvoiceItems())
                {
                    _currentInvoice = ConvertGridToInvoice();
                    var result = _invoiceService.SaveInvoice(_currentInvoice, 0);

                    if (result.IsSuccess && result.Invoice != null)
                    {
                        // تحديث الفاتورة في القائمة بالمعلومات المحفوظة
                        var existingInvoice = _openInvoices.FirstOrDefault(i => i.InvoiceNumber == _currentInvoice.InvoiceNumber);
                        if (existingInvoice != null)
                        {
                            existingInvoice.InvoiceDetails = _currentInvoice.InvoiceDetails;
                            existingInvoice.Total = _currentInvoice.Total;
                            existingInvoice.Tax = _currentInvoice.Tax;
                            existingInvoice.Discount = _currentInvoice.Discount;
                            existingInvoice.NetTotal = _currentInvoice.NetTotal;
                        }

                        Console.WriteLine($"✅ تم حفظ الفاتورة: {_currentInvoice.InvoiceNumber}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ خطأ في حفظ الفاتورة الحالية: {ex.Message}");
            }
        }



        private void lblinvoiceTitle_Click(object sender, EventArgs e)
        {

        }

        private void dgvInvoice_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void cmbCustomers_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void btnOpenDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.Show();
            this.Hide();
        }


        //********************************************************


        // هنا الاكواد الخاصة بمرحلة الربط مع قواعد البيانات 
        //قم بتفعيلها والتعديل عليها بما يناسبك 
        //********************************************************

        // إضافة رقم فاتورة تلقائي من قاعدة البيانات
        //private string GenerateInvoiceNumber()
        //{
        //    // ستحتاج استدعاء دالة من قاعدة البيانات
        //    // return database.GetNextInvoiceNumber();
        //    return "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
        //}

        //// تحميل الأصناف والوحدات من قاعدة البيانات
        //private void LoadProductsFromDatabase()
        //{
        //    // products = database.GetAllProducts();
        //    // units = database.GetAllUnits();
        //}
        //*********************************************************
        //public bool SaveCompleteInvoice()
        //{
        //    try
        //    {
        //        string invoiceNo = GenerateInvoiceNumber();
        //        decimal invoiceTotal = 0;

        //        foreach (DataGridViewRow row in dgvInvoice.Rows)
        //        {
        //            if (!row.IsNewRow)
        //            {
        //                // تجميع البيانات من الجدول
        //                var invoiceDetail = new InvoiceDetail
        //                {
        //                    InvoiceNo = invoiceNo,
        //                    ProductName = row.Cells["colProduct"].Value?.ToString(),
        //                    Quantity = Convert.ToDecimal(row.Cells["colQuantity"].Value),
        //                    UnitPrice = Convert.ToDecimal(row.Cells["colUnitPrice"].Value),
        //                    Total = Convert.ToDecimal(row.Cells["colFinalTotal"].Value),
        //                    // ... باقي الحقول
        //                };

        //                // حفظ في قاعدة البيانات
        //                // database.SaveInvoiceDetail(invoiceDetail);

        //                invoiceTotal += invoiceDetail.Total;
        //            }
        //        }

        //        // حفظ رأس الفاتورة
        //        // database.SaveInvoiceHeader(invoiceNo, invoiceTotal, ...);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"خطأ في الحفظ: {ex.Message}");
        //        return false;
        //    }
        //}
        //************************************************************
    }
}