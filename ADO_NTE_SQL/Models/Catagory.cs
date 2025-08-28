using ADO_NTE_SQL.Models.Base;

namespace ADO_NTE_SQL.Models;

public class Catagory : BaseEntity
{
    public string Name { get; set; }

    public string Description { get; set; }

    public List<Product> Products { get; set; }
}
