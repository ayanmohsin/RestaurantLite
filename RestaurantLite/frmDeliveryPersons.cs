using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace RestaurantLite
{
    public class frmDeliveryPersons : Form
    {
        private DataGridView _grid;
        private TextBox _txtName;
        private TextBox _txtMobile;
        private Button _btnAdd;
        private Button _btnSave;
        private Button _btnDelete;
        private Label _lblMsg;

        public frmDeliveryPersons()
        {
            BuildUI();
            EnsureTable();
            LoadData();
        }

        // ── UI ────────────────────────────────────────────────────────────────────
        private void BuildUI()
        {
            Text = "Delivery Staff Management";
            Size = new Size(560, 480);
            MinimumSize = new Size(480, 400);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            // Header
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(18, 140, 126)
            };
            header.Controls.Add(new Label
            {
                Text = "🛵  Delivery Staff",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(14, 12)
            });

            // Add panel
            var addPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 56,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(10, 0, 10, 0)
            };

            var lblName = new Label { Text = "Naam:", AutoSize = true, Location = new Point(12, 18), ForeColor = Color.FromArgb(60, 60, 60) };
            _txtName = new TextBox { Location = new Point(65, 15), Width = 150, Font = new Font("Segoe UI", 9.5f) };

            var lblMob = new Label { Text = "Mobile:", AutoSize = true, Location = new Point(228, 18), ForeColor = Color.FromArgb(60, 60, 60) };
            _txtMobile = new TextBox { Location = new Point(283, 15), Width = 130, Font = new Font("Segoe UI", 9.5f) };

            _btnAdd = new Button
            {
                Text = "+ Add",
                Location = new Point(424, 13),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(18, 140, 126),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            _btnAdd.FlatAppearance.BorderSize = 0;
            _btnAdd.Click += BtnAdd_Click;

            addPanel.Controls.AddRange(new Control[] { lblName, _txtName, lblMob, _txtMobile, _btnAdd });

            // Message label
            _lblMsg = new Label
            {
                Dock = DockStyle.Top,
                Height = 22,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.FromArgb(25, 135, 84)
            };

            // Grid
            _grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9.5f),
                GridColor = Color.FromArgb(230, 230, 230),
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 242, 245),
                    ForeColor = Color.FromArgb(50, 50, 50),
                    Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                    Padding = new Padding(6, 0, 0, 0)
                },
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Padding = new Padding(6, 4, 6, 4),
                    SelectionBackColor = Color.FromArgb(209, 236, 241),
                    SelectionForeColor = Color.Black
                }
            };
            _grid.CellEndEdit += (s, e) => _btnSave.Enabled = true;

            // Columns
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RecNo",
                HeaderText = "ID",
                ReadOnly = true,
                FillWeight = 10,
                DefaultCellStyle = new DataGridViewCellStyle { ForeColor = Color.Gray }
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "Naam",
                FillWeight = 50
            });
            _grid.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Mobile",
                HeaderText = "Mobile Number",
                FillWeight = 40
            });

            // Bottom buttons
            var bottomPanel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 46,
                BackColor = Color.FromArgb(248, 249, 250),
                Padding = new Padding(10, 7, 10, 0)
            };

            _btnSave = new Button
            {
                Text = "💾  Save Changes",
                Location = new Point(10, 8),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(13, 110, 253),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _btnSave.FlatAppearance.BorderSize = 0;
            _btnSave.Click += BtnSave_Click;

            _btnDelete = new Button
            {
                Text = "🗑  Delete",
                Location = new Point(160, 8),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(220, 53, 69),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            _btnDelete.FlatAppearance.BorderSize = 0;
            _btnDelete.Click += BtnDelete_Click;

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(420, 8),
                Size = new Size(90, 30),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f),
                Cursor = Cursors.Hand
            };
            btnClose.Click += (s, e) => Close();

            bottomPanel.Controls.AddRange(new Control[] { _btnSave, _btnDelete, btnClose });

            Controls.Add(_grid);
            Controls.Add(_lblMsg);
            Controls.Add(addPanel);
            Controls.Add(header);
            Controls.Add(bottomPanel);
        }

        // ── Table creation ────────────────────────────────────────────────────────
        private static void EnsureTable()
        {
            var dal = new clsDataAccessLayer();
            dal.CreateTableIfNotExists("DeliveryStaff",
                @"CREATE TABLE DeliveryStaff (
                    RecNo   INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
                    Name    NVARCHAR(100)     NOT NULL,
                    Mobile  NVARCHAR(20)      NOT NULL,
                    Status  NCHAR(1)          NOT NULL DEFAULT 'A'
                )");
        }

        // ── Load ──────────────────────────────────────────────────────────────────
        private void LoadData()
        {
            _grid.Rows.Clear();
            var dal = new clsDataAccessLayer();
            string err = "";
            var ds = dal.GetDataSet("SELECT RecNo, Name, Mobile FROM DeliveryStaff WHERE Status = 'A' ORDER BY Name", ref err);
            if (ds?.Tables.Count > 0)
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    _grid.Rows.Add(row["RecNo"], row["Name"].ToString(), row["Mobile"].ToString());
                }
            }
            _btnSave.Enabled = false;
            ShowMsg("");
        }

        // ── Add ───────────────────────────────────────────────────────────────────
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            string name = _txtName.Text.Trim();
            string mobile = _txtMobile.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            { ShowMsg("Naam likhein.", error: true); _txtName.Focus(); return; }

            if (string.IsNullOrWhiteSpace(mobile))
            { ShowMsg("Mobile number likhein.", error: true); _txtMobile.Focus(); return; }

            var dal = new clsDataAccessLayer();
            var result = dal.MultipleDML(
                $"INSERT INTO DeliveryStaff (Name, Mobile, Status) VALUES ('{Esc(name)}', '{Esc(mobile)}', 'A')",
                "", "");

            if (result.ErrorString != "OK")
            { ShowMsg("Error: " + result.ErrorString, error: true); return; }

            _txtName.Clear();
            _txtMobile.Clear();
            _txtName.Focus();
            LoadData();
            ShowMsg($"'{name}' add ho gaya ✅");
        }

        // ── Save (inline edits) ───────────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            var queries = new List<string>();
            foreach (DataGridViewRow row in _grid.Rows)
            {
                if (row.IsNewRow) continue;
                int recNo = Convert.ToInt32(row.Cells["RecNo"].Value);
                string name = row.Cells["Name"].Value?.ToString().Trim() ?? "";
                string mobile = row.Cells["Mobile"].Value?.ToString().Trim() ?? "";
                if (string.IsNullOrWhiteSpace(name)) continue;
                queries.Add($"UPDATE DeliveryStaff SET Name='{Esc(name)}', Mobile='{Esc(mobile)}' WHERE RecNo={recNo}");
            }

            if (queries.Count == 0) return;

            var dal = new clsDataAccessLayer();
            var result = dal.MultipleDML(string.Join(";", queries), "", "");

            if (result.ErrorString != "OK")
            { ShowMsg("Error: " + result.ErrorString, error: true); return; }

            LoadData();
            ShowMsg("Changes save ho gayi ✅");
        }

        // ── Delete ────────────────────────────────────────────────────────────────
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (_grid.CurrentRow == null) return;

            string name = _grid.CurrentRow.Cells["Name"].Value?.ToString() ?? "";
            if (MessageBox.Show($"'{name}' ko delete karein?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            int recNo = Convert.ToInt32(_grid.CurrentRow.Cells["RecNo"].Value);
            var dal = new clsDataAccessLayer();
            var result = dal.MultipleDML($"UPDATE DeliveryStaff SET Status='I' WHERE RecNo={recNo}", "", "");

            LoadData();
            ShowMsg(result.ErrorString != "OK" ? "Error: " + result.ErrorString : $"'{name}' delete ho gaya");
        }

        // ── Helpers ───────────────────────────────────────────────────────────────
        private void ShowMsg(string msg, bool error = false)
        {
            _lblMsg.Text = msg;
            _lblMsg.ForeColor = error ? Color.FromArgb(220, 53, 69) : Color.FromArgb(25, 135, 84);
        }

        private static string Esc(string s) => s.Replace("'", "''");

        // ── Public: load into ComboBox (used by frmWhatsAppOrders) ────────────────
        public static void FillComboBox(ComboBox cmb)
        {
            EnsureTable();
            cmb.Items.Clear();
            var dal = new clsDataAccessLayer();
            string err = "";
            var ds = dal.GetDataSet(
                "SELECT RecNo, Name, Mobile FROM DeliveryStaff WHERE Status = 'A' ORDER BY Name", ref err);

            if (ds?.Tables.Count > 0)
                foreach (DataRow row in ds.Tables[0].Rows)
                    cmb.Items.Add(new DeliveryPerson(row["Name"].ToString().Trim(), row["Mobile"].ToString().Trim()));

            if (cmb.Items.Count == 0)
                cmb.Items.Add(new DeliveryPerson("(koi staff nahi — pehle add karein)", ""));
        }
    }
}
