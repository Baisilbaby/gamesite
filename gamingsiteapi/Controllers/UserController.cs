using Microsoft.AspNetCore.Mvc;
using gamingsiteapi.Models;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace gamingsiteapi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class UserController : ControllerBase
  {
    private readonly IWebHostEnvironment _hostingEnvironment;
    public UserController(IWebHostEnvironment hostingEnvironment)
    {
      _hostingEnvironment = hostingEnvironment;
    }
    UserDB userdbobj= new UserDB();

    // POST api/ User
    [HttpPost]
    [Route("user_insert")]
    public IActionResult Post([FromForm] User clsobj, IFormFile profileimg)
    {

      if (profileimg != null && profileimg.Length > 0)
      {
        string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
        string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profileimg.FileName);//guid.newguid is used for making unique image names
        string filepath = Path.Combine(uploadfolder, uniquefilename);
        clsobj.user_photo = "/photos/" + uniquefilename;
        //images save to folder(in solution explorer)
        using (var stream = System.IO.File.Create(filepath))
        {
          profileimg.CopyTo(stream);
        }
      }
      string result = userdbobj.user_insertdb(clsobj);
      //IMAGE UPLOAD
      return Ok(result);
    }
    // GET: api/<UserController>

    [HttpGet]
    [Route("email_exist")]
    public IActionResult user_emailcheck(string email)
    {
      try
      {
        User clsobj = new User();
        clsobj.user_email = email;
        int email_returned =Convert.ToInt32(userdbobj.user_emailcheckdb(clsobj));
        if (email != null)
        {
          if (email_returned >0)
          {
            return Ok("ctrl,email exist");
          }
          else
          {
            return Ok("email OK");
          }
        }
        else
        {
          return Unauthorized(" didnt recieve email");
        }

      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    [HttpGet]
    [Route("username_exist")]
    public IActionResult user_usernamecheck(string username)
    {
      try
      {
        User clsobj = new User();
        clsobj.username = username;
        int username_returned = Convert.ToInt32(userdbobj.user_usernamecheckdb(clsobj));
        if (username != null)
        {
          if (username_returned > 0)
          {
            return Ok("ctrl,username exist");
          }
          else
          {
            return Ok("username OK");
          }
        }
        else
        {
          return Unauthorized(" didnt recieve username");
        }

      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    //[HttpGet]
    //public IEnumerable<string> Get()
    //{
    //  return new string[] { "value1", "value2" };
    //}

    // GET api/<UserController>/5
    [HttpGet("{id}")]
    public string Get(int id)
    {
      return "value";
    }

    // POST api/<UserController>
    //[HttpPost]
    //public void Post([FromBody] string value)
    //{
    //}

    // PUT api/<UserController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<UserController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
  }
}
