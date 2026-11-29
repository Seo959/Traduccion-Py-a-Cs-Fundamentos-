using System.Globalization;

namespace Biblioteca;

// validaciones, codigos y turnos
static class ModuloRegistro
{
    public static readonly string[] Tipos = { "Cita", "Venta", "Cirugia", "Otro" };

    public static bool DniValido(string dni) => dni.Length == 8 && dni.All(char.IsDigit);

    public static bool TelefonoValido(string telefono) => telefono.Length == 9 && telefono.All(char.IsDigit);

    public static bool HoraValida(string hora) =>
        DateTime.TryParseExact(hora, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

    // devuelve la fecha como DD/MM/AAAA (5/3/2026 pasa a 05/03/2026) o "" si no es valida
    public static string NormalizarFecha(string fecha)
    {
        bool valida = DateTime.TryParseExact(fecha, "d/M/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime f);
        return valida ? f.ToString("dd/MM/yyyy") : "";
    }

    // crea el siguiente codigo: el numero mas alto que existe + 1, ej: EXP-004
    public static string GenerarCodigo(string prefijo, string archivo, int columna)
    {
        int mayor = 0;

        foreach (string[] r in ModuloArchivo.Leer(archivo))
            mayor = Math.Max(mayor, int.Parse(r[columna].Split('-').Last()));

        return prefijo + (mayor + 1).ToString("000");
    }

    // dice si ya hay una cita pendiente en ese dia y hora (la fecha ya viene normalizada)
    public static bool TurnoOcupado(string fecha, string hora) =>
        ModuloArchivo.Leer(ModuloArchivo.Citas).Any(c => c[2] == fecha && c[3] == hora && c[5] == "Pendiente");
}
