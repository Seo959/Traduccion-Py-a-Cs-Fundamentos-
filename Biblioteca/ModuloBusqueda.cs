namespace Biblioteca;

// busca propietarios, mascotas y citas
static class ModuloBusqueda
{
    // busca un propietario por DNI (null si no existe)
    public static string[] BuscarPropietario(string dni) =>
        ModuloArchivo.Leer(ModuloArchivo.Propietarios).FirstOrDefault(p => p[0] == dni);

    // busca una mascota por DNI del dueño y nombre (null si no existe)
    public static string[] BuscarMascota(string dni, string nombre) =>
        ModuloArchivo.Leer(ModuloArchivo.Mascotas).FirstOrDefault(m => m[0] == dni && m[1].ToLower() == nombre.ToLower());

    // busca un texto en cualquier campo de propietarios, mascotas y citas
    public static List<string> Buscar(string texto)
    {
        bool Coincide(string[] r) => string.Join(" ", r).ToLower().Contains(texto.ToLower());

        List<string> encontrados = new List<string>();
        encontrados.AddRange(ModuloArchivo.Leer(ModuloArchivo.Propietarios).Where(Coincide).Select(ModuloReporte.LineaPropietario));
        encontrados.AddRange(ModuloArchivo.Leer(ModuloArchivo.Mascotas).Where(Coincide).Select(ModuloReporte.LineaMascota));
        encontrados.AddRange(ModuloArchivo.Leer(ModuloArchivo.Citas).Where(Coincide).Select(ModuloReporte.LineaCita));
        return encontrados;
    }
}
