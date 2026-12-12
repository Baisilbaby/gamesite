using System.Data;
using System.Data.SqlClient;
namespace gamingsiteapi.Models
{
  public class UserDB
  {
    SqlConnection con = new SqlConnection(@"Server=LAPTOP-OPC3Q04C\SQLEXPRESS;Database=project3_gamingsite;Integrated Security=True;");
    public string user_insertdb(User userobjcls)
    {
      try
      {
        
        //login insert

        userobjcls.usertype = "user";
        SqlCommand cmdl = new SqlCommand("spg_login", con);
        cmdl.CommandType = CommandType.StoredProcedure;

        //max logid

        con.Open();
        SqlCommand cmdmaxid = new SqlCommand("spg_login_maxid", con);
        cmdmaxid.CommandType = CommandType.StoredProcedure;
        int result = Convert.ToInt32(cmdmaxid.ExecuteScalar());
        int logid;

        if (result == 0)
        {
          logid = 1;
        }
        else
        {
          logid = result + 1;
        }
        con.Close();
        userobjcls.regid = logid;
        userobjcls.user_id = logid;


        SqlCommand cmd = new SqlCommand("user_insert", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("user_id", userobjcls.user_id);
        cmd.Parameters.AddWithValue("user_name", userobjcls.user_name);
        cmd.Parameters.AddWithValue("user_email", userobjcls.user_email);
        cmd.Parameters.AddWithValue("user_photo", userobjcls.user_photo);

        cmdl.Parameters.AddWithValue("regid", userobjcls.regid);
        cmdl.Parameters.AddWithValue("username", userobjcls.username);
        cmdl.Parameters.AddWithValue("password", userobjcls.password);
        cmdl.Parameters.AddWithValue("usertype", userobjcls.usertype);
        con.Open();
        cmdl.ExecuteNonQuery();
        cmd.ExecuteNonQuery();
        con.Close();
        return "User login also updated";

      }
      catch (Exception ex)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        return (ex.Message);
      }
    }

    //CHECK USERNAME EXCIST
    public int user_emailcheckdb(User userobjcls)
    {
      try
      {
        
        SqlCommand umailcheck = new SqlCommand("user_email_exist", con);
        umailcheck.CommandType = CommandType.StoredProcedure;
        umailcheck.Parameters.AddWithValue("@user_email", userobjcls.user_email);
        con.Open();
        int checkmail = Convert.ToInt32(umailcheck.ExecuteScalar().ToString());
        con.Close();
        return checkmail;
      }
      catch (Exception)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        throw;
      }
    }
    public int user_usernamecheckdb(User userobjcls)
    {
      try
      {

        SqlCommand unamecheck = new SqlCommand("user_username_exist", con);
        unamecheck.CommandType = CommandType.StoredProcedure;
        unamecheck.Parameters.AddWithValue("@username", userobjcls.username);
        con.Open();
        int checkuname = Convert.ToInt32(unamecheck.ExecuteScalar().ToString());
        con.Close();
        return checkuname;
      }
      catch (Exception)
      {
        if (con.State == ConnectionState.Open)
        {
          con.Close();
        }
        throw;
      }
    }
  }
}
