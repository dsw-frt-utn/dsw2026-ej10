namespace Dsw2026Ej10.Entidades;

public class ProductoElectronico
{
    public string Nombre { get; }
    public string Marca { get; }

    public ProductoElectronico(string nombre, string marca)
    {
        Marca = marca;
        Nombre = nombre;
    }
}
