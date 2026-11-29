namespace Biblioteca;

// cambia el estado de las citas y elimina mascotas
static class ModuloEdicion
{
    // cambia una cita pendiente a Cancelada o Atendida usando su codigo
    public static string CambiarEstadoCita(string codigo, string nuevoEstado)
    {
        List<string[]> citas = ModuloArchivo.Leer(ModuloArchivo.Citas);
        string[] cita = citas.FirstOrDefault(c => c[6].ToLower() == codigo.ToLower());

        if (cita == null) return "No existe una cita con ese codigo";
        if (cita[5] != "Pendiente") return "La cita ya esta " + cita[5].ToLower();

        cita[5] = nuevoEstado;
        ModuloArchivo.Reescribir(ModuloArchivo.Citas, citas);
        return "Cita " + nuevoEstado.ToLower();
    }

    // elimina una mascota, solo si no tiene citas registradas
    public static string EliminarMascota(string dni, string nombre)
    {
        if (ModuloBusqueda.BuscarMascota(dni, nombre) == null) return "No se encontro esa mascota";

        if (ModuloArchivo.Leer(ModuloArchivo.Citas).Any(c => c[0] == dni && c[1].ToLower() == nombre.ToLower()))
            return "No se puede eliminar: la mascota tiene citas";

        List<string[]> mascotas = ModuloArchivo.Leer(ModuloArchivo.Mascotas);
        mascotas.RemoveAll(m => m[0] == dni && m[1].ToLower() == nombre.ToLower());
        ModuloArchivo.Reescribir(ModuloArchivo.Mascotas, mascotas);
        return "Mascota eliminada";
    }
}
