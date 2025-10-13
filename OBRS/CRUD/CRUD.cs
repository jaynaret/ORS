using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

static class CRUD 
{
    public static SqlConnection con = connection.mysqldb();
    public static SqlCommand cmd = new SqlCommand();
    public static SqlDataAdapter da = new SqlDataAdapter();
    public static DataTable dt = new DataTable();
    public static DataSet ds = new DataSet();
    public static int resultSQL;
    public static Image getIMG = null/* TODO Change to default(_) if this is not a reference type */;

    public static bool RETRIEVEDTG_new1(DataGridView DTG, string SQL)
    {
        SqlConnection conNEW_DTG = new SqlConnection(connection.conString);
        try
        {
            conNEW_DTG.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW_DTG;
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
            conNEW_DTG.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVEDTG(DataGridView DTG, string SQL) 
    {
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
            con.Close();
            da.Dispose();
        }
    }

    public static bool RETRIEVESINGLE(string SQL)
    {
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
    public static bool RETRIEVESINGLE_PROd_EMAIL(string SQL)
    {
        SqlConnection prodcon = new SqlConnection(connection.conString);
        try
        {
            prodcon.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = prodcon;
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
            prodcon.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_click(string SQL)
    {
        SqlConnection conNEW_connew = new SqlConnection(connection.conString);
        try
        {
            conNEW_connew.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW_connew;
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
            conNEW_connew.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_Bgw1_2(string SQL)
    {
        SqlConnection conNEW_bg3 = new SqlConnection(connection.conString);
        try
        {
            conNEW_bg3.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW_bg3;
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
            conNEW_bg3.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_Bgw1_1(string SQL)
    {
        SqlConnection conNEW_bg2 = new SqlConnection(connection.conString);
        try
        {
            conNEW_bg2.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW_bg2;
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
            conNEW_bg2.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_Bgw1_0(string SQL)
    {
        SqlConnection conNEW_bg1 = new SqlConnection(connection.conString);
        try
        {
            conNEW_bg1.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW_bg1;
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
            conNEW_bg1.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_newCON(string SQL)
    {
        SqlConnection conNEW = new SqlConnection(connection.conString);
        try
        {
            conNEW.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conNEW;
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
            conNEW.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_EmailCon(string SQL)
    {
        SqlConnection conEmail = new SqlConnection(connection.conString);
        try
        {
            conEmail.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = conEmail;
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
            conEmail.Close();
            da.Dispose();
        }
    }
    public static bool RETRIEVESINGLE_BGW2_CONFIRM(string SQL)
    {
        SqlConnection con_BGW2 = new SqlConnection(connection.conString);
        try
        {
            con_BGW2.Open();
            cmd = new SqlCommand();
            {
                var withBlock = cmd;
                withBlock.Connection = con_BGW2;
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
            con_BGW2.Close();
            da.Dispose();
        }
    }

    public static bool CUD(string sql)
    {
        try
        {
            //NotifMessage = MessageN;

            con.Open();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = sql;
                resultSQL=cmd.ExecuteNonQuery();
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

  
    //public static DataTable GetMessages()
    //{
      
    //    try
    //    {
    //        string sql_selectNewLog = "SELECT  [ID], [TRANSACTION_NUMBER],[DCI_NUMBER],[ACTION_DONE] ,[PIC] ,[SECTION] FROM[dbo].[TBL_DCI_TRANSACTION_LOGS] ";
    //        con.Open();
    //        {
    //            var withBlock = cmd;
    //            withBlock.Connection = con;
    //            withBlock.CommandText = sql_selectNewLog;
    //            withBlock.Notification = null;
    //        }
            

    //        // Create the dependency for this command
    //        SqlDependency dependency = new SqlDependency(cmd);

    //        // Add the event handler
    //        dependency.OnChange +=
    //               new OnChangeEventHandler(OnChange);
    //        DataTable dt = new DataTable();
    //        dt.Load(cmd.ExecuteReader
    //    (CommandBehavior.CloseConnection));
      
    //    }
    //    catch 
    //    {
    //    }
    //    finally
    //    {
          
    //        con.Close();
    //        da.Dispose();
    //    }
    //    return dt;
    //}

    
    //private static event EventHandler<SqlNotificationEventArgs> _newMessage;

    //public static event EventHandler<SqlNotificationEventArgs> NewMessage
    //{
    //    add
    //    {
    //        _newMessage += value;
    //    }
    //    remove
    //    {
    //        _newMessage -= value;
    //    }
    //}

   // public  static  void  OnNewMessage(SqlNotificationEventArgs notification)
   // {
   //     if (_newMessage != null)
   //         _newMessage( _newMessage,notification);
   //     notifIS();
   //     DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipIcon = ToolTipIcon.Info;
   //     DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipText = " " + NotifMessage;
   //     DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipTitle = "DCIMS -DCI UPDATE-";
   //     DCI_APP1.FrmMainForm._instance.notifyIconthis.ShowBalloonTip(10000);
   // }
   //static  void notifier_NewMessage(object sender, SqlNotificationEventArgs e)
   // {
   //     LoadMessage(GetMessages());
   // }
    //public static void OnChange(object sender, SqlNotificationEventArgs e)
    //{

   
    //    SqlDependency dependency = sender as SqlDependency;

    //    dependency.OnChange -= new OnChangeEventHandler(OnChange);

    //    OnNewMessage(e);
    //    //// Fire the event
      
    //}
    //private static void LoadMessage(DataTable dt)
    //{

    //    DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipIcon = ToolTipIcon.Info;
    //    DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipText = " " + NotifMessage;
    //    DCI_APP1.FrmMainForm._instance.notifyIconthis.BalloonTipTitle = "DCIMS -DCI UPDATE-";
    //    DCI_APP1.FrmMainForm._instance.notifyIconthis.ShowBalloonTip(10000);

    //}

 
    public static void reloadtxt(string sql)
    {
        try
        {
            con.Open();
            {
                var withBlock = cmd;
                withBlock.Connection = con;
                withBlock.CommandText = sql;
            }
            dt = new DataTable();
            da = new SqlDataAdapter(sql, con);
            da.Fill(dt);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }

        con.Close();
        da.Dispose();
    }

    //public static void auto_sugestAll(string sql, TextBox txt , MaterialComboBox MtcB)
    //{
    //    con.Open();
    //    cmd = new SqlCommand();
    //    {
    //        var withBlock = cmd;
    //        withBlock.Connection = con;
    //        withBlock.CommandText = sql;
    //    }
    //    da = new SqlDataAdapter();
    //    da.SelectCommand = cmd;
    //    dt = new DataTable();
    //    da.Fill(dt);

    //    //if (dt.Rows.Count > 0)
    //    //    MessageBox.Show("MAY LAMAN AKO");
    //    //else
    //    //    MessageBox.Show("WALANG LAMAN AKO");

    //    txt.AutoCompleteCustomSource.Clear();
    //    txt.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
    //    txt.AutoCompleteSource = AutoCompleteSource.CustomSource;
    //    foreach (DataRow r in dt.Rows)
    //    {
    //        for ( int i = 0; i <= dt.Columns.Count - 1; i++)
    //        {
    //            {
                   
    //                txt.AutoCompleteCustomSource.Add(r.ItemArray.ToString());
    //            }
    //        }
    //    }
    //    con.Close();
    //    da.Dispose();
    //}



    ////public static void autocompletetxt(string sql, TextBox txt, MaterialComboBox MtCB)
    ////{
    ////    try
    ////    {
    ////        dt = new DataTable();
    ////        // OPENING THE CONNECTION
    ////        con.Open();
    ////        // HOLDS THE DATA TO BE EXECUTED
    ////        AutoCompleteStringCollection col = new AutoCompleteStringCollection();
    ////        {
    ////            var withBlock = cmd;
    ////            withBlock.Connection = con;
    ////            withBlock.CommandText = sql;
    ////        }
    ////        // FILLING THE DATA IN THE DATATABLE
    ////        SqlDataReader Dr = cmd.ExecuteReader();
    ////        // SET A VARIABLE AS A ROW OF DATA IN THE DATATABLE
    ////      while (Dr.Read()) { col.Add(Dr["Number_ECO"].ToString()); }

    ////        {
    ////            var withBlock = txt;
    ////            withBlock.AutoCompleteMode = AutoCompleteMode.Suggest;
    ////            withBlock.AutoCompleteSource = AutoCompleteSource.CustomSource;
    ////            withBlock.AutoCompleteCustomSource.Clear();
    ////            withBlock.AutoCompleteCustomSource = col;
    ////        }

    ////    }
    ////    // ''''''''''''''''''''
    ////    catch (Exception ex)
    ////    {
    ////     MessageBox.Show(ex.Message, "ANDITO ERROR MO SIR");
    ////    }
    ////    // CLOSING THE CONNECTION
    ////    con.Close();
    ////    da.Dispose();
    ////}


}