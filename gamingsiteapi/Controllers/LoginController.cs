using Microsoft.AspNetCore.Mvc;
using gamingsiteapi.Models;
using System.Net.Mail;
using System.Text;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace gamingsiteapi.Controllers
{

  [Route("api/[controller]")]
  [ApiController]
  public class LoginController : ControllerBase
  {
    static int count = 0;
    LoginDB dbobj=new LoginDB();
    // GET: api/<LoginController>
    [HttpGet]
    public IEnumerable<string> Get()
    {
      return new string[] { "value1", "value2" };
    }

    // GET api/<LoginController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
      return "value";
    }

    [HttpGet]
    [Route("getid_from_username")]
    public IActionResult getid_from_uname(string username)
    {
      try
      {
        Login clsobj = new Login();
        clsobj.username = username;
        int id_returned = dbobj.username_byid(clsobj);
       if (id_returned !=0)
        {
          return Ok(id_returned);
        }
        else
        {
          return Unauthorized("Invalid username");
        }
        
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    
  }

    //API

    [HttpGet]
    [Route("api_otp")]
    public IActionResult api_otp(int regid)
    {
      try
      {
        Random rand = new Random();
        Admin clsobj = new Admin();
        clsobj.admin_id=regid;
        string yourname = "";
        string yourGmailUserName = "";
        string yourGmailPassword = "comp hosq rirb fmhc";
        string toName = "";
        string toEmail = "";
        string subject = "OTP For change password";
        string body = "";
        Admin id_returned = dbobj.api_otpDB(clsobj);
        if (clsobj.admin_name!=null && clsobj.admin_email!=null)
        {
          yourname = clsobj.admin_name;
          yourGmailUserName= clsobj.admin_email;
          toName = clsobj.admin_name;
          toEmail = clsobj.admin_email;
          body = (rand.Next(100, 999)).ToString();

          SendEmail2(yourname,yourGmailUserName,yourGmailPassword,toName,toEmail,subject,body);
          return Ok(body);
        }
        else
        {
          return Unauthorized("Invalid username");
        }

      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }

    }
    public static void SendEmail2(string yourName, string yourGmailUserName, string yourGmailPassword, string toName, string toEmail, string subject, string body)

    {
      string to = toEmail; //To address    
      string from = yourGmailUserName; //From address    
      MailMessage message = new MailMessage(from, to);

      string mailbody = body;
      message.Subject = subject;
      message.Body = mailbody;
      message.BodyEncoding = Encoding.UTF8;
      message.IsBodyHtml = true;
      SmtpClient client = new SmtpClient("smtp.gmail.com", 587); //Gmail smtp    
      System.Net.NetworkCredential basicCredential1 = new
      System.Net.NetworkCredential(yourGmailUserName, yourGmailPassword);
      client.EnableSsl = true;
      //client.UseDefaultCredentials = true;
      client.UseDefaultCredentials = false;
      client.Credentials = basicCredential1;
      try
      {
        client.Send(message);
      }

      catch (Exception ex)
      {
        throw ex;
      }

    }
    // POST api/<LoginController>
    [HttpPost]
    public void Post([FromBody] string value)
    {
    }
    [HttpPost]
    [Route("login_post")]
    public IActionResult Post([FromBody] Login clsobj)
    {
      try
      {

        (int, int, string) resp = dbobj.Loginfn(clsobj);
        int id = resp.Item2;
        
        if (resp.Item1 == 1)
        {
          if (resp.Item3 == "user")
          {
            count = 0;
            return Ok("User login successful");
          }
          else if (resp.Item3 == "admin")
          {
            count = 0;
            return Ok(new { message="Admin login successful", admin_id = resp.Item2 });
          }
        }
        else
        {
          count=count+1;
          if (count == 2)
          {
            return BadRequest(new {message="multiple failed attempts",count});
          }
          else if(count == 4)
          {
           
            return BadRequest(new {message="try again after few seconds",count=count});

          }
        }
        return Unauthorized("Invalid username or password");
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }


    // PUT api/<LoginController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<LoginController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
  }
}
