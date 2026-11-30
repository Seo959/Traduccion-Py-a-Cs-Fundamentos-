namespace Biblioteca;

// dibujos ASCII y separadores de la consola
static class ModuloArte
{
    const string Borde = "+----------------------------------+";

    public const string Gato = @" /\_/\
( o.o )
 > ^ <";

    public const string GatoSaludo = @" /\_/\  /
( ^.^ )/
 > ^ <";

    public const string GatoLupa = @" /\_/\    .-.
( o.o )--( O )
 > ^ <    '-'";

    public const string GatoDormido = @" /\_/\
( -.- )  z z Z
 > ^ <";

    public const string Perro = @" ,-.___,-.
 \_/ o o \_/
    \ w /
     '-'";

    public const string PerroTriste = @" ,-.___,-.
 \_/ T T \_/
    \ n /
     '-'";

    public const string Vaca = @" \_______/
 ( o   o )
 (  (_)  )  muu
  `-----'";

    static readonly string[] Opciones =
    {
        "1. Registrar propietario", "2. Registrar mascota", "3. Agendar cita", "4. Buscar",
        "5. Ver reporte ordenado", "6. Exportar reporte (txt y csv)", "7. Cancelar cita",
        "8. Eliminar mascota", "9. Atender cita", "0. Salir"
    };

    // una fila del cuadro, siempre del mismo ancho
    static string Fila(string texto) => "| " + texto.PadRight(32) + " |";

    // muestra el dibujo y debajo el titulo dentro de un cuadro
    public static void Mostrar(string titulo, string dibujo)
    {
        Console.WriteLine("\n" + dibujo + "\n" + Borde + "\n" + Fila(titulo) + "\n" + Borde);
    }

    // muestra el menu principal dentro de un cuadro
    public static void Menu()
    {
        Console.WriteLine("\n" + Borde + "\n" + Fila("  CLINICA VETERINARIA DR. LEO") + "\n" + Fila("  version 0.15") + "\n" + Borde);

        foreach (string opcion in Opciones) Console.WriteLine(Fila(opcion));

        Console.WriteLine(Borde);
    }
}
