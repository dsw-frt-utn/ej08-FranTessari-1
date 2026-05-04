public class RetailSale : Sale
{
    public RetailSale(decimal amount) : base(amount) { }

    public override decimal CalculateTotal()
    {
        return Amount; // sin descuento
    }
}