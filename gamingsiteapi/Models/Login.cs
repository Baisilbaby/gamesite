namespace gamingsiteapi.Models
{
  public class Login
  {
    public int logid { get; set; }
    public int regid { get; set; }
    public string? username { get; set; }
    public string? password { get; set; }
    public string? usertype { get; set; }
  }
  public class AdminRegistration
  {
    public Admin objcls { get; set; }
    public Login logobjcls { get; set; }
  }
}
