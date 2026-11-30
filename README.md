# Clínica Veterinaria Dr. Leo (v0.15)

Proyecto del curso **Fundamentos de Programación** (UPN). Es un programa de consola hecho en C# para
llevar el registro de una veterinaria: propietarios, mascotas y citas. Todo se guarda en archivos de texto.

## ¿Qué hace?

- Registrar propietarios (DNI de 8 números y teléfono de 9 números).
- Registrar mascotas con un código automático (EXP-001, EXP-002...).
- Agendar citas con fecha, hora y tipo de trámite (Cita, Venta, Cirugía u Otro). No deja dos citas en el mismo horario.
- Buscar por nombre, DNI, teléfono, código, etc.
- Ver el reporte con las mascotas ordenadas por código o por nombre (método burbuja).
- Exportar el reporte a `reporte.txt` y `expedientes.csv`.
- Cancelar o atender citas y eliminar mascotas.

## Requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Visual Studio Code (opcional)

## Cómo ejecutarlo

1. Descargar o clonar el repositorio.
2. Abrir una terminal dentro de la carpeta donde está `DrLeo.csproj`.
3. Escribir:

```
dotnet run
```

## Estructura

```
DrLeo.csproj
Program.cs              menú y pantallas
Biblioteca/
    ModuloArchivo.cs        guardar, leer y exportar archivos
    ModuloConsola.cs        leer lo que escribe el usuario
    ModuloRegistro.cs       validaciones, códigos y turnos
    ModuloBusqueda.cs       búsquedas
    ModuloOrdenamiento.cs   ordenamiento burbuja
    ModuloReporte.cs        reporte y csv
    ModuloEdicion.cs        cancelar/atender citas y eliminar mascotas
    ModuloArte.cs           dibujos ASCII y cuadros del menú
```

## Dónde se guardan los datos

En la carpeta `datos`, que se crea sola junto al programa (normalmente `bin/Debug/net8.0/datos`).
Cada registro es una línea y los campos van separados por `|`:

```
propietarios.txt   12345678|Ana Perez|987654321
mascotas.txt       12345678|Firulais|Perro|3|EXP-001
citas.txt          12345678|Firulais|05/12/2026|09:30|Vacuna|Pendiente|CIT-2026-001|Cita
```

## Ejemplo de uso

1. Opción 1: registrar al propietario con DNI 12345678.
2. Opción 2: registrar su mascota (sale el código EXP-001).
3. Opción 3: agendar una cita (sale el código CIT-2026-001).
4. Opción 5: ver el reporte ordenado.

## Historial de versiones

Cada versión está en su carpeta con un archivo `ACTUALIZACIONES.txt` donde se explica lo que cambió.
Esta es la versión final (0.15), con separadores y dibujos ASCII.

## Integrantes

- Arrelucea Camacho Angel
- Ortiz Hernandez Angel
- Danery Huaman Cruzado
- Fernando Chingay Quispe
- Perez Estela Alessandro

