using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OBRS
{
    public partial class FRM_UPLOAD_ESIGNATURE : Form
    {
        public FRM_UPLOAD_ESIGNATURE()
        {
            InitializeComponent();
        }

        string FileNameImage;
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Image Files|*.jpg;*.jpeg;*.png;", Multiselect = false })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEsignature.Image = Image.FromFile(ofd.FileName);
                    FileNameImage = ofd.FileName;
                    picEsignature.SizeMode = PictureBoxSizeMode.StretchImage;
                    //Insert(FileNameImage, ConvertImageToBytes(pictureBox1.Image));
                }
            }
        }

        string Firstname;
        string Lastname;
        string Section;
        private void txtEmpID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtEmpID.Text == "")
                {
                    MessageBox.Show("Please fill in the blanks.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                }
                else
                {
                    bool dtg_esignature = false;
                    string EMS_data = string.Empty;
                    EMS_data = "Select * from [dbo].[EMS_Data] where EmpNo = '" + txtEmpID.Text + "'";
                    dtg_esignature = CRUD.RETRIEVESINGLE(EMS_data);
                    if (dtg_esignature == true)
                    {
                        Firstname = CRUD.dt.Rows[0]["First_Name"].ToString();
                        Lastname = CRUD.dt.Rows[0]["Last_Name"].ToString();
                        
                        Section = CRUD.dt.Rows[0]["Section"].ToString();

                        txtEmployee.Text = Firstname + " " + Lastname;                       
                        txtSection.Text = Section;
                    }
                    else
                    {
                        MessageBox.Show("There are no results for '" + txtEmpID.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                        txtEmpID.Text = "";
                    }
                }
            }
        }


        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtEmpID.Text == "")
            {

            }
            else
            {
                bool dtg_esignature = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[EMS_Data] where EmpNo = '" + txtEmpID.Text + "'";
                dtg_esignature = CRUD.RETRIEVESINGLE(EMS_data);
                if (dtg_esignature == true)
                {
                    Firstname = CRUD.dt.Rows[0]["First_Name"].ToString();
                    Lastname = CRUD.dt.Rows[0]["Last_Name"].ToString();

                    Section = CRUD.dt.Rows[0]["Section"].ToString();

                    txtEmployee.Text = Firstname + " " + Lastname;
                    txtSection.Text = Section;
                }
                else
                {
                    MessageBox.Show("There are no results for '" + txtEmpID.Text + "'. Check your spelling or try different keywords.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtEmpID.Text = "";
                }             
            }         
        }

        byte[] ConvertImageToBytes(Image img)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void btnDownloadPDF_Click(object sender, EventArgs e)
        {
            if(txtEmployee.Text == "" && txtSection.Text == "")
            {
                MessageBox.Show("Please select employee data and choose the signature of the section approver.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                bool dtg_esig = false;
                string EMS_data = string.Empty;
                EMS_data = "Select * from [dbo].[Tbl_Emp_Signature] where [Employee] = '" + txtEmployee.Text + "'";
                dtg_esig = CRUD.RETRIEVESINGLE(EMS_data);
                if (dtg_esig == true)
                {
                    MessageBox.Show("This account '" + txtEmployee.Text + "' is already exist.", "Not found.", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    txtEmpID.Text = "";
                    txtSection.Text = "";
                    txtEmpID.Text = "";                  
                }
                else
                {
                    using (SqlConnection con = new SqlConnection(connection.conString))
                    {
                        con.Open();
                        string sql = "Insert Into Tbl_Emp_Signature(Employee, Esignature, Section) Values(@Employee, @Esignature, @Section)";
                        SqlCommand cmd = new SqlCommand(sql, con);
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@Employee", txtEmpID.Text);
                        cmd.Parameters.AddWithValue("@Esignature", ConvertImageToBytes(picEsignature.Image));
                        cmd.Parameters.AddWithValue("@Section", txtSection.Text);
                        cmd.ExecuteNonQuery();
                        con.Close();  
                    }                   
                    MessageBox.Show("E-Signature Added Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    refresh_uploadesig_form();
                }
            }
        }

        public void refresh_uploadesig_form()
        {
            button1.PerformClick();
        }

        public Image ConvertByteArrayToImage(byte[] data)
        {
            using (MemoryStream ms = new MemoryStream(data))
            {
                return Image.FromStream(ms);
            }
        }

        private void select_tbl_esignature()
        {
            dtg_esignature.DataSource = null;
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection("Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"))
            {
                string sql = "select * from Tbl_Emp_Signature ";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.CommandType = CommandType.Text;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(ds);
                dtg_esignature.DataSource = ds.Tables[0];
                dtg_esignature.AllowUserToResizeColumns = true;
                dtg_esignature.AllowUserToOrderColumns = true;
                dtg_esignature.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                dtg_esignature.DefaultCellStyle.Font = new Font("Calibri", 13, FontStyle.Regular);
                dtg_esignature.EnableHeadersVisualStyles = false;
                dtg_esignature.RowsDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                dtg_esignature.AllowUserToAddRows = false;
                dtg_esignature.DataSource = ds.Tables[0];
             }
        }

        private void FRM_UPLOAD_ESIGNATURE_Load(object sender, EventArgs e)
        {
            select_tbl_esignature();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.BeginInvoke(new MethodInvoker(() =>
            {
                FRM_MOTHERFORM._instance.call_uploadesignature();
            }));
        }

        private void dtg_esignature_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = dtg_esignature.Rows[e.RowIndex];
            int id = 0;
            int.TryParse(row.Cells["ID"].Value.ToString(), out id);

            pictureBox1.Image = ConvertByteArrayToImage((byte[])dtg_esignature.Rows[e.RowIndex].Cells["Esignature"].Value);
        }

        private void dtg_esignature_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            pictureBox1.Image = ConvertByteArrayToImage((byte[])dtg_esignature.Rows[e.RowIndex].Cells["ESignature"].Value);  
        }
    }
}
