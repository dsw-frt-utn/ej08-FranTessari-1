public class WholesaleSale : Sale
{
    public WholesaleSale(decimal amount) : base(amount) { }

    public override decimal CalculateTotal()
    {
        return Amount * 0.9m; // 10% descuento
    }
}