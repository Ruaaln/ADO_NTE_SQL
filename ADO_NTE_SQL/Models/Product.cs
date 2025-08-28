using ADO_NTE_SQL.Models.Base;

namespace ADO_NTE_SQL.Models;

public class Product : BaseEntity
{
    public string Name { get; set; }
    public string UnitPrice { get; set; }
    public int UnitInStock { get; set; }

    public int CatagoryId { get; set; }

    public Catagory Catagory { get; set; }

    public List<Order> Orders { get; set; }



}
