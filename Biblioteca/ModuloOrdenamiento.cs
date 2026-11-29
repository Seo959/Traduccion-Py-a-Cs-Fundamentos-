namespace Biblioteca;

// ordena registros de menor a mayor
static class ModuloOrdenamiento
{
    // metodo burbuja segun la columna elegida (sin importar mayusculas)
    public static List<string[]> Ordenar(List<string[]> registros, int columna)
    {
        for (int i = 0; i < registros.Count - 1; i++)
        {
            for (int j = 0; j < registros.Count - i - 1; j++)
            {
                if (string.Compare(registros[j][columna], registros[j + 1][columna], StringComparison.OrdinalIgnoreCase) > 0)
                    (registros[j], registros[j + 1]) = (registros[j + 1], registros[j]);
            }
        }

        return registros;
    }
}
