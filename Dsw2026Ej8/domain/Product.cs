public class Product
{
    public string Descripcion { get; private set; }

    public Product(string descripcion)
    {
        Descripcion = descripcion;
    }

    public void CambiarDescripcion(string nuevaDescripcion)
    {
        Descripcion = nuevaDescripcion;
    }
}