using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TheFinalProject.Resources
{
    public partial class Coachfrm : Form
    {
        private int CurrentCoachID;
        string connectionString = @"Data Source=WIN-6E15RE0OTI2;Initial Catalog=finalprojectDB;Integrated Security=True;";

        public Coachfrm(int coachId)
        {
            InitializeComponent();
            this.CurrentCoachID = coachId;
        }

        private void Coachfrm_Load_1(object sender, EventArgs e)
        {
            LoadPendingRequests();
            LoadConfirmedSessions();
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            LoadPendingRequests();

            MessageBox.Show("Data refreshed");
        }

        private void LoadPendingRequests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();


                    string query = @"SELECT 
                                        br.RequestID, 
                                        u.username AS RequestedByUser, 
                                        br.RequestDateTime
                                     FROM BookingRequests br
                                     JOIN UsersNew u ON br.UserID = u.ID
                                     WHERE br.COACHID = @CoachID 
                                     AND br.CoachApproved IS NULL";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CoachID", CurrentCoachID);

                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridViewRequests.DataSource = dt;

                        if (dt.Rows.Count > 0)
                        {

                            dataGridViewRequests.DataSource = dt;
                        }
                        else
                        {
                            dataGridViewRequests.DataSource = null;

                        }

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading requests: " + ex.Message);
            }
        }

        private void LoadConfirmedSessions()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"SELECT 
                                        br.RequestID, 
                                        u.username AS RequestedByUser, 
                                        br.RequestDateTime,
                                        br.UserApproved
                                     FROM BookingRequests br
                                     JOIN UsersNew u ON br.UserID = u.ID
                                     WHERE br.COACHID = @CoachID 
                                     AND br.UserApproved = 1";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CoachID", CurrentCoachID);
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dataGridSession.Visible = true;

                        if (dt.Rows.Count > 0)
                            dataGridSession.DataSource = dt;
                        else
                            dataGridSession.DataSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading sessions: " + ex.Message);
            }
        }

        private void UpdateRequestStatus(int requestId, int status)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE BookingRequests SET CoachApproved = @Status WHERE RequestID = @ReqID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@ReqID", requestId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show(status == 1 ? "Request Approved!" : "Request Declined.");
                LoadPendingRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating status: " + ex.Message);
            }
        }



        private void btnApprove_Click(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                int requestId = Convert.ToInt32(dataGridViewRequests.SelectedRows[0].Cells["RequestID"].Value);
                UpdateRequestStatus(requestId, 1);
            }
            else
            {
                MessageBox.Show("Please select a full row to approve.");
            }
        }

        private void btnDecline_Click(object sender, EventArgs e)
        {
            if (dataGridViewRequests.SelectedRows.Count > 0)
            {
                int requestId = Convert.ToInt32(dataGridViewRequests.SelectedRows[0].Cells["RequestID"].Value);
                UpdateRequestStatus(requestId, 0);
            }
            else
            {
                MessageBox.Show("Please select a full row to decline.");
            }
        }

        private void dataGridViewRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {

                Form login = new loginform();
                login.Show();

                this.Close();
            }
        }
    }
}