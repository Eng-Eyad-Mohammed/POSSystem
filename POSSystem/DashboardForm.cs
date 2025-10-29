using System;
using System.Windows.Forms;
using System.Drawing;
using System.Linq;
using Guna.UI2.WinForms;
using POSSystem.Services;

namespace POSSystem
{
    public partial class DashboardForm : Form
    {
        private string _currentUserName = "محمد أحمد"; // بيانات وهمية مؤقتة
        private string _currentUserRole = "مدير النظام"; // بيانات وهمية مؤقتة
        private Timer timerDateTime;
        private InvoiceService _invoiceService = new InvoiceService();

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
        public void SetCurrentUser(string userName, string userRole)
        {
            _currentUserName = userName;
            _currentUserRole = userRole;

            // تحديث الواجهة
            InitializeUserInfo();
        }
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
        public DashboardForm()
        {
            InitializeComponent();
            InitializeDashboard();
        }

        private void InitializeDashboard()
        {
            // 🔧 إعداد النافذة
            this.KeyPreview = true;
            this.KeyDown += DashboardForm_KeyDown;

            // 🔧 أحداث الأزرار
            SetupButtonsEvents();

            // 🔥 إضافة بيانات المستخدم
            InitializeUserInfo();
            SetupUserLabelEffects();

            // 🔧 مؤقت الوقت والتاريخ
            SetupDateTimeTimer();

            // 🔧 تحميل البيانات الأولية
            LoadDashboardData();

            // 🔧 تحديث الواجهة
            UpdateDashboardStats();

            // 🔧 تأثيرات بصرية
            SetupVisualEffects();
        }

        private void SetupButtonsEvents()
        {
            // أحداث أزرار التحكم بالنافذة
            btnClose.Click += (s, e) => CloseForm();
            BtnMinimize.Click += (s, e) => this.WindowState = FormWindowState.Minimized;
            BtnMaximize.Click += (s, e) => ToggleMaximize();

            // أحداث أزرار القائمة
            btndashboard.Click += (s, e) => ShowDashboard();
            btnsales.Click += (s, e) => OpenSalesForm();
            btnproducts.Click += (s, e) => ShowMessage("شاشة المنتجات - قيد التطوير");
            btncustomers.Click += (s, e) => ShowMessage("شاشة العملاء - قيد التطوير");
            btnreports.Click += (s, e) => ShowMessage("شاشة التقارير - قيد التطوير");
            btnsettings.Click += (s, e) => ShowMessage("شاشة الإعدادات - قيد التطوير");

            btnBackToSales.Click += (s, e) => ReturnToSalesForm();
        }

        private void ReturnToSalesForm()
        {
            try
            {
                // البحث عن نافذة المبيعات المفتوحة
                Form salesForm = Application.OpenForms.Cast<Form>()
                    .FirstOrDefault(form => form is MainSalesForm);

                if (salesForm != null)
                {
                    // إذا كانت موجودة، أظهرها
                    salesForm.Show();
                    salesForm.WindowState = FormWindowState.Normal;
                    salesForm.BringToFront();
                }
                else
                {
                    // إذا لم تكن موجودة، أنشئ جديدة
                    MainSalesForm newSalesForm = new MainSalesForm();
                    newSalesForm.Show();
                }

                this.Hide(); // إخفاء لوحة التحكم
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في العودة لشاشة المبيعات: {ex.Message}", "خطأ");
            }
        }
        private void SetupDateTimeTimer()
        {
            timerDateTime = new Timer();
            timerDateTime.Interval = 1000; // تحديث كل ثانية
            timerDateTime.Tick += (s, e) => UpdateDateTime();
            timerDateTime.Start();
            UpdateDateTime(); // تحديث فوري
        }

        private void UpdateDateTime()
        {
            string currentDate = DateTime.Now.ToString("yyyy/MM/dd");
            string currentTime = DateTime.Now.ToString("hh:mm:ss tt");
            txtDateTime.Text = $"{currentTime} - {currentDate}";
        }

        private void LoadDashboardData()
        {
            try
            {
                // تحميل البيانات من قاعدة البيانات
                // هذه بيانات تجريبية - سنربطها لاحقاً مع قاعدة البيانات
                UpdateDashboardStats();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحميل بيانات اللوحة: {ex.Message}");
            }
        }

        private void UpdateDashboardStats()
        {
            try
            {
                // 🔥 بيانات تجريبية - سنستبدلها ببيانات حقيقية من قاعدة البيانات
                decimal todaySales = GetTodaySales();
                decimal totalSales = GetTotalSales();
                int customersCount = GetCustomersCount();
                int productsCount = GetProductsCount();

                // تحديث البطاقات
                lblTodaySales.Text = $"{todaySales:N2} ر.س";
                guna2HtmlLabel1.Text = $"{totalSales:N2} ر.س"; // إجمالي المبيعات
                lblCustomers.Text = $"{customersCount}";
                lblProducts.Text = $"{productsCount}";

                // تلوين البطاقات حسب القيم
                ColorizeCards(todaySales, totalSales, customersCount, productsCount);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"خطأ في تحديث الإحصائيات: {ex.Message}");
            }
        }

        // 🔧 الدوال المساعدة - بيانات تجريبية
        private decimal GetTodaySales()
        {
            // مبيعات اليوم - ستأتي من قاعدة البيانات
            return 12500.75m;
        }

        private decimal GetTotalSales()
        {
            // إجمالي المبيعات - ستأتي من قاعدة البيانات
            return 185250.50m;
        }

        private int GetCustomersCount()
        {
            // عدد العملاء - ستأتي من قاعدة البيانات
            return 142;
        }

        private int GetProductsCount()
        {
            // عدد المنتجات - ستأتي من قاعدة البيانات
            return 89;
        }

        private void ColorizeCards(decimal todaySales, decimal totalSales, int customers, int products)
        {
            // تلوين البطاقات بناءً على القيم
            Color goodColor = Color.FromArgb(46, 204, 113);  // أخضر
            Color warningColor = Color.FromArgb(230, 126, 34); // برتقالي
            Color normalColor = Color.FromArgb(52, 152, 219); // أزرق

            // بطاقة مبيعات اليوم
            cardTodaySales.FillColor = todaySales > 10000 ? goodColor :
                                     todaySales > 5000 ? warningColor : normalColor;

            // بطاقة إجمالي المبيعات
            cardTotalSales.FillColor = totalSales > 150000 ? goodColor :
                                     totalSales > 100000 ? warningColor : normalColor;

            // بطاقة العملاء
            guna2Panel2.FillColor = customers > 100 ? goodColor :
                                  customers > 50 ? warningColor : normalColor;

            // بطاقة المنتجات
            cardProducts.FillColor = products > 80 ? goodColor :
                                   products > 40 ? warningColor : normalColor;
        }

        // 🔧 التنقل بين الشاشات
        private void ShowDashboard()
        {
            // نحن بالفعل في اللوحة
            HighlightActiveButton(btndashboard);
        }

        private void OpenSalesForm()
        {
            try
            {
                // فتح شاشة المبيعات الرئيسية
                MainSalesForm salesForm = new MainSalesForm();
                salesForm.Show();
                this.Hide(); // إخفاء اللوحة الحالية
            }
            catch (Exception ex)
            {
                MessageBox.Show($"خطأ في فتح شاشة المبيعات: {ex.Message}", "خطأ");
            }
        }

        private void HighlightActiveButton(Guna2Button activeButton)
        {
            // إعادة تعيين جميع الأزرار
            var buttons = new[] { btndashboard, btnsales, btnproducts, btncustomers, btnreports, btnsettings };

            foreach (var btn in buttons)
            {
                btn.FillColor = Color.DodgerBlue;
                btn.ShadowDecoration.Color = Color.Transparent;
            }

            // تمييز الزر النشط
            activeButton.FillColor = Color.FromArgb(0, 100, 200);
            activeButton.ShadowDecoration.Color = Color.FromArgb(0, 100, 200);
            activeButton.ShadowDecoration.Depth = 10;
        }
        private void SetupVisualEffects()
        {
            // تأثيرات عند التمرير فوق الأزرار
            var menuButtons = new[] { btndashboard, btnsales, btnproducts, btncustomers, btnreports, btnsettings };

            foreach (var btn in menuButtons)
            {
                btn.MouseEnter += (s, e) =>
                {
                    btn.FillColor = Color.FromArgb(0, 120, 215);
                };

                btn.MouseLeave += (s, e) =>
                {
                    if (btn != btndashboard) // لا تغير اللون إذا كان نشطاً
                        btn.FillColor = Color.DodgerBlue;
                };
            }

            // تأثيرات للبطاقات
            var cards = new[] { cardTodaySales, cardTotalSales, guna2Panel2, cardProducts };

            foreach (var card in cards)
            {
                card.MouseEnter += (s, e) =>
                {
                    card.ShadowDecoration.Color = Color.FromArgb(100, 100, 100);
                    card.ShadowDecoration.Depth = 15;
                };

                card.MouseLeave += (s, e) =>
                {
                    card.ShadowDecoration.Color = Color.Transparent;
                    card.ShadowDecoration.Depth = 0;
                };
            }
        }

        // 🔧 أحداث النافذة
        private void CloseForm()
        {
            if (MessageBox.Show("هل تريد إغلاق لوحة التحكم؟", "تأكيد الإغلاق",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ToggleMaximize()
        {
            if (this.WindowState == FormWindowState.Maximized)
            {
                this.WindowState = FormWindowState.Normal;
                BtnMaximize.Text = "□";
            }
            else
            {
                this.WindowState = FormWindowState.Maximized;
                BtnMaximize.Text = "❐";
            }
        }

        private void DashboardForm_KeyDown(object sender, KeyEventArgs e)
        {
            // اختصارات لوحة المفاتيح
            switch (e.KeyCode)
            {
                case Keys.F1:
                    OpenSalesForm();
                    break;
                case Keys.Escape:
                    CloseForm();
                    break;
                case Keys.F5:
                    UpdateDashboardStats(); // تحديث البيانات
                    break;
            }
        }

        private void ShowMessage(string message)
        {
            MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 🔧 أحداث التصميم (التي أنشأها المصمم تلقائياً)
        private void lblDateTime_Click(object sender, EventArgs e)
        {
            // يمكن إضافة وظيفة إضافية هنا
        }

        private void lblTodaySalesTitle_Click(object sender, EventArgs e)
        {
            // يمكن إضافة وظيفة إضافية هنا
        }

        private void lblCustomers_Click(object sender, EventArgs e)
        {
            // يمكن إضافة وظيفة إضافية هنا
        }

        private void lblCustomersTitle_Click(object sender, EventArgs e)
        {
            // يمكن إضافة وظيفة إضافية هنا
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            timerDateTime?.Stop();
            base.OnFormClosing(e);
        }

        private void lblSalesTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnBackToSales_Click(object sender, EventArgs e)
        {

        }

        private void lblTodaySales_Click(object sender, EventArgs e)
        {

        }

        private void lblProducts_Click(object sender, EventArgs e)
        {

        }

        private void chartDailySales_Click(object sender, EventArgs e)
        {

        }

        private void chartTopProducts_Click(object sender, EventArgs e)
        {

        }
    }
}