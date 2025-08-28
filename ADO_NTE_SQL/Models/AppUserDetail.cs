
using ADO_NTE_SQL.Models.Base;

namespace ADO_NTE_SQL.Models;

public class AppUserDetail : BaseEntity
{
    public string FirstName { get; set; }

    public string LastName { get; set; }

    public int AppUserId { get; set; }


    public AppUser AppUser{ get; set; }




}
