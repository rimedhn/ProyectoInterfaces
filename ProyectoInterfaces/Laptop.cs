
public class Laptop : IDispositivoElectronico
{
    // Propiedades de la clase Laptop
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public bool EstaEncendido { get; set; }
    public int NivelBateria { get; set; }

    // Constructor para inicializar la laptop
    public Laptop(string marca, string modelo, int nivelBateria, bool estaEncendido = false)
    {
        Marca = marca;
        Modelo = modelo;
        NivelBateria = nivelBateria;
        EstaEncendido = estaEncendido;
    }

    // Implementación del método Encender() de la interfaz
    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine($"✅ La {Marca} {Modelo} se ha encendido.");
    }

    // Implementación del método Apagar() de la interfaz
    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine($"❌ La {Marca} {Modelo} se ha apagado.");
    }

    // Implementación del método MostrarEstado() de la interfaz
    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "encendida" : "apagada";
        Console.WriteLine($"Estado de la laptop: {Marca} {Modelo} está {estado}. Nivel de batería: {NivelBateria}%.");
    }
}
