namespace Biblioteca;

// lee lo que escribe el usuario
static class ModuloConsola
{
    // pide un texto, no deja que quede vacio ni que lleve el caracter |
    public static string LeerTexto(string mensaje)
    {
        string texto;

        do
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();
            if (texto.Contains('|')) Console.WriteLine("No se puede usar el caracter |");
        } while (texto == "" || texto.Contains('|'));

        return texto;
    }

    // pide un numero y repite la pregunta hasta que este entre el minimo y el maximo
    public static int LeerNumero(string mensaje, int minimo, int maximo)
    {
        int numero;

        while (!int.TryParse(LeerTexto(mensaje), out numero) || numero < minimo || numero > maximo)
            Console.WriteLine("Escribe un numero entre " + minimo + " y " + maximo);

        return numero;
    }

    // pregunta s/n y devuelve true solo si se responde s
    public static bool Confirmar(string mensaje)
    {
        return LeerTexto(mensaje + " (s/n): ").ToLower() == "s";
    }
}
