using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Web.Script.Serialization;
using System.Windows.Forms;

namespace CurrencyConverterApp
{
    public partial class MainForm : Form
    {
        // أسعار أحدث يوم
        Dictionary<string, double> rates = new Dictionary<string, double>();

        // كل ملفات الأيام
        List<RatesJsonModel> allDays = new List<RatesJsonModel>();

        // أزواج المفضلة
        List<string> favorites = new List<string>();

        // نقاط الرسم التاريخي
        List<DateTime> historyDates = new List<DateTime>();
        List<double> historyRates = new List<double>();

        public MainForm()
        {
            InitializeComponent();

            // الليبلز كانت فاضية في التصميم
            label4.AutoSize = true;
            label4.Text = "تحويل العملات";
            label6.AutoSize = true;
            label6.Text = "من عملة:";
            label7.AutoSize = true;
            label7.Text = "المبلغ:";
            ladel.AutoSize = true;
            ladel.Text = "إلى عملة:";
            label8.AutoSize = true;
            label8.Text = "النتيجة:";
            lblLatestDate.AutoSize = true;
            lblUnitRate.AutoSize = true;

            // ربط الأزرار لأنها مش مربوطة في التصميم
            btnConvertAction.Click += btnConvertAction_Click;
            btnSwap.Click += btnSwap_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;
            btnShowChart.Click += btnShowChart_Click;
            btnImportJson.Click += btnImportJson_Click;
            btnUseFavoritePair.Click += btnUseFavoritePair_Click;
            btnDeleteFavoritePair.Click += btnDeleteFavoritePair_Click;
            cmbDates.SelectedIndexChanged += cmbDates_SelectedIndexChanged;
            txtAmount.TextChanged += txtAmount_TextChanged;
            cmbFromCurrency.SelectedIndexChanged += cmbFromCurrency_SelectedIndexChanged;
            cmbToCurrency.SelectedIndexChanged += cmbToCurrency_SelectedIndexChanged;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;
            pnlChart.Paint += pnlChart_Paint;

            // كل الشاشات داخل pnlContent
            pnlContent.Controls.Add(pnlConvert);
            pnlContent.Controls.Add(pnlHistory);

            LoadJsonFiles();
            FillCurrencies();
            ShowScreen("Home");
        }

        // قراءة ملفات JSON من مجلد Data
        void LoadJsonFiles()
        {
            allDays.Clear();

            string folder = Path.Combine(Application.StartupPath, "Data");
            if (!Directory.Exists(folder))
                folder = Path.Combine(Application.StartupPath, "..", "..", "Data");

            if (!Directory.Exists(folder))
            {
                MessageBox.Show("لم يتم العثور على مجلد Data");
                return;
            }

            string[] files = Directory.GetFiles(folder, "*.json");
            Array.Sort(files);

            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    RatesJsonModel data = serializer.Deserialize<RatesJsonModel>(json);

                    if (data != null && data.rates != null && data.rates.Count > 0)
                        allDays.Add(data);
                }
                catch
                {
                    MessageBox.Show("يوجد خطأ في ملف: " + Path.GetFileName(file));
                }
            }

            if (allDays.Count == 0)
                return;

            // تعبئة قائمة التواريخ
            cmbDates.Items.Clear();
            foreach (RatesJsonModel day in allDays)
                cmbDates.Items.Add(day.date);

            // أحدث يوم هو آخر ملف
            cmbDates.SelectedIndex = allDays.Count - 1;
            UseDay(allDays[allDays.Count - 1]);
        }

        // استخدام أسعار يوم معين
        void UseDay(RatesJsonModel data)
        {
            rates.Clear();
            foreach (var item in data.rates)
                rates[item.Key] = (double)item.Value;

            lblLatestDate.Text = "أحدث تاريخ للأسعار: " + data.date;
            ShowRates(data);
        }

        string CurrencyName(string code)
        {
            if (code == "USD") return "دولار أمريكي";
            if (code == "ILS") return "شيكل";
            if (code == "JOD") return "دينار أردني";
            if (code == "EGP") return "جنيه مصري";
            if (code == "SAR") return "ريال سعودي";
            if (code == "AED") return "درهم إماراتي";
            if (code == "KWD") return "دينار كويتي";
            if (code == "QAR") return "ريال قطري";
            if (code == "BHD") return "دينار بحريني";
            if (code == "OMR") return "ريال عماني";
            if (code == "TRY") return "ليرة تركية";
            return code;
        }

        // عرض الأسعار في الجدول
        void ShowRates(RatesJsonModel data)
        {
            dgvRates.Rows.Clear();
            foreach (var item in data.rates)
                dgvRates.Rows.Add(item.Key, CurrencyName(item.Key), item.Value.ToString("0.0000"));

            lblRatesCount.Text = data.rates.Count.ToString();
        }

        // تعبئة قوائم العملات
        void FillCurrencies()
        {
            cmbFromCurrency.Items.Clear();
            cmbToCurrency.Items.Clear();
            cmbHistoryCurrency.Items.Clear();

            foreach (string code in rates.Keys)
            {
                cmbFromCurrency.Items.Add(code);
                cmbToCurrency.Items.Add(code);
                if (code != "USD")
                    cmbHistoryCurrency.Items.Add(code);
            }

            if (cmbFromCurrency.Items.Contains("USD"))
                cmbFromCurrency.SelectedItem = "USD";
            if (cmbToCurrency.Items.Contains("ILS"))
                cmbToCurrency.SelectedItem = "ILS";
            if (cmbHistoryCurrency.Items.Count > 0)
                cmbHistoryCurrency.SelectedIndex = 0;

            dtpFromDate.Value = new DateTime(2026, 12, 1);
            dtpToDate.Value = new DateTime(2026, 12, 5);
        }

        // إظهار شاشة واحدة وإخفاء الباقي
        void ShowScreen(string screen)
        {
            lblTitle.Visible = screen == "Home";
            lblWelcome.Visible = screen == "Home";
            lblDesc.Visible = screen == "Home";
            lblHint.Visible = screen == "Home";

            pnlRates.Visible = screen == "Rates";
            pnlConvert.Visible = screen == "Convert";
            pnlFavorites.Visible = screen == "Favorites";
            pnlHistory.Visible = screen == "History";

            if (screen == "Rates") pnlRates.BringToFront();
            if (screen == "Convert") pnlConvert.BringToFront();
            if (screen == "Favorites") pnlFavorites.BringToFront();
            if (screen == "History") pnlHistory.BringToFront();

            // تلوين زر الشاشة الحالية
            btnHome.BackColor = Color.FromArgb(24, 52, 92);
            btnRates.BackColor = Color.FromArgb(24, 52, 92);
            btnConvert.BackColor = Color.FromArgb(24, 52, 92);
            btnFavorites.BackColor = Color.FromArgb(24, 52, 92);
            btnHistory.BackColor = Color.FromArgb(24, 52, 92);

            if (screen == "Home") btnHome.BackColor = Color.FromArgb(41, 102, 163);
            if (screen == "Rates") btnRates.BackColor = Color.FromArgb(41, 102, 163);
            if (screen == "Convert") btnConvert.BackColor = Color.FromArgb(41, 102, 163);
            if (screen == "Favorites") btnFavorites.BackColor = Color.FromArgb(41, 102, 163);
            if (screen == "History") btnHistory.BackColor = Color.FromArgb(41, 102, 163);
        }

        // عملية التحويل
        void DoConvert(bool showMessage)
        {
            if (cmbFromCurrency.SelectedItem == null || cmbToCurrency.SelectedItem == null)
                return;

            string from = cmbFromCurrency.SelectedItem.ToString();
            string to = cmbToCurrency.SelectedItem.ToString();

            // سعر الوحدة الواحدة
            double unitRate = rates[to] / rates[from];
            lblUnitRate.Text = "1 " + from + " = " + unitRate.ToString("0.000000") + " " + to;

            double amount;
            bool ok = double.TryParse(txtAmount.Text, out amount);

            if (!ok || amount < 0)
            {
                txtResult.Text = "";
                if (showMessage)
                    MessageBox.Show("اكتب مبلغاً صحيحاً وغير سالب");
                return;
            }

            double result = amount * unitRate;
            txtResult.Text = result.ToString("0.0000") + " " + to;
        }

        private void btnConvertAction_Click(object sender, EventArgs e)
        {
            DoConvert(true);
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            DoConvert(false);
        }

        private void cmbFromCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoConvert(false);
        }

        private void cmbToCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            DoConvert(false);
        }

        // تبديل العملتين
        private void btnSwap_Click(object sender, EventArgs e)
        {
            object temp = cmbFromCurrency.SelectedItem;
            cmbFromCurrency.SelectedItem = cmbToCurrency.SelectedItem;
            cmbToCurrency.SelectedItem = temp;
            DoConvert(false);
        }

        // إضافة للمفضلة
        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            string from = cmbFromCurrency.SelectedItem.ToString();
            string to = cmbToCurrency.SelectedItem.ToString();

            if (from == to)
            {
                MessageBox.Show("اختار عملتين مختلفتين");
                return;
            }

            string pair = from + " -> " + to;
            if (favorites.Contains(pair))
            {
                MessageBox.Show("موجود مسبقاً في المفضلة");
                return;
            }

            favorites.Add(pair);
            ShowFavorites();
            MessageBox.Show("تمت الإضافة للمفضلة");
        }

        void ShowFavorites()
        {
            dgvFavorites.Rows.Clear();
            foreach (string pair in favorites)
            {
                string[] parts = pair.Split('-');
                string from = parts[0].Trim();
                string to = parts[1].Replace(">", "").Trim();
                dgvFavorites.Rows.Add(from, to);
            }
        }

        void UseFavorite(int row)
        {
            if (row < 0 || row >= favorites.Count)
                return;

            string[] parts = favorites[row].Split('-');
            cmbFromCurrency.SelectedItem = parts[0].Trim();
            cmbToCurrency.SelectedItem = parts[1].Replace(">", "").Trim();
            ShowScreen("Convert");
            DoConvert(false);
        }

        private void btnUseFavoritePair_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow != null)
                UseFavorite(dgvFavorites.CurrentRow.Index);
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            UseFavorite(e.RowIndex);
        }

        private void btnDeleteFavoritePair_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null)
                return;

            int row = dgvFavorites.CurrentRow.Index;
            if (row >= 0 && row < favorites.Count)
            {
                favorites.RemoveAt(row);
                ShowFavorites();
            }
        }

        // تغيير التاريخ في شاشة الأسعار
        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = cmbDates.SelectedIndex;
            if (index >= 0 && index < allDays.Count)
                ShowRates(allDays[index]);
        }

        // استيراد ملف JSON جديد
        private void btnImportJson_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "JSON Files|*.json";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    JavaScriptSerializer serializer = new JavaScriptSerializer();
                    RatesJsonModel data = serializer.Deserialize<RatesJsonModel>(json);

                    if (data == null || data.rates == null || !data.rates.ContainsKey("USD"))
                    {
                        MessageBox.Show("ملف JSON غير صحيح");
                        return;
                    }

                    allDays.Add(data);
                    cmbDates.Items.Add(data.date);
                    cmbDates.SelectedIndex = cmbDates.Items.Count - 1;
                    UseDay(data);
                    FillCurrencies();
                    MessageBox.Show("تم استيراد الملف بنجاح");
                }
                catch
                {
                    MessageBox.Show("حدث خطأ أثناء قراءة الملف");
                }
            }
        }

        // عرض الرسم التاريخي
        private void btnShowChart_Click(object sender, EventArgs e)
        {
            historyDates.Clear();
            historyRates.Clear();

            if (dtpFromDate.Value.Date > dtpToDate.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون قبل تاريخ النهاية");
                return;
            }

            string code = cmbHistoryCurrency.SelectedItem.ToString();

            foreach (RatesJsonModel day in allDays)
            {
                DateTime date = DateTime.Parse(day.date);
                if (date >= dtpFromDate.Value.Date && date <= dtpToDate.Value.Date)
                {
                    historyDates.Add(date);
                    historyRates.Add((double)day.rates[code]);
                }
            }

            if (historyRates.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات في هذه الفترة");
                return;
            }

            double min = historyRates[0];
            double max = historyRates[0];
            double sum = 0;

            foreach (double rate in historyRates)
            {
                if (rate < min) min = rate;
                if (rate > max) max = rate;
                sum += rate;
            }

            double average = sum / historyRates.Count;
            lblHistoryStats.Text = "عدد الأيام: " + historyRates.Count +
                " | أدنى: " + min.ToString("0.0000") +
                " | أعلى: " + max.ToString("0.0000") +
                " | المتوسط: " + average.ToString("0.0000");

            pnlChart.Invalidate();
        }

        // رسم الخط
        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int left = 50;
            int top = 20;
            int width = pnlChart.Width - 70;
            int height = pnlChart.Height - 60;

            g.DrawLine(Pens.Gray, left, top, left, top + height);
            g.DrawLine(Pens.Gray, left, top + height, left + width, top + height);

            if (historyRates.Count == 0)
                return;

            double min = historyRates[0];
            double max = historyRates[0];
            foreach (double rate in historyRates)
            {
                if (rate < min) min = rate;
                if (rate > max) max = rate;
            }
            if (min == max)
            {
                min = min - 0.01;
                max = max + 0.01;
            }

            Pen pen = new Pen(Color.DarkBlue, 2);
            Point oldPoint = new Point();

            for (int i = 0; i < historyRates.Count; i++)
            {
                int x;
                if (historyRates.Count == 1)
                    x = left + width / 2;
                else
                    x = left + i * width / (historyRates.Count - 1);

                double percent = (historyRates[i] - min) / (max - min);
                int y = top + height - (int)(percent * height);

                Point point = new Point(x, y);
                g.FillEllipse(Brushes.DarkBlue, x - 3, y - 3, 6, 6);
                g.DrawString(historyDates[i].ToString("dd-MM"), this.Font, Brushes.Black, x - 15, top + height + 5);

                if (i > 0)
                    g.DrawLine(pen, oldPoint, point);

                oldPoint = point;
            }
        }

        // أزرار القائمة الجانبية
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { ShowScreen("Home"); }
        private void button3_Click(object sender, EventArgs e) { ShowScreen("Rates"); }
        private void button4_Click(object sender, EventArgs e) { ShowScreen("Convert"); }
        private void button5_Click(object sender, EventArgs e) { ShowScreen("Favorites"); }
        private void btnHistory_Click(object sender, EventArgs e) { ShowScreen("History"); }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            LoginForm login = new LoginForm();
            login.ShowDialog();
            this.Close();
        }

    }

    // شكل ملف JSON
    public class RatesJsonModel
    {
        public string date { get; set; }
        public string @base { get; set; }
        public Dictionary<string, decimal> rates { get; set; }
    }
}
