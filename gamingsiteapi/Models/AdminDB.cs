using System.Data;
using System.Data.SqlClient;
namespace gamingsiteapi.Models
{
  public class AdminDB
  {
    SqlConnection con=new SqlConnection(@"Server=LAPTOP-OPC3Q04C\SQLEXPRESS;Database=project3_gamingsite;Integrated Security=True;");
    public string admininsert(Admin objcls,Login logobjcls)
    {
      try
      {
        //login insert

        logobjcls.usertype = "admin";
        SqlCommand cmdl = new SqlCommand("spg_login", con);
        cmdl.CommandType = CommandType.StoredProcedure;

        //max logid

        con.Open();
        SqlCommand cmdmaxid = new SqlCommand("spg_login_maxid", con);
        cmdmaxid.CommandType = CommandType.StoredProcedure;
        object result = cmdmaxid.ExecuteScalar();
        int logid = result == DBNull.Value ? 0 : Convert.ToInt32(result);

        logobjcls.regid= logid+1;
        objcls.admin_id=logobjcls.regid;

        con.Close();

        SqlCommand cmd = new SqlCommand("insert_admin", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("admin_id", objcls.admin_id);
        cmd.Parameters.AddWithValue("admin_name", objcls.admin_name);
        cmd.Parameters.AddWithValue("admin_email", objcls.admin_email);
        cmd.Parameters.AddWithValue("admin_photo", objcls.admin_photo);

        cmdl.Parameters.AddWithValue("regid", logobjcls.regid);
        cmdl.Parameters.AddWithValue("username", logobjcls.username);
        cmdl.Parameters.AddWithValue("password", logobjcls.password);
        cmdl.Parameters.AddWithValue("usertype", logobjcls.usertype);
        con.Open();
        cmdl.ExecuteNonQuery();
        cmd.ExecuteNonQuery();
        con.Close();
        return "login also updated";

      }
      catch (Exception ex)
      {
        if(con.State==ConnectionState.Open)
        {
          con.Close();
        }
        return(ex.Message);
      }
    }

    public string update_admindata(Admin clsobj,Login logobjcls,int admin_id)
    {
      try
      {
        SqlCommand cmd = new SqlCommand("admin_update", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("admin_id",admin_id);
        cmd.Parameters.AddWithValue("admin_name", clsobj.admin_name);
        cmd.Parameters.AddWithValue("admin_email", clsobj.admin_email);
        cmd.Parameters.AddWithValue("admin_photo", clsobj.admin_photo);
        cmd.Parameters.AddWithValue("logid", admin_id);
        cmd.Parameters.AddWithValue("username", logobjcls.username);
        cmd.Parameters.AddWithValue("password", logobjcls.password);
        con.Open();
        cmd.ExecuteNonQuery();
        con.Close();

        return "admin data updated";
      }
      catch (Exception ex)
      {
        if (con.State==ConnectionState.Open)
        {
          con.Close();
        }
        return(ex.Message);
      }
    }
    public AdminRegistration admin_data(int  admin_id)
    {
      AdminRegistration getdata_object= new AdminRegistration();
      getdata_object.objcls = new Admin();
      getdata_object.logobjcls = new Login();
      try
      {
        SqlCommand cmd = new SqlCommand("admin_data_byid", con);
        cmd.CommandType= CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("admin_id", admin_id);
        con.Open();
        SqlDataReader reader_obj= cmd.ExecuteReader();

        if (reader_obj.Read())
        {
          getdata_object.objcls.admin_id = Convert.ToInt32(reader_obj["admin_id"]);
          getdata_object.objcls.admin_name = reader_obj["admin_name"].ToString();
          getdata_object.objcls.admin_email = reader_obj["admin_email"].ToString();
          getdata_object.objcls.admin_photo = reader_obj["admin_photo"].ToString();

          getdata_object.logobjcls.regid = Convert.ToInt32(reader_obj["regid"]);
          getdata_object.logobjcls.username = reader_obj["username"].ToString();
          getdata_object.logobjcls.password = reader_obj["password"].ToString();
        }
        con.Close() ;
        return getdata_object;

      }
      catch (Exception ex)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        throw new Exception(ex.Message);
      }
    }
    public string password_sameas_oldpwdDB( Login logobjcls)
    {
      try
      {
        
        SqlCommand cmd = new SqlCommand("spg_login_check_pwd_exist", con);
        cmd.CommandType = CommandType.StoredProcedure;
        //cmd.Parameters.AddWithValue("@", logobjcls.password);
        cmd.Parameters.AddWithValue("@regid",logobjcls.regid);
        con.Open();
        string checkreturn=cmd.ExecuteScalar().ToString();
        con.Close();
        return checkreturn;
      }
      catch (Exception ex)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        throw new Exception(ex.Message);
      }
    }
    public int forgotpwd_upd_adminDB(Login logobjcls,int regid)
    {
      try
      {

        SqlCommand cmd = new SqlCommand("spg_login_pwd_update", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@regid",regid);
        cmd.Parameters.AddWithValue("@username", logobjcls.username);
        cmd.Parameters.AddWithValue("@password", logobjcls.password);
        con.Open();
        int row_upd = cmd.ExecuteNonQuery();
        con.Close();
        return row_upd;
      }
      catch (Exception ex)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        throw new Exception(ex.Message);
      }
    }
  }
}
