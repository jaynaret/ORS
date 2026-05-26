using System;
using System.Data;
using System.Windows.Forms;

namespace OBRS
{
    public partial class pullout : Form
    {
        public pullout()
        {
            InitializeComponent();
        }

        // ✅ Runs when form is first opened
        private void pullout_Load(object sender, EventArgs e)
        {
            loadPurpose();
        }

        // ✅ Runs every time form becomes visible again (IMPORTANT FIX)
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (this.Visible)
            {
                loadPurpose();
            }
        }

        private void btnAddpurpose_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtpurpose.Text))
            {
                MessageBox.Show("Please enter purpose first.");
                return;
            }

            string query = "INSERT INTO Tbl_purpose (purpose) VALUES ('" +
                           txtpurpose.Text.Replace("'", "''") + "')";

            bool result = CRUD.CUD(query);

            if (result)
            {
                MessageBox.Show("Successfully Added");
                txtpurpose.Clear();
                loadPurpose();
                Form activeForm = Application.OpenForms["YOUR_MAIN_FORM_NAME"];

                if (activeForm != null)
                {
                    var combo = activeForm.Controls.Find("cmbxPurposeofShipment", true);

                    if (combo.Length > 0)
                    {
                        ComboBox cmb = combo[0] as ComboBox;

                        if (cmb != null)
                        {
                            cmb.DataSource = null;
                            cmb.Items.Clear();

                            activeForm.GetType()
                                .GetMethod("loadPurposeOfShipment",
                                    System.Reflection.BindingFlags.NonPublic |
                                    System.Reflection.BindingFlags.Instance)
                                ?.Invoke(activeForm, null);
                        }
                    }
                }
            }
        }

        private void loadPurpose()
        {
            try
            {
                dtg_pullout.DataSource = null;
                dtg_pullout.Columns.Clear();

                string query = @"
                    SELECT id, purpose
                    FROM Tbl_purpose
                    ORDER BY CAST(purpose AS VARCHAR(MAX))
                ";

                BPS_LOGIN.RETRIEVEDTG_ORS(dtg_pullout, query);

                // Safety refresh
                dtg_pullout.AutoGenerateColumns = true;
                dtg_pullout.Refresh();

                // Hide ID column safely
                if (dtg_pullout.Columns.Contains("id"))
                {
                    dtg_pullout.Columns["id"].Visible = false;
                }

                // Add button column only once per reload cycle
                DataGridViewButtonColumn btnColumn = new DataGridViewButtonColumn();
                btnColumn.HeaderText = "ACTION";
                btnColumn.Name = "btnAction";
                btnColumn.Text = "Remove";
                btnColumn.UseColumnTextForButtonValue = true;

                dtg_pullout.Columns.Add(btnColumn);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void dtg_pullout_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dtg_pullout.Columns[e.ColumnIndex].Name == "btnAction")
            {
                object idValue = dtg_pullout.Rows[e.RowIndex].Cells["id"].Value;

                if (idValue == null)
                    return;

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to remove this purpose?",
                    "Remove Purpose",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    string deleteQuery =
                        "DELETE FROM Tbl_purpose WHERE id = '" + idValue.ToString() + "'";

                    CRUD.CUD(deleteQuery);

                    MessageBox.Show("Purpose removed");

                    loadPurpose();
                }
            }
        }

        private void dtg_pullout_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Not used
        }
    }
}