using System.Data;
using System.Data.SqlClient;
namespace gamingsiteapi.Models
{
  public class LoginDB
  {
    SqlConnection con = new SqlConnection(@"Server=LAPTOP-OPC3Q04C\SQLEXPRESS;Database=project3_gamingsite;Integrated Security=True;");

    public int username_byid(Login objcls)
    {
      try
      {
        int adminid = 0;
        SqlCommand cmd = new SqlCommand("spg_login_getid_byuname", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@uname",objcls.username);
        con.Open();
        adminid=Convert.ToInt32(cmd.ExecuteScalar());
        return adminid;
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
    public Admin api_otpDB(Admin objcls)
    {
      try
      {
        
        SqlCommand cmd = new SqlCommand("spg_login_api", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@adminid", objcls.admin_id);
        con.Open();
        SqlDataReader sdr = cmd.ExecuteReader();
        if(sdr.Read())
        {
          objcls.admin_name = sdr["admin_name"].ToString();
          objcls.admin_email = sdr["admin_email"].ToString();
        }
        con.Close();
        return objcls;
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
    public (int cid, int regid, string type) Loginfn(Login objcls)
    {
      try
      {
        int cid = 0;
        int regid = 0;
        string type = "";
        SqlCommand cmd = new SqlCommand("spg_login_logged", con);
        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@username", objcls.username);
        cmd.Parameters.AddWithValue("@password", objcls.password);
        con.Open();
        cid = Convert.ToInt32(cmd.ExecuteScalar().ToString());
        if (cid == 1)
        {
          SqlCommand cmdr = new SqlCommand("spg_loginId", con);
          cmdr.CommandType = CommandType.StoredProcedure;
          cmdr.Parameters.AddWithValue("@una", objcls.username);
          cmdr.Parameters.AddWithValue("@pw", objcls.password);
          regid = Convert.ToInt32(cmdr.ExecuteScalar().ToString());

          SqlCommand cmd1 = new SqlCommand("spg_logintype", con);
          cmd1.Parameters.AddWithValue("@regid", regid);
          cmd1.CommandType = CommandType.StoredProcedure;

          type = cmd1.ExecuteScalar().ToString();
        }
        con.Close();
        return (cid, regid, type);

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
