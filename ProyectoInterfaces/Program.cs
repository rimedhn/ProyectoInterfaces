
class Program
{
    static void Main(string[] args)
    {
        // 1. Instanciar un teléfono y pre-cargar sus datos
        Console.WriteLine("--- Pruebas de Telefono ---");
        Telefono miTelefono = new Telefono("Apple", "iPhone 14");

        // Estado inicial
        miTelefono.MostrarEstado();

        // Encender y mostrar nuevo estado
        miTelefono.Encender();
        miTelefono.MostrarEstado();

        // Apagar y mostrar estado final
        miTelefono.Apagar();
        miTelefono.MostrarEstado();

        Console.WriteLine("\n----------------------------\n");

        // 2. Instanciar una laptop y pre-cargar sus datos
        Console.WriteLine("--- Pruebas de Laptop ---");
        Laptop miLaptop = new Laptop("HP", "Spectre", 75);

        // Estado inicial
        miLaptop.MostrarEstado();

        // Encender y mostrar nuevo estado
        miLaptop.Encender();
        miLaptop.MostrarEstado();

        // Apagar y mostrar estado final
        miLaptop.Apagar();
        miLaptop.MostrarEstado();
    }
}
