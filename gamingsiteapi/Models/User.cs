namespace gamingsiteapi.Models
{
  public class User
  {
    public int user_id {  get; set; }
    public string? user_name { get; set; }
    public string? user_email { get; set; }
    public string? user_photo { get; set; }
    public int logid { get; set; }
    public int regid { get; set; }
    public string? username { get; set; }
    public string? password { get; set; }
    public string? usertype { get; set; }

  }
}
