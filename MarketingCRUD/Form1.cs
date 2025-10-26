using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;


namespace MarketingCRUD
{
    public partial class Form1 : Form
    {
        string connectionString = "server=localhost;user=root;password=root;database=marketing_db;";
        public Form1()
        {
            InitializeComponent();
            LoadCampaigns();
        }
        private void LoadCampaigns()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "SELECT * FROM campaigns";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvCampaigns.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a campaign name.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "INSERT INTO campaigns (Name, Budget, StartDate, EndDate) VALUES (@Name, @Budget, @StartDate, @EndDate)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Budget", numBudget.Value);
                    cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
                    cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.Date);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Campaign added successfully!");
                    LoadCampaigns();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding campaign: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvCampaigns.CurrentRow == null)
            {
                MessageBox.Show("Please select a campaign to update.");
                return;
            }

            int id = Convert.ToInt32(dgvCampaigns.CurrentRow.Cells["Id"].Value);

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE campaigns SET Name=@Name, Budget=@Budget, StartDate=@StartDate, EndDate=@EndDate WHERE Id=@Id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtName.Text);
                    cmd.Parameters.AddWithValue("@Budget", numBudget.Value);
                    cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.Date);
                    cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.Date);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Campaign updated successfully!");
                    LoadCampaigns();
                    ClearForm();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating campaign: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCampaigns.CurrentRow == null)
            {
                MessageBox.Show("Please select a campaign to delete.");
                return;
            }

            int id = Convert.ToInt32(dgvCampaigns.CurrentRow.Cells["Id"].Value);

            if (MessageBox.Show("Are you sure you want to delete this campaign?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM campaigns WHERE Id=@Id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@Id", id);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Campaign deleted successfully!");
                        LoadCampaigns();
                        ClearForm();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting campaign: " + ex.Message);
                    }
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            numBudget.Value = 0;
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
            dgvCampaigns.ClearSelection();
        }

        private void dgvCampaigns_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtName.Text = dgvCampaigns.Rows[e.RowIndex].Cells["Name"].Value.ToString();
                numBudget.Value = Convert.ToDecimal(dgvCampaigns.Rows[e.RowIndex].Cells["Budget"].Value);
                dtpStartDate.Value = Convert.ToDateTime(dgvCampaigns.Rows[e.RowIndex].Cells["StartDate"].Value);
                dtpEndDate.Value = Convert.ToDateTime(dgvCampaigns.Rows[e.RowIndex].Cells["EndDate"].Value);
            }
        }
    }   
}
