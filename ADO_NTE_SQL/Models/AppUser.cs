

using ADO_NTE_SQL.Enums;
using ADO_NTE_SQL.Models;
using ADO_NTE_SQL.Models.Base;

public class AppUser : BaseEntity
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string PasswordConfirm { get; set; }
    public Roles Roles { get; set; }

    //Naviqation Property
    public AppUserDetail AppUserDetail { get; set; }

    public List<Order> Orders { get; set; }


}