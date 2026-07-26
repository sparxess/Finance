namespace Finance.DbMigrator.Entities;

public class CurrencyEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
}
