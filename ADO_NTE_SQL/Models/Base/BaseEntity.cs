namespace ADO_NTE_SQL.Models.Base;

public class BaseEntity
{
    public int Id { get; set; }

    public DateTime CreateDate { get; set; } 
    public DateTime? ModifieDatae { get; set; } 

    
    public BaseEntity()
    {
        CreateDate = DateTime.Now;
    }
}
