using System.Text;

namespace Biblioteca;

// guarda y lee los registros en archivos de texto (una linea por registro, campos separados por |)
static class ModuloArchivo
{
    public static readonly string Carpeta = Path.Combine(AppContext.BaseDirectory, "datos");
    public static readonly string Propietarios = Path.Combine(Carpeta, "propietarios.txt");
    public static readonly string Mascotas = Path.Combine(Carpeta, "mascotas.txt");
    public static readonly string Citas = Path.Combine(Carpeta, "citas.txt");

    // agrega una linea al final del archivo
    public static void Guardar(string archivo, string linea)
    {
        Directory.CreateDirectory(Carpeta);
        File.AppendAllText(archivo, linea + "\n");
    }

    // lee el archivo y separa cada linea en campos
    public static List<string[]> Leer(string archivo)
    {
        if (!File.Exists(archivo)) return new List<string[]>();
        return File.ReadAllLines(archivo).Where(l => l.Trim() != "").Select(l => l.Split('|')).ToList();
    }

    // vuelve a escribir todo el archivo despues de un cambio
    public static void Reescribir(string archivo, List<string[]> registros)
    {
        File.WriteAllLines(archivo, registros.Select(r => string.Join("|", r)));
    }

    // guarda un archivo de salida (reporte o csv) en la carpeta y devuelve su ruta
    public static string Exportar(string nombre, List<string> lineas)
    {
        Directory.CreateDirectory(Carpeta);
        string ruta = Path.Combine(Carpeta, nombre);
        File.WriteAllLines(ruta, lineas, new UTF8Encoding(true));
        return ruta;
    }
}
