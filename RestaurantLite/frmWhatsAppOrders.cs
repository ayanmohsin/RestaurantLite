using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace RestaurantLite
{
    public class frmWhatsAppOrders : Form
    {
        // ── Controls ──────────────────────────────────────────────────────────────
        private Panel _headerPanel;
        private DataGridView _grid;
        private Panel _actionPanel;
        private Label _lblCount;
        private WhatsAppOrder _printOrder;

        private readonly List<WhatsAppOrder> _orders = new List<WhatsAppOrder>();
        private readonly HashSet<int> _blinkingRows = new HashSet<int>();
        private System.Windows.Forms.Timer _blinkTimer;
        private bool _blinkOn;

        // Grid column indexes
        private const int COL_ID = 0, COL_TIME = 1, COL_CUSTOMER = 2, COL_PHONE = 3,
                          COL_ITEMS = 4, COL_TOTAL = 5, COL_ADDRESS = 6, COL_NOTE = 7, COL_STATUS = 8;

        public frmWhatsAppOrders()
        {
            BuildUI();

            _blinkTimer = new System.Windows.Forms.Timer { Interval = 500 };
            _blinkTimer.Tick += (s, e) => BlinkTick();
            _blinkTimer.Start();

            WhatsAppServerClient.OnNewOrder += OnNewOrderArrived;
            LoadOrdersAsync();
        }

        // ── UI Construction ───────────────────────────────────────────────────────
        private void BuildUI()
        {
            Text = "WhatsApp Orders";
            Size = new Size(1200, 700);
            MinimumSize = new Size(900, 500);
            BackColor = Color.FromArgb(245, 247, 250);
            Font = new Font("Segoe UI", 9f);
            StartPosition = FormStartPosition.CenterScreen;

            // ── Header ──
            _headerPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(18, 140, 126),
                Padding = new Padding(12, 0, 12, 0)
            };
            var lblTitle = new Label
            {
                Text = "📱  WhatsApp Orders",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true, Location = new Point(14, 13)
            };
            _lblCount = new Label
            {
                Text = "Loading…",
                ForeColor = Color.FromArgb(200, 255, 200),
                Font = new Font("Segoe UI", 10f),
                AutoSize = true, Location = new Point(240, 17)
            };
            var btnRefresh = HdrBtn("⟳ Refresh", 1020);
            btnRefresh.Click += (s, e) => LoadOrdersAsync();
            var btnStaff = HdrBtn("🛵 Delivery Staff", 1110);
            btnStaff.Width = 140;
            btnStaff.Click += (s, e) => { using (var f = new frmDeliveryPersons()) f.ShowDialog(this); };
            _headerPanel.Controls.AddRange(new Control[] { lblTitle, _lblCount, btnRefresh, btnStaff });

            // ── Grid ──
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.FromArgb(245, 247, 250),
                GridColor = Color.FromArgb(220, 225, 230),
                Font = new Font("Segoe UI", 9f),
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 38 }
            };
            _grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 37, 41);
            _grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            _grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            _grid.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            _grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            _grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            _grid.EnableHeadersVisualStyles = false;

            AddCol(COL_ID,       "#",            50,  false);
            AddCol(COL_TIME,     "Time",         115, false);
            AddCol(COL_CUSTOMER, "Customer",     130, false);
            AddCol(COL_PHONE,    "Phone",        120, false);
            AddCol(COL_ITEMS,    "Items",        300, true);
            AddCol(COL_TOTAL,    "Total",         80, false);
            AddCol(COL_ADDRESS,  "Address",      200, true);
            AddCol(COL_NOTE,     "Instructions",  140, true);
            AddCol(COL_STATUS,   "Status",        90, false);

            _grid.SelectionChanged += (s, e) => RefreshActionPanel();
            _grid.CellFormatting += OnCellFormatting;

            // ── Action Panel (bottom) ──
            _actionPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 56,
                BackColor = Color.FromArgb(33, 37, 41),
                Padding = new Padding(10, 0, 10, 0)
            };

            Controls.Add(_grid);
            Controls.Add(_actionPanel);
            Controls.Add(_headerPanel);
        }

        private void AddCol(int index, string header, int width, bool wrap)
        {
            var col = new DataGridViewTextBoxColumn
            {
                HeaderText = header,
                Width = width,
                MinimumWidth = 40,
                DefaultCellStyle = { WrapMode = wrap ? DataGridViewTriState.True : DataGridViewTriState.False }
            };
            _grid.Columns.Insert(index, col);
        }

        private Button HdrBtn(string text, int x)
        {
            var b = new Button
            {
                Text = text, FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White, BackColor = Color.FromArgb(10, 100, 90),
                Size = new Size(90, 30), Location = new Point(x, 11),
                Cursor = Cursors.Hand, Font = new Font("Segoe UI", 9f)
            };
            b.FlatAppearance.BorderColor = Color.FromArgb(10, 100, 90);
            return b;
        }

        // ── Load orders ───────────────────────────────────────────────────────────
        private async void LoadOrdersAsync()
        {
            try
            {
                _lblCount.Text = "Loading…";
                var http = new System.Net.Http.HttpClient { BaseAddress = new Uri(WhatsAppServerClient.BaseUrl + "/") };
                var resp = await http.GetAsync("api/orders");
                if (!resp.IsSuccessStatusCode) { _lblCount.Text = "Server unreachable"; return; }

                var json = await resp.Content.ReadAsStringAsync();
                var orders = JsonConvert.DeserializeObject<List<WhatsAppOrder>>(json);
                if (orders == null) return;

                _orders.Clear();
                _orders.AddRange(orders);
                _blinkingRows.Clear();

                RebuildGrid();
                UpdateCount();
            }
            catch (Exception ex) { _lblCount.Text = "Error: " + ex.Message; }
        }

        private void RebuildGrid()
        {
            _grid.SuspendLayout();
            _grid.Rows.Clear();
            foreach (var o in _orders)
                AddRow(o);
            _grid.ResumeLayout();
            RefreshActionPanel();
        }

        private void AddRow(WhatsAppOrder o)
        {
            int idx = _grid.Rows.Add(
                o.OrderId,
                o.CreatedAt.ToLocalTime().ToString("hh:mm tt  dd-MMM"),
                o.CustomerName ?? "",
                o.Phone ?? "",
                ParseItemsShort(o.OrderItemsJson),
                $"Rs. {o.TotalAmount:N0}",
                o.DeliveryAddress ?? "",
                o.SpecialInstructions ?? "",
                (o.Status ?? "pending").ToUpper()
            );
            _grid.Rows[idx].Tag = o;
        }

        private void UpdateRow(WhatsAppOrder o)
        {
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.Tag is WhatsAppOrder existing && existing.OrderId == o.OrderId)
                {
                    row.Cells[COL_STATUS].Value = (o.Status ?? "").ToUpper();
                    row.Tag = o;
                    row.DefaultCellStyle.BackColor = Color.Empty;
                    return;
                }
            }
            // Not found — add new row at top
            _orders.Insert(0, o);
            RebuildGrid();
        }

        // ── New order from polling ────────────────────────────────────────────────
        private void OnNewOrderArrived(WhatsAppOrder order)
        {
            if (InvokeRequired) { Invoke(new Action(() => OnNewOrderArrived(order))); return; }

            if (!_orders.Exists(x => x.OrderId == order.OrderId))
            {
                _orders.Insert(0, order);
                RebuildGrid();
            }

            // Blink the row
            foreach (DataGridViewRow row in _grid.Rows)
                if (row.Tag is WhatsAppOrder o && o.OrderId == order.OrderId)
                    _blinkingRows.Add(row.Index);

            UpdateCount();
            WindowState = FormWindowState.Normal;
            BringToFront(); Activate();
            System.Media.SystemSounds.Exclamation.Play();
        }

        // ── Cell formatting (status color) ────────────────────────────────────────
        private void OnCellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex != COL_STATUS) return;
            var row = _grid.Rows[e.RowIndex];
            if (!(row.Tag is WhatsAppOrder o)) return;
            e.CellStyle.ForeColor = Color.White;
            e.CellStyle.BackColor = GetStatusColor(o.Status);
            e.CellStyle.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        // ── Action panel based on selected row ───────────────────────────────────
        private void RefreshActionPanel()
        {
            _actionPanel.Controls.Clear();

            var sel = SelectedOrder();
            if (sel == null)
            {
                var lbl = new Label { Text = "Order select karein", ForeColor = Color.Gray, AutoSize = true, Location = new Point(14, 18) };
                _actionPanel.Controls.Add(lbl);
                return;
            }

            int x = 10;
            string status = (sel.Status ?? "pending").ToLower();

            switch (status)
            {
                case "pending":
                    AddActionBtn("✅ Accept", Color.FromArgb(25, 135, 84), ref x, async () => await ChangeStatus(sel, "accepted"));
                    AddActionBtn("❌ Reject", Color.FromArgb(220, 53, 69), ref x, async () => await RejectOrder(sel));
                    break;

                case "accepted":
                    AddStatusLbl("✅ Accepted", Color.FromArgb(25, 135, 84), ref x);
                    AddActionBtn("🍽 Order Ready", Color.FromArgb(13, 110, 253), ref x, async () => await ChangeStatus(sel, "ready"));
                    break;

                case "ready":
                    AddStatusLbl("🍽 Ready", Color.FromArgb(13, 110, 253), ref x);
                    var cmb = new ComboBox { Location = new Point(x, 13), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9f), ForeColor = Color.Black };
                    frmDeliveryPersons.FillComboBox(cmb);
                    if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
                    _actionPanel.Controls.Add(cmb);
                    x += 230;
                    AddActionBtn("🛵 Dispatch", Color.FromArgb(102, 16, 242), ref x, async () =>
                    {
                        if (cmb.SelectedItem is DeliveryPerson dp && !string.IsNullOrWhiteSpace(dp.Name))
                        {
                            if (Confirm($"{dp.Name} ko assign karein?"))
                                await DispatchOrder(sel, dp.Name, dp.Mobile);
                        }
                        else MessageBox.Show("Pehle delivery person select karein.");
                    });
                    break;

                case "dispatched":
                    AddStatusLbl("🛵 Dispatched", Color.FromArgb(102, 16, 242), ref x);
                    AddActionBtn("✅ Mark Delivered", Color.FromArgb(25, 135, 84), ref x, async () => await ChangeStatus(sel, "delivered"));
                    break;

                case "delivered":
                    AddStatusLbl("✅ Delivered", Color.FromArgb(25, 135, 84), ref x);
                    break;

                case "cancelled":
                case "rejected":
                    AddStatusLbl("❌ Rejected", Color.FromArgb(220, 53, 69), ref x);
                    break;
            }

            // Print always visible
            AddActionBtn("🖨 Print", Color.FromArgb(108, 117, 125), ref x, () => PrintOrder(sel));

            // Customer + order info on right
            var info = new Label
            {
                Text = $"#{sel.OrderId}  |  {sel.CustomerName}  |  {sel.Phone}  |  Rs. {sel.TotalAmount:N0}",
                ForeColor = Color.FromArgb(180, 180, 180),
                AutoSize = true, Location = new Point(x + 20, 18),
                Font = new Font("Segoe UI", 9f)
            };
            _actionPanel.Controls.Add(info);
        }

        private void AddActionBtn(string text, Color color, ref int x, Action onClick)
        {
            var b = new Button
            {
                Text = text, BackColor = color, ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat, Location = new Point(x, 11),
                Size = new Size(text.Length > 12 ? 140 : 110, 32),
                Font = new Font("Segoe UI", 9f), Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => onClick();
            _actionPanel.Controls.Add(b);
            x += b.Width + 8;
        }

        private void AddStatusLbl(string text, Color color, ref int x)
        {
            var lbl = new Label
            {
                Text = text, ForeColor = color, AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Location = new Point(x, 17)
            };
            _actionPanel.Controls.Add(lbl);
            x += lbl.PreferredWidth + 20;
        }

        private WhatsAppOrder SelectedOrder()
        {
            if (_grid.SelectedRows.Count == 0) return null;
            return _grid.SelectedRows[0].Tag as WhatsAppOrder;
        }

        // ── Status Actions ────────────────────────────────────────────────────────
        private async System.Threading.Tasks.Task ChangeStatus(WhatsAppOrder order, string newStatus)
        {
            try
            {
                await WhatsAppServerClient.UpdateOrderStatusAsync(order.OrderId, newStatus);
                order.Status = newStatus;
                _blinkingRows.Clear();
                UpdateRow(order);
                UpdateCount();
                RefreshActionPanel();
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private async System.Threading.Tasks.Task DispatchOrder(WhatsAppOrder order, string name, string phone)
        {
            try
            {
                await WhatsAppServerClient.DispatchOrderAsync(order.OrderId, name, phone);
                order.Status = "dispatched";
                UpdateRow(order);
                UpdateCount();
                RefreshActionPanel();
                MessageBox.Show($"Dispatched! {name} ko assign kiya gaya. Customer ko WhatsApp message send ho gaya. ✅");
            }
            catch (Exception ex) { MessageBox.Show("Dispatch error: " + ex.Message); }
        }

        private async System.Threading.Tasks.Task RejectOrder(WhatsAppOrder order)
        {
            try
            {
                string reason = ShowInputDialog("Reject karne ki wajah (optional):", "Order Reject");
                if (reason == null) return;
                await WhatsAppServerClient.RejectOrderAsync(order.OrderId, reason);
                order.Status = "rejected";
                _blinkingRows.Remove(GetRowIndex(order.OrderId));
                UpdateRow(order);
                UpdateCount();
                RefreshActionPanel();
                MessageBox.Show("Order reject ho gaya. Customer ko WhatsApp message send ho gaya. ✅");
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private int GetRowIndex(int orderId)
        {
            foreach (DataGridViewRow row in _grid.Rows)
                if (row.Tag is WhatsAppOrder o && o.OrderId == orderId) return row.Index;
            return -1;
        }

        // ── Blink new orders ──────────────────────────────────────────────────────
        private void BlinkTick()
        {
            _blinkOn = !_blinkOn;
            foreach (int idx in _blinkingRows)
            {
                if (idx >= _grid.Rows.Count) continue;
                _grid.Rows[idx].DefaultCellStyle.BackColor = _blinkOn ? Color.FromArgb(255, 243, 180) : Color.Empty;
            }
        }

        // ── Count ─────────────────────────────────────────────────────────────────
        private void UpdateCount()
        {
            int active = 0;
            foreach (var o in _orders)
                if (o.Status == "pending" || o.Status == "accepted" || o.Status == "ready") active++;
            _lblCount.Text = $"{active} active order{(active != 1 ? "s" : "")}";
        }

        // ── Print ─────────────────────────────────────────────────────────────────
        private void PrintOrder(WhatsAppOrder order)
        {
            _printOrder = order;
            var pd = new PrintDocument();
            pd.PrintPage += OnPrintPage;
            var preview = new PrintPreviewDialog { Document = pd, Width = 500, Height = 650, Text = $"Order #{order.OrderId}" };
            preview.ShowDialog(this);
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            if (_printOrder == null) return;
            var g = e.Graphics; float y = 20; float pageW = e.PageBounds.Width;
            void Line(string text, Font f, bool center = false)
            {
                float x2 = center ? (pageW - g.MeasureString(text, f).Width) / 2 : 20;
                g.DrawString(text, f, Brushes.Black, x2, y); y += f.GetHeight(g) + 3;
            }
            var fBig = new Font("Courier New", 13f, FontStyle.Bold);
            var fBold = new Font("Courier New", 10f, FontStyle.Bold);
            var fNorm = new Font("Courier New", 10f);
            var div = new string('-', 38);
            Line(Company._Company?.CompanyName ?? "Restaurant", fBig, center: true);
            Line(div, fNorm, center: true);
            Line($"WhatsApp Order #{_printOrder.OrderId}", fBold);
            Line($"Date: {_printOrder.CreatedAt.ToLocalTime():dd-MMM-yyyy  hh:mm tt}", fNorm);
            Line($"Customer: {_printOrder.CustomerName}", fNorm);
            Line($"Phone: {_printOrder.Phone}", fNorm);
            Line(div, fNorm); Line("ITEMS:", fBold);
            try
            {
                var items = JsonConvert.DeserializeObject<List<dynamic>>(_printOrder.OrderItemsJson ?? "[]");
                if (items != null)
                    foreach (var i in items)
                    {
                        string name = ((string)i["item"].ToString()).PadRight(22);
                        string qty = $"x{i["quantity"]}";
                        string amt = $"Rs.{(decimal)i["unit_price"] * (int)i["quantity"]:N0}";
                        Line($"  {name}{qty.PadLeft(4)}  {amt.PadLeft(8)}", fNorm);
                    }
            }
            catch { }
            Line(div, fNorm);
            Line($"TOTAL:   Rs. {_printOrder.TotalAmount:N0}".PadLeft(30), fBold);
            Line(div, fNorm);
            if (!string.IsNullOrWhiteSpace(_printOrder.DeliveryAddress)) Line("Address: " + _printOrder.DeliveryAddress, fNorm);
            if (!string.IsNullOrWhiteSpace(_printOrder.SpecialInstructions)) Line("Note: " + _printOrder.SpecialInstructions, fNorm);
            Line("", fNorm); Line("Shukriya! Thank you 🙏", fBold, center: true);
        }

        // ── Helpers ───────────────────────────────────────────────────────────────
        private static string ParseItemsShort(string json)
        {
            var parts = new List<string>();
            try
            {
                var items = JsonConvert.DeserializeObject<List<dynamic>>(json ?? "[]");
                if (items != null)
                    foreach (var i in items)
                        parts.Add($"{i["item"]} x{i["quantity"]}");
            }
            catch { }
            return string.Join("\n", parts);
        }

        private static Color GetStatusColor(string status)
        {
            switch ((status ?? "").ToLower())
            {
                case "pending":    return Color.FromArgb(255, 193, 7);
                case "accepted":   return Color.FromArgb(13, 110, 253);
                case "ready":      return Color.FromArgb(25, 135, 84);
                case "dispatched": return Color.FromArgb(102, 16, 242);
                case "delivered":  return Color.FromArgb(25, 135, 84);
                case "cancelled":
                case "rejected":   return Color.FromArgb(220, 53, 69);
                default:           return Color.Gray;
            }
        }

        private static string ShowInputDialog(string prompt, string title)
        {
            Form dlg = new Form { Text = title, Width = 400, Height = 150, StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.FixedDialog, MinimizeBox = false, MaximizeBox = false };
            Label lbl = new Label { Text = prompt, Left = 10, Top = 15, Width = 360 };
            TextBox txt = new TextBox { Left = 10, Top = 40, Width = 360 };
            Button ok = new Button { Text = "OK", Left = 200, Top = 75, Width = 80, DialogResult = DialogResult.OK };
            Button cancel = new Button { Text = "Cancel", Left = 290, Top = 75, Width = 80, DialogResult = DialogResult.Cancel };
            dlg.Controls.AddRange(new Control[] { lbl, txt, ok, cancel });
            dlg.AcceptButton = ok; dlg.CancelButton = cancel;
            return dlg.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : null;
        }

        private static bool Confirm(string msg)
            => MessageBox.Show(msg, "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            WhatsAppServerClient.OnNewOrder -= OnNewOrderArrived;
            _blinkTimer?.Stop();
            base.OnFormClosing(e);
        }
    }

    public class DeliveryPerson
    {
        public string Name { get; }
        public string Mobile { get; }
        public DeliveryPerson(string name, string mobile) { Name = name; Mobile = mobile; }
        public override string ToString() => string.IsNullOrWhiteSpace(Mobile) ? Name : $"{Name}  ({Mobile})";
    }
}
