using RestaurantLite.QT;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace RestaurantLite
{
    public partial class frmFlavour : Form
    {
        private int _RecNo = 0;
        private DataSet _DataSource;

        public frmFlavour()
        {
            InitializeComponent();
        }

        // ── Load ──────────────────────────────────────────────────────────────
        private void frmFlavour_Load(object sender, EventArgs e)
        {
            clsDataAccessLayer cls = new clsDataAccessLayer();
            string strError = "";
            // Empty schema for binding
            DataSet ds = cls.GetDataSet("SELECT Id, CAST(Flavour AS nvarchar(200)) AS Flavour, Category FROM Flavour WHERE 1=2", ref strError);
            if (ds != null && ds.Tables.Count > 0)
            {
                ds.Tables[0].TableName = "Flavour";
                _DataSource = ds;
            }
            else
            {
                _DataSource = new DataSet();
                DataTable dt = new DataTable("Flavour");
                dt.Columns.Add("Id", typeof(int));
                dt.Columns.Add("Flavour", typeof(string));
                dt.Columns.Add("Category", typeof(int));
                _DataSource.Tables.Add(dt);
            }

            PopulateCategories();
            BindData();
            ClearAll();
        }

        // ── Populate category dropdown ────────────────────────────────────────
        private void PopulateCategories()
        {
            clsDataAccessLayer cls = new clsDataAccessLayer();
            string strError = "";
            DataSet ds = cls.GetDataSet("SELECT RecNo, Category FROM Category ORDER BY Category", ref strError);
            if (ds != null && ds.Tables.Count > 0)
            {
                lkpCategory.Properties.DataSource = ds.Tables[0];
                lkpCategory.Properties.ValueMember = "RecNo";
                lkpCategory.Properties.DisplayMember = "Category";
            }
        }

        // ── Bind controls to DataSource ───────────────────────────────────────
        private void BindData()
        {
            txtRecNo.DataBindings.Clear();
            txtFlavour.DataBindings.Clear();
            lkpCategory.DataBindings.Clear();

            txtRecNo.DataBindings.Add("Text", _DataSource.Tables[0], "Id", true, DataSourceUpdateMode.OnPropertyChanged);
            txtFlavour.DataBindings.Add("Text", _DataSource.Tables[0], "Flavour", true, DataSourceUpdateMode.OnPropertyChanged);
            lkpCategory.DataBindings.Add("EditValue", _DataSource.Tables[0], "Category", true, DataSourceUpdateMode.OnPropertyChanged);
        }

        // ── Clear / New ───────────────────────────────────────────────────────
        private void ClearAll()
        {
            _DataSource.Tables[0].Rows.Clear();
            _RecNo = 0;
            DataRow dr = _DataSource.Tables[0].NewRow();
            dr["Id"] = 0;
            dr["Flavour"] = "";
            dr["Category"] = DBNull.Value;
            _DataSource.Tables[0].Rows.Add(dr);
            txtFlavour.Focus();
        }

        // ── Save ──────────────────────────────────────────────────────────────
        private bool SaveRecord()
        {
            if (string.IsNullOrWhiteSpace(txtFlavour.Text))
            {
                MessageBox.Show("Flavour naam likhen.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (lkpCategory.EditValue == null || lkpCategory.EditValue.ToString() == "")
            {
                MessageBox.Show("Category select karein.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            clsDataAccessLayer cls = new clsDataAccessLayer();
            clsDataAccessLayer.OurResult result;
            string flavourName = txtFlavour.Text.Trim().Replace("'", "''");
            string categoryId = lkpCategory.EditValue.ToString();
            string strQuery;

            if (_RecNo == 0)
            {
                strQuery = string.Format(
                    "INSERT INTO Flavour (Flavour, Category) VALUES ('{0}', {1})",
                    flavourName, categoryId);
            }
            else
            {
                strQuery = string.Format(
                    "UPDATE Flavour SET Flavour = '{0}', Category = {1} WHERE Id = {2}",
                    flavourName, categoryId, _RecNo);
            }

            result = cls.MultipleDML(strQuery, "", "");
            if (result.ErrorString != "OK")
            {
                MessageBox.Show(result.ErrorString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Saved!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearAll();
            return true;
        }

        // ── Delete ────────────────────────────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_RecNo == 0)
            {
                MessageBox.Show("Pehle koi record select karein (View All se).", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult dr = MessageBox.Show("Kya aap sure hain delete karna chahte hain?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr != DialogResult.Yes) return;

            clsDataAccessLayer cls = new clsDataAccessLayer();
            string strQuery = string.Format("DELETE FROM Flavour WHERE Id = {0}", _RecNo);
            var result = cls.MultipleDML(strQuery, "", "");
            if (result.ErrorString != "OK")
                MessageBox.Show(result.ErrorString, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            else
                MessageBox.Show("Record deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            ClearAll();
        }

        // ── View All ──────────────────────────────────────────────────────────
        private void btnViewAll_Click(object sender, EventArgs e)
        {
            clsDataAccessLayer cls = new clsDataAccessLayer();
            string strError = "";
            string q = "SELECT f.Id, CAST(f.Flavour AS nvarchar(200)) AS Flavour, c.Category " +
                       "FROM Flavour f LEFT JOIN Category c ON f.Category = c.RecNo";
            DataSet ds = cls.GetDataSet(q, ref strError);
            if (ds == null || ds.Tables.Count == 0) return;

            frmViewAll frm = new frmViewAll();
            frm.TType = "FL";
            frm.DataSource = ds;
            List<string> cols = new List<string> { "Id", "Flavour", "Category" };
            frm.VisibleColumns = cols;
            frm.ShowDialog();

            if (frm.SelectedData != null && frm.SelectedData.Tables.Count > 0
                && frm.SelectedData.Tables[0].Rows.Count > 0)
            {
                DataRow row = frm.SelectedData.Tables[0].Rows[0];
                _RecNo = Convert.ToInt32(row["Id"]);

                // Reload the actual record from Flavour table (with integer CategoryId)
                string loadQ = string.Format(
                    "SELECT Id, CAST(Flavour AS nvarchar(200)) AS Flavour, Category FROM Flavour WHERE Id = {0}", _RecNo);
                DataSet dsLoad = cls.GetDataSet(loadQ, ref strError);
                if (dsLoad != null && dsLoad.Tables.Count > 0 && dsLoad.Tables[0].Rows.Count > 0)
                {
                    _DataSource.Tables[0].Rows.Clear();
                    _DataSource.Tables[0].ImportRow(dsLoad.Tables[0].Rows[0]);
                }
            }
        }

        // ── Button handlers ───────────────────────────────────────────────────
        private void btnSave_Click(object sender, EventArgs e) { SaveRecord(); }
        private void btnClearAll_Click(object sender, EventArgs e) { ClearAll(); }
    }
}
