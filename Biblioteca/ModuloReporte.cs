namespace Biblioteca;

// arma los textos que se muestran y el reporte general
static class ModuloReporte
{
    // muestra el DNI con asteriscos, solo se ven los ultimos 2 numeros
    public static string ProtegerDni(string dni) => new string('*', dni.Length - 2) + dni.Substring(dni.Length - 2);

    public static string LineaPropietario(string[] p) => p[1] + " | DNI: " + ProtegerDni(p[0]) + " | Telefono: " + p[2];

    public static string LineaMascota(string[] m) => m[4] + " | " + m[1] + " | " + m[2] + " | " + m[3] + " años | DNI dueño: " + ProtegerDni(m[0]);

    public static string LineaCita(string[] c) => c[6] + " | " + c[7] + " | " + c[2] + " " + c[3] + " | " + c[1] + " | " + c[4] + " | " + c[5];

    // arma el reporte, las mascotas salen ordenadas por la columna elegida (4 = codigo, 1 = nombre)
    public static List<string> GenerarReporte(int columna)
    {
        List<string[]> propietarios = ModuloArchivo.Leer(ModuloArchivo.Propietarios);
        List<string[]> mascotas = ModuloOrdenamiento.Ordenar(ModuloArchivo.Leer(ModuloArchivo.Mascotas), columna);
        List<string[]> citas = ModuloArchivo.Leer(ModuloArchivo.Citas);

        List<string> lineas = new List<string> { "REPORTE - CLINICA DR. LEO", "--- Propietarios ---" };
        lineas.AddRange(propietarios.Select(LineaPropietario));
        lineas.Add("--- Mascotas ---");
        lineas.AddRange(mascotas.Select(LineaMascota));
        lineas.Add("--- Citas ---");
        lineas.AddRange(citas.Select(LineaCita));
        lineas.Add("--- Totales ---");
        lineas.Add("Propietarios: " + propietarios.Count + " | Mascotas: " + mascotas.Count + " | Citas: " + citas.Count
            + " (Pendientes: " + citas.Count(c => c[5] == "Pendiente")
            + ", Atendidas: " + citas.Count(c => c[5] == "Atendida")
            + ", Canceladas: " + citas.Count(c => c[5] == "Cancelada") + ")");
        return lineas;
    }

    // guarda las mascotas con su dueño en expedientes.csv (cada campo entre comillas)
    public static string ExportarCsv()
    {
        List<string> lineas = new List<string> { "codigo,mascota,especie,edad,propietario,dni,telefono" };

        foreach (string[] m in ModuloOrdenamiento.Ordenar(ModuloArchivo.Leer(ModuloArchivo.Mascotas), 4))
        {
            string[] p = ModuloBusqueda.BuscarPropietario(m[0]);
            string[] campos = { m[4], m[1], m[2], m[3], p[1], ProtegerDni(m[0]), p[2] };
            lineas.Add(string.Join(",", campos.Select(c => "\"" + c.Replace("\"", "\"\"") + "\"")));
        }

        return ModuloArchivo.Exportar("expedientes.csv", lineas);
    }
}
