// v0.15 - Version final: separadores y animales ASCII

using Biblioteca;
using static Biblioteca.ModuloConsola;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        ModuloArte.Mostrar("BIENVENIDO", ModuloArte.Gato);
        Console.WriteLine("Los datos se guardan en: " + ModuloArchivo.Carpeta);
        int opcion = -1;

        while (opcion != 0)
        {
            ModuloArte.Menu();

            try
            {
                opcion = LeerNumero("Elige una opcion: ", 0, 9);

                if (opcion == 1) RegistrarPropietario();
                else if (opcion == 2) RegistrarMascota();
                else if (opcion == 3) AgendarCita();
                else if (opcion == 4) Buscar();
                else if (opcion == 5) VerReporte();
                else if (opcion == 6) ExportarReporte();
                else if (opcion == 7) CambiarEstado("Cancelada");
                else if (opcion == 8) EliminarMascota();
                else if (opcion == 9) CambiarEstado("Atendida");
            }
            catch (Exception e)
            {
                Console.WriteLine("Ocurrio un error: " + e.Message);
            }
        }

        ModuloArte.Mostrar("HASTA LUEGO", ModuloArte.GatoDormido);
    }

    // pide el DNI del dueño y el nombre de la mascota
    static (string dni, string nombre) PedirMascota() => (LeerTexto("DNI del dueño: "), LeerTexto("Nombre de la mascota: "));

    // registra un dueño nuevo
    static void RegistrarPropietario()
    {
        ModuloArte.Mostrar("REGISTRAR PROPIETARIO", ModuloArte.GatoSaludo);
        string dni = LeerTexto("DNI (8 numeros): ");
        if (!ModuloRegistro.DniValido(dni)) { Console.WriteLine("El DNI debe tener 8 numeros"); return; }
        if (ModuloBusqueda.BuscarPropietario(dni) != null) { Console.WriteLine("Ya existe un propietario con ese DNI"); return; }

        string nombre = LeerTexto("Nombre: ");
        string telefono = LeerTexto("Telefono (9 numeros): ");
        if (!ModuloRegistro.TelefonoValido(telefono)) { Console.WriteLine("El telefono debe tener 9 numeros"); return; }

        ModuloArchivo.Guardar(ModuloArchivo.Propietarios, dni + "|" + nombre + "|" + telefono);
        Console.WriteLine("Propietario registrado");
    }

    // registra una mascota de un dueño que ya existe
    static void RegistrarMascota()
    {
        ModuloArte.Mostrar("REGISTRAR MASCOTA", ModuloArte.Perro);
        string dni = LeerTexto("DNI del dueño: ");
        if (ModuloBusqueda.BuscarPropietario(dni) == null) { Console.WriteLine("No existe un propietario con ese DNI"); return; }

        string nombre = LeerTexto("Nombre de la mascota: ");
        if (ModuloBusqueda.BuscarMascota(dni, nombre) != null) { Console.WriteLine("Ese dueño ya tiene una mascota con ese nombre"); return; }

        string especie = LeerTexto("Especie: ");
        int edad = LeerNumero("Edad (0 a 100): ", 0, 100);
        string codigo = ModuloRegistro.GenerarCodigo("EXP-", ModuloArchivo.Mascotas, 4);

        ModuloArchivo.Guardar(ModuloArchivo.Mascotas, dni + "|" + nombre + "|" + especie + "|" + edad + "|" + codigo);
        Console.WriteLine("Mascota registrada con codigo " + codigo);
    }

    // agenda una cita, valida fecha, hora y turno libre
    static void AgendarCita()
    {
        ModuloArte.Mostrar("AGENDAR CITA", ModuloArte.Gato);
        var (dni, nombre) = PedirMascota();
        if (ModuloBusqueda.BuscarMascota(dni, nombre) == null) { Console.WriteLine("No se encontro esa mascota"); return; }

        string fecha = ModuloRegistro.NormalizarFecha(LeerTexto("Fecha (DD/MM/AAAA): "));
        string hora = LeerTexto("Hora (HH:MM): ");
        if (fecha == "" || !ModuloRegistro.HoraValida(hora)) { Console.WriteLine("Fecha u hora invalida"); return; }
        if (ModuloRegistro.TurnoOcupado(fecha, hora)) { Console.WriteLine("Ya existe una cita en ese dia y horario"); return; }

        string motivo = LeerTexto("Motivo: ");
        for (int i = 0; i < ModuloRegistro.Tipos.Length; i++) Console.WriteLine(i + ". " + ModuloRegistro.Tipos[i]);
        string tipo = ModuloRegistro.Tipos[LeerNumero("Tipo de tramite: ", 0, ModuloRegistro.Tipos.Length - 1)];
        string codigo = ModuloRegistro.GenerarCodigo("CIT-" + DateTime.Now.Year + "-", ModuloArchivo.Citas, 6);

        ModuloArchivo.Guardar(ModuloArchivo.Citas, string.Join("|", dni, nombre, fecha, hora, motivo, "Pendiente", codigo, tipo));
        Console.WriteLine("Cita agendada con codigo " + codigo);
    }

    // busca un texto y muestra lo que encuentre
    static void Buscar()
    {
        ModuloArte.Mostrar("BUSCAR", ModuloArte.GatoLupa);
        List<string> encontrados = ModuloBusqueda.Buscar(LeerTexto("Buscar: "));
        encontrados.ForEach(Console.WriteLine);
        if (encontrados.Count == 0) Console.WriteLine("No se encontraron resultados");
    }

    // muestra el reporte con las mascotas ordenadas
    static void VerReporte()
    {
        ModuloArte.Mostrar("REPORTE ORDENADO", ModuloArte.Vaca);
        Console.WriteLine("1. Ordenar por codigo\n2. Ordenar por nombre");
        ModuloReporte.GenerarReporte(LeerNumero("Criterio: ", 1, 2) == 2 ? 1 : 4).ForEach(Console.WriteLine);
    }

    // guarda el reporte en txt y csv
    static void ExportarReporte()
    {
        ModuloArte.Mostrar("EXPORTAR REPORTE", ModuloArte.Vaca);
        Console.WriteLine("Guardado en " + ModuloArchivo.Exportar("reporte.txt", ModuloReporte.GenerarReporte(4)));
        Console.WriteLine("Guardado en " + ModuloReporte.ExportarCsv());
    }

    // cancela o atiende una cita pidiendo su codigo y una confirmacion
    static void CambiarEstado(string estado)
    {
        bool atender = estado == "Atendida";
        ModuloArte.Mostrar(atender ? "ATENDER CITA" : "CANCELAR CITA", atender ? ModuloArte.Perro : ModuloArte.PerroTriste);
        string codigo = LeerTexto("Codigo de la cita: ");
        if (Confirmar("Cambiar la cita " + codigo + " a " + estado)) Console.WriteLine(ModuloEdicion.CambiarEstadoCita(codigo, estado));
    }

    // elimina una mascota pidiendo confirmacion
    static void EliminarMascota()
    {
        ModuloArte.Mostrar("ELIMINAR MASCOTA", ModuloArte.PerroTriste);
        var (dni, nombre) = PedirMascota();
        if (Confirmar("Eliminar a " + nombre)) Console.WriteLine(ModuloEdicion.EliminarMascota(dni, nombre));
    }
}
