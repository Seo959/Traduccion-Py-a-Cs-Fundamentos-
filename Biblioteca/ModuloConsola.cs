namespace Biblioteca;

// modulo de consola: lee lo que escribe el usuario
static class ModuloConsola
{
    // esto pide un texto, no deja que quede vacio ni que lleve el caracter |
    public static string LeerTexto(string mensaje)
    {
        string texto = "";

        while (texto == "")
        {
            Console.Write(mensaje);
            texto = (Console.ReadLine() ?? "").Trim();

            if (texto.Contains('|'))
            {
                Console.WriteLine("No se puede usar el caracter |");
                texto = "";
            }
        }

        return texto;
    }

    // esto pide un numero y repite la pregunta hasta que este entre el minimo y el maximo
    public static int LeerNumero(string mensaje, int minimo, int maximo)
    {
        while (true)
        {
            if (int.TryParse(LeerTexto(mensaje), out int numero) && numero >= minimo && numero <= maximo)
            {
                return numero;
            }

            Console.WriteLine("Escribe un numero entre " + minimo + " y " + maximo);
        }
    }

    // esto pregunta s/n y devuelve true solo si se responde s
    public static bool Confirmar(string mensaje)
    {
        return LeerTexto(mensaje + " (s/n): ").ToLower() == "s";
    }
}
