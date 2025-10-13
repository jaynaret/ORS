
using System.Data.SqlClient;

 class connection
{
    //>>> Insert Constring here!
    public static string conString = "Data Source=APBIPHBPSDB02;Initial Catalog=ORS;Integrated Security=False ;User ID = ORS_2; Password = abcde1234;MultipleActiveResultSets=true;"; 
    //private static string conString = " Data Source = tcp:127.2.3.4; Initial Catalog = TestDB; User ID = saa; Password= Password=P@ssw0rd;"; 
   
    
public static SqlConnection mysqldb()
{
    return new SqlConnection(conString);
}

public static SqlConnection con = mysqldb();
}




