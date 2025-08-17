
public class Telefono : IDispositivoElectronico
{
    // Propiedades de la clase Telefono
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public bool EstaEncendido { get; set; }

    // Constructor para inicializar el teléfono
    public Telefono(string marca, string modelo, bool estaEncendido = false)
    {
        Marca = marca;
        Modelo = modelo;
        EstaEncendido = estaEncendido;
    }

    // Implementación del método Encender() de la interfaz
    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine($"✅ El {Marca} {Modelo} se ha encendido.");
    }

    // Implementación del método Apagar() de la interfaz
    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine($"❌ El {Marca} {Modelo} se ha apagado.");
    }

    // Implementación del método MostrarEstado() de la interfaz
    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "encendido" : "apagado";
        Console.WriteLine($"Estado del teléfono: {Marca} {Modelo} está {estado}.");
    }
}
