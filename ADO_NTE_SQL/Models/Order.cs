using ADO_NTE_SQL.Models.Base;

namespace ADO_NTE_SQL.Models;

public class Order : BaseEntity
{
    public string Address { get; set; }

    public int AppUserId { get; set; }
    public AppUser AppUser { get; set; }

    public List<Product> Products { get; set; }
}
