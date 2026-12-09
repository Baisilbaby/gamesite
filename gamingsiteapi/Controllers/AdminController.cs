using Microsoft.AspNetCore.Mvc;
using gamingsiteapi.Models;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data.SqlClient;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace gamingsiteapi.Controllers
{
  [Route("Admin")]
  [ApiController]
  public class AdminController : ControllerBase
  {
    private readonly IWebHostEnvironment _hostingEnvironment;
    public AdminController(IWebHostEnvironment hostingEnvironment)
    {
      _hostingEnvironment = hostingEnvironment;
    }

    AdminDB admindbobj=new AdminDB();
    // GET: api/<AdminController>
    [HttpGet]
    public IEnumerable<string> Get()
    {
      return new string[] { "value1", "value2" };
    }

    // GET api/<AdminController>/5
    [HttpGet]
    [Route("admin_data/{admin_id}")]
    public IActionResult get_admindata(int admin_id)
    {
      try
      {
        var data = admindbobj.admin_data(admin_id);
        return Ok(data);
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    // POST api/<AdminController>
    [HttpPost]
    [Route("posttab")]
    public IActionResult Post([FromForm]AdminRegistration data,IFormFile profileimg)
    {
      
      if(profileimg!=null && profileimg.Length>0)
      {
        string uploadfolder = Path.Combine(_hostingEnvironment.WebRootPath, "photos");
        string uniquefilename = Guid.NewGuid().ToString() + "_" + Path.GetFileName(profileimg.FileName);//guid.newguid is used for making unique image names
        string filepath = Path.Combine(uploadfolder, uniquefilename);
        data.objcls.admin_photo = "/photos/" + uniquefilename;
        //images save to folder(in solution explorer)
        using (var stream = System.IO.File.Create(filepath))
        {
          profileimg.CopyTo(stream);
        }
      }
      string result = admindbobj.admininsert(data.objcls, data.logobjcls);
      //IMAGE UPLOAD
      return Ok(result);
    }
    [HttpPut]
    [Route("upd_admin/{admin_id}")]
    public IActionResult update_admin([FromForm]AdminRegistration data, [FromForm] IFormFile? profileimg, int admin_id)
    {
      if (profileimg != null && profileimg.Length > 0)
      {
        string uploadfolder = Path.Combine(
            _hostingEnvironment.WebRootPath, "photos");
        Directory.CreateDirectory(uploadfolder);
        string uniquefilename = Guid.NewGuid().ToString()
            + "_" + Path.GetFileName(profileimg.FileName);
        string filepath = Path.Combine(uploadfolder, uniquefilename);
        data.objcls.admin_photo = "/photos/" + uniquefilename;
        using (var stream = System.IO.File.Create(filepath))
        {
          profileimg.CopyTo(stream);
        }
      }
      string result=admindbobj.update_admindata(data.objcls, data.logobjcls,admin_id);
      return Ok(result);
    }

    //PASSWORD SAME AS OLD PASSWORD
    [HttpGet]
    [Route("password_sameas_oldpwd")]
    public IActionResult password_sameas_oldpwd(string password,int regid)
    {
      try
      {
        Login clsobj = new Login();
        //clsobj.password = password;
        clsobj.regid = regid;
        string pwd_returned = admindbobj.password_sameas_oldpwdDB(clsobj);
        if(pwd_returned != null)
        {
          if (pwd_returned == password)
          {
            return Ok("ctrl,password same as old password");
          }
          else
          {
            return Ok("ctrl,OK");
          }
        }
        else
        {
          return Unauthorized("password didnt went");
        }

      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    //FORGOT PASSWORD UPDATE
    [HttpPut]
    [Route("forgotpwd_upd_admin")]
    public IActionResult forgotpwd_upd_admin([FromForm] Login logobjcls)
    {
      try
      {
        int regid=logobjcls.regid;
        int updated=admindbobj.forgotpwd_upd_adminDB(logobjcls,regid);
        if(updated > 0)
        {
          return Ok("admin updated succesfully");
        }
        else
        {
          return Ok("not updated");
        }
      }
      catch (Exception ex)
      {
        return BadRequest(ex.Message);
      }
    }

    // PUT api/<AdminController>/5
    [HttpPut("{id}")]
    public void Put(int id, [FromBody] string value)
    {
    }

    // DELETE api/<AdminController>/5
    [HttpDelete("{id}")]
    public void Delete(int id)
    {
    }
  }
}
