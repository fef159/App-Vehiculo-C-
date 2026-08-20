class Vehiculo
{
    private string Marca;
    private string Modelo;
    private int Año;

    public Vehiculo(string marca, string modelo, int año)
    {
        Marca = marca;
        Modelo = modelo;
        Año = año;
    }

    public string GetMarca()
    {
        return Marca;
    }

    public string GetModelo()
    {
        return Modelo;
    }

    public int GetAño()
    {
        return Año;
    }

    public virtual void MostrarInformacion()
    {
        Console.WriteLine("Marca: " + Marca);
        Console.WriteLine("Modelo: " + Modelo);
        Console.WriteLine("Año: " + Año);
    }

    public virtual double CalcularCostoViaje(double distancia)
    {
        return 0;
    }
}