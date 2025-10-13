using System;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Windows.Forms;


static class BPS_LOGIN
{
    public static string conString = "Data Source=APBIPHBPSDB02;Initial Catalog=Centralized_LOGIN_DB;Integrated Security=False ;User ID = CAS_access; Password = @BIPH2024;MultipleActiveResultSets=true;";
    public static string conString_ORS = "Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;";
    public static SqlCommand cmd = new SqlCommand();
    public static SqlDataAdapter da = new SqlDataAdapter();
    public static DataTable dt = new DataTable();
    public static DataSet ds = new DataSet();
    public static int resultSQL;

    public static string ADID;
    public static string EmpNo;
    public static string First_Name;
    public static string Middle_Name;
    public static string Last_Name;
    public static string FullName;
    public static string Gender;
    public static string SECTION;
    public static string Department;
    public static string Position;
    public static string Email;
    public static string COSTCODE;
    public static string CostCode_list;
    public static bool login_info_Retrieval(string SQL_Query)
    {
        SqlConnection LogCon = new SqlConnection(conString);
        try
        {
            LogCon.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = LogCon;
                withBlock.CommandText = SQL_Query;
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        catch (Exception Ex)
        {
            MessageBox.Show(Ex.Message);
            return false;
        }
        finally
        {
            LogCon.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_ORS(string SQL)
    {
        SqlConnection con = new SqlConnection(conString_ORS);
        try
        {
            con.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = SQL;
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
        finally
        {
            con.Close();
            da.Dispose();
        }
    }


    public static bool RETRIEVESINGLE(string SQL)
    {
        SqlConnection con = new SqlConnection(conString);
        try
        {
            con.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = SQL;
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
        finally
        {
            con.Close();
            da.Dispose();
        }
    }
    public static bool CUD_Approval_Insert(string sql)
    {
        SqlConnection con = new SqlConnection(conString);
        try
        {
            //NotifMessage = MessageN;

            con.Open();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = sql;
                resultSQL = cmd.ExecuteNonQuery();
                withBlock.Notification = null;
            }
            if (resultSQL > 0)

                return true;
            else
                return false;

        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message + "CUD");
            return false;
        }
        finally
        {
            con.Close();
            da.Dispose();
        }
    }



   
    public static string TransNUM_()
    {
        string currentmonth = DateTime.Today.ToString("MM");
        string year = DateTime.Today.ToString("yyyy");
        string TRANS_NUM = string.Empty;

        string TransacNum = string.Empty;
        string SQl_ret_ = "SELECT TOP 1 TransacNum FROM [dbo].[Tbl_Masterlist_Request_Documents] WHERE TransacNum!='' ORDER BY ID DESC";
        bool RET = RETRIEVESINGLE_ORS(SQl_ret_); // --- use ORS retrievesingle for transaction lists
        if (RET == true)
        {
            TransacNum = dt.Rows[0]["TransacNum"].ToString();
        }
        TransacNum = TransacNum.Replace("_DOC", "");

        string lastMonth = TransacNum.Substring(4, 2);
        int number = Int32.Parse(TransacNum);
        int lastSeries = number % 1000 + 1;
        string finalMonth;
        string finalSeries;

        if (lastMonth != currentmonth)
        {
            finalMonth = currentmonth;
            finalSeries = "001";
        }
        else
        {
            finalMonth = lastMonth;
            if (lastSeries <= 9)
            {
                finalSeries = "00" + lastSeries.ToString();
            }
            else if (lastSeries <= 99)
            {
                finalSeries = "0" + lastSeries.ToString();
            }
            else
            {
                finalSeries = lastSeries.ToString();
            }
        }

        TRANS_NUM = year + finalMonth + finalSeries+"_DOC";
        return TRANS_NUM;

    }

    public static string TransNUM_ApprovalHub()
    {
        string year = DateTime.Today.ToString("yyyy");
        string TRANS_NUM = string.Empty;

        RETRIEVESINGLE("select * from Tbl_TransactionYear ORDER BY ID DESC");
        if (year != dt.Rows[0]["TRANSACTION YEAR"].ToString())
        {
            CUD_Approval_Insert("INSERT INTO Tbl_TransactionYear ([TRANSACTION YEAR]) VALUES ('" + year + "') ");

            int i = 0;
            string ID = string.Empty;
            string SQl_ret_ = "SELECT TOP 1 ID FROM Tbl_ApprovalTRANSACTION ORDER BY ID DESC";
            bool RET = RETRIEVESINGLE(SQl_ret_);
            if (RET == true)
            {
                var withblock = dt.Rows[0];
                ID = dt.Rows[0]["ID"].ToString();
                i = Int32.Parse(ID) + 1;
                //EDITED BY LEM 02-07-24
                TRANS_NUM = "TRN-" + year + "-" + i;
            }
            else { i = 1;
                //EDITED BY LEM 02-07-24
                TRANS_NUM = "TRN-" + year + "-" + i;
            }

            //Commented by Lem 02-07-24
            //if (i > 9)
            //{
            //    TRANS_NUM = "TRN-" + year + "-000" + i;
            //}
            //else if (i > 99)
            //{
            //    TRANS_NUM = "TRN-" + year + "-00" + i;
            //}
            //else if (i > 999)
            //{
            //    TRANS_NUM = "TRN-" + year + "-0" + i;
            //}
            //else
            //{
            //    TRANS_NUM = "TRN-" + year + "-" + i;
            //}
        }
        else
        {
            int i = 0;
            string ID = string.Empty;
            string SQl_ret_ = "SELECT TOP 1 ID FROM Tbl_ApprovalTRANSACTION ORDER BY ID DESC";
            bool RET = RETRIEVESINGLE(SQl_ret_);
            if (RET == true)
            {
                var withblock = dt.Rows[0];
                ID = dt.Rows[0]["ID"].ToString();
                i = Int32.Parse(ID) + 1;
                //EDITED BY LEM 02-07-24
                TRANS_NUM = "TRN-" + year + "-" + i;
            }
            else { i = 1;
                //EDITED BY LEM 02-07-24
                TRANS_NUM = "TRN-" + year + "-" + i;
            }

            //Commented by Lem 02-07-24
            //if (i >= 0 && i <= 9)
            //{
            //    TRANS_NUM = "TRN-" + year + "-000" + i;
            //}
            //else if (i > 9 && i <= 99)
            //{
            //    TRANS_NUM = "TRN-" + year + "-00" + i;
            //}
            //else if (i <= 999 && i > 99)
            //{
            //    TRANS_NUM = "TRN-" + year + "-0" + i;
            //}
            //else
            //{
            //    TRANS_NUM = "TRN-" + year + "-" + i;
            //}
        }


        return TRANS_NUM;
    }



    // MODIFIED BY LEMY 07/28/25
    public static string TransNUMCargo_()
    {
        string currentmonth = DateTime.Today.ToString("MM");
        string year = DateTime.Today.ToString("yyyy");
        string TRANS_NUM = string.Empty;

            string TransacNum = string.Empty;
            string SQl_ret_ = "SELECT TOP 1 TransacNum FROM [dbo].[Tbl_Masterlist_Request_Cargo] WHERE TransacNum!='' ORDER BY ID DESC";
            bool RET = RETRIEVESINGLE_ORS(SQl_ret_); // --- use ORS retrievesingle for transaction lists
            if (RET == true)
            {
                TransacNum = dt.Rows[0]["TransacNum"].ToString();
            }

            string lastMonth = TransacNum.Substring(4, 2);
            int number = Int32.Parse(TransacNum);
            int lastSeries = number % 1000 +1;
            string finalMonth;
            string finalSeries;

        if (lastMonth != currentmonth)
        {
            finalMonth = currentmonth;
            finalSeries = "001";
        }
        else
        {
            finalMonth = lastMonth;
            if (lastSeries <= 9)
            {
                finalSeries = "00" + lastSeries.ToString();
            }
            else if (lastSeries <= 99)
            {
                finalSeries = "0" + lastSeries.ToString();
            }
            else
            {
                finalSeries = lastSeries.ToString();
            }
        }

        TRANS_NUM = year + finalMonth + finalSeries;
        return TRANS_NUM;
    }

    public static string Get_System_ID(string SystemName)
    {
        SqlConnection con = new SqlConnection(conString);
        try
        {
            con.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = "SELECT * FROM [dbo].[Tbl_SystemName] where [SYSTEM NAME] LIKE '%"+SystemName.ToUpper().Trim()+"%'  ";
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            if (dt.Rows.Count > 0)
                return dt.Rows[0]["SYSTEM ID"].ToString();
            else
                return "ERROR RETRIEVING SYSTEM NAME";
           
        }
        catch(Exception ex)
        {
            MessageBox.Show("ERROR IN GETTING SYSTEM ID : " + ex.ToString());
            return "ERROR RETRIEVING SYSTEM NAME";
        }
        finally
        {
            con.Close();
            da.Dispose();
        }
    }
    public static string ipAddress;
    public static void CheckLogin()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork)
            {
                ipAddress = ip.ToString();
            }
        }

        string SYSTEM_ID = "15";
        string sql_Query = "SELECT top(1) * FROM [dbo].[Tbl_lOGIN_Request] where [SYSTEM ID] = '" + SYSTEM_ID + "' and [HOSTNAME] = '" + ipAddress + "'  order by id DESC  ";
        bool Isresut = BPS_LOGIN.RETRIEVESINGLE(sql_Query);
        if (Isresut == true)
        {
            string IDNUMBER = BPS_LOGIN.dt.Rows[0]["USERNAME"].ToString();
            BPS_LOGIN.login_info_Retrieval("SELECT * FROM [dbo].[Tbl_Accounts] where [EMPLOYEE NUMBER] = '" + IDNUMBER + "' ");

            BPS_LOGIN.ADID = BPS_LOGIN.dt.Rows[0]["ADID"].ToString();
            BPS_LOGIN.EmpNo = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NUMBER"].ToString();
            BPS_LOGIN.FullName = BPS_LOGIN.dt.Rows[0]["EMPLOYEE NAME"].ToString();
            BPS_LOGIN.SECTION = BPS_LOGIN.dt.Rows[0]["SECTION"].ToString();
            BPS_LOGIN.Department = BPS_LOGIN.dt.Rows[0]["DEPARTMENT"].ToString();
            BPS_LOGIN.Position = BPS_LOGIN.dt.Rows[0]["POSITION"].ToString();
            BPS_LOGIN.Email = BPS_LOGIN.dt.Rows[0]["EMAIL ADDRESS"].ToString();

            string select_ems = "SELECT * FROM [dbo].[View_UserInfo] where [Section] = '" + SECTION + "'";
            bool Isresut1 = BPS_LOGIN.RETRIEVESINGLE(select_ems);
            if (Isresut1 == true)
            {              
                BPS_LOGIN.COSTCODE = BPS_LOGIN.dt.Rows[0]["CostCode"].ToString();
            }
            else
            {
                BPS_LOGIN.COSTCODE = "0000";
            }



        
            string updateLogin = "UPDATE [dbo].[Tbl_lOGIN_Request] " +
                                 "SET [STATUS] = 'ACTIVE'  WHERE [USERNAME] = '" + BPS_LOGIN.EmpNo + "' " +
                                 "AND [SYSTEM ID] = '" + SYSTEM_ID + "' AND convert(nvarchar,[DATE LOGIN],101 ) = convert(nvarchar,getdate(),101) ";

            BPS_LOGIN.CUD_Approval_Insert(updateLogin);
        }
        else
        {
            Process.Start(@"\\apbiphsh07\D0_ShareBrotherGroup\19_BPS\Installer\BPS Centralized Login\Setup.exe");
            Application.Exit();
        }
    }

    public static bool RETRIEVEDTG(DataGridView DTG, string SQL)
    {
        SqlConnection con_retrieve_data = new SqlConnection(conString);
        try
        {
            con_retrieve_data.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con_retrieve_data;
                withBlock.CommandText = SQL;
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            {
                var withBlock = DTG;
                withBlock.DataSource = dt;
            }

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }


        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
        finally
        {
            con_retrieve_data.Close();
            da.Dispose();
        }
    }

    public static void Approval_Attachment(string trans, string system_trans, string filename, string filepath)
    {
        string query = "insert into Tbl_Attachment ([Transaction Number], [System Transaction Number], [File name], [File Path])values('"+trans+ "','" + system_trans + "','" + filename + "','" + filepath + "')";
        CUD_Approval_Insert(query);
    }


    public static bool RETRIEVEDTG_ORS(DataGridView DTG, string SQL)
    {
        SqlConnection con_retrieve_data_ors = new SqlConnection(conString_ORS);
        try
        {
            con_retrieve_data_ors.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con_retrieve_data_ors;
                withBlock.CommandText = SQL;
            }
            da = new SqlDataAdapter();
            da.SelectCommand = cmd;
            dt = new DataTable();
            da.Fill(dt);

            {
                var withBlock = DTG;
                withBlock.DataSource = dt;
            }

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }


        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }
        finally
        {
            con_retrieve_data_ors.Close();
            da.Dispose();
        }
    }




}
