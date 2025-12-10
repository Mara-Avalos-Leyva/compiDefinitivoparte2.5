using System;
using System.Collections.Generic;

// Definición de la clase Token
public class Token
{
    public int NumeroToken { get; set; } // Número del token
    public string Lexema { get; set; }   // Lexema (texto del token)
    public int Linea { get; set; }       // Línea donde se encontró el token

    public Token(int numeroToken, string lexema, int linea)
    {
        NumeroToken = numeroToken;
        Lexema = lexema;
        Linea = linea;
    }

    public override string ToString()
    {
        return $"Token: {NumeroToken}, Lexema: '{Lexema}', Línea: {Linea}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Introduce el texto a analizar y presiona Enter:");
        string inputText = Console.ReadLine();

        int estado = 0;
        string tokenCreado = string.Empty;
        char caracter;
        int lineaActual = 1; // Contador de líneas

        // Lista para almacenar los tokens
        List<Token> tokens = new List<Token>();

        foreach (char c in inputText)
        {
            caracter = c;
            int columna = SaberColumnaDelCaracter(caracter);
            Console.WriteLine($"Caracter: {caracter} Estado entrada: {estado}");
            estado = Clancy(estado, columna);
            Console.WriteLine($"Estado de salida: {estado}");

            // Contar líneas
            if (caracter == '\n')
            {
                lineaActual++;
            }

            if (EsUnError(estado))
            {
                tokenCreado += "<<<< error en ese caracter";
                tokens.Add(new Token(estado, tokenCreado, lineaActual));
                break;
            }

            if (EsTokenDirecto(estado))
            {
                tokens.Add(new Token(estado, tokenCreado + caracter, lineaActual));
                tokenCreado = string.Empty;
                estado = 0;
            }
            else if (EsTokenIndirecto(estado))
            {
                // Verificar si el token es una palabra reservada
                if (estado == 101) // Estado de identificador
                {
                    int codigoReservado = buscarEnPalabrasReservadas(tokenCreado);
                    if (codigoReservado != 101) // Si es una palabra reservada
                    {
                        tokens.Add(new Token(codigoReservado, tokenCreado, lineaActual));
                    }
                    else
                    {
                        tokens.Add(new Token(estado, tokenCreado, lineaActual));
                    }
                }
                else
                {
                    tokens.Add(new Token(estado, tokenCreado, lineaActual));
                }

                tokenCreado = string.Empty;
                estado = Clancy(0, columna);
            }

            if (estado != 0) tokenCreado += caracter;
        }

        // Procesamiento al final del input
        Console.WriteLine($"Caracter: eof Estado entrada: {estado}");
        estado = Clancy(estado, 23);
        Console.WriteLine($"Estado de salida: {estado}");

        if (EsUnError(estado))
        {
            tokenCreado += "<<<< error en ese caracter";
            tokens.Add(new Token(estado, tokenCreado, lineaActual));
        }

        if (EsTokenDirecto(estado))
        {
            tokens.Add(new Token(estado, tokenCreado, lineaActual));
        }
        else if (EsTokenIndirecto(estado))
        {
            tokens.Add(new Token(estado, tokenCreado, lineaActual));
        }

        // Actualizar tokens reservados
        ActualizarTokensReservados(tokens);

        // Imprimir los tokens generados
        foreach (Token token in tokens)
        {
            Console.WriteLine(token);
        }
    }

    private static void ActualizarTokensReservados(List<Token> tokens)
    {
        foreach (Token token in tokens)
        {
            if (token.NumeroToken == 101) // Si es un identificador
            {
                int codigoReservado = buscarEnPalabrasReservadas(token.Lexema);
                if (codigoReservado != 101) // Si es una palabra reservada
                {
                    token.NumeroToken = codigoReservado;
                }
            }
        }
    }

    private static int SaberColumnaDelCaracter(char caracter)
    {
        // Es la letra 'e' minúscula
        if (caracter == 'e') return 5;

        // Es una letra minúscula (a-z)
        else if (caracter >= 'a' && caracter <= 'z') return 0;

        // Es una letra mayúscula (A-Z)
        else if (caracter >= 'A' && caracter <= 'Z') return 1;

        // Es un dígito (0-9)
        else if (caracter >= '0' && caracter <= '9') return 2;

        // Es un guion bajo (_)
        else if (caracter == '_') return 3;

        // Es un punto (.)
        else if (caracter == '.') return 4;

        // Es un signo menos (-)
        else if (caracter == '-') return 6;

        // Es un signo más (+)
        else if (caracter == '+') return 7;

        // Es un apóstrofe (')
        else if (caracter == '\'') return 8;

        // Es una comilla doble (")
        else if (caracter == '\"') return 9;

        // Es un numeral (#)
        else if (caracter == '#') return 10;

        // Es un signo de dólar ($)
        else if (caracter == '$') return 11;

        // Es un signo de igual (=)
        else if (caracter == '=') return 12;

        // Es un asterisco (*)
        else if (caracter == '*') return 13;

        // Es una barra inclinada (/)
        else if (caracter == '/') return 14;

        // Es un signo de porcentaje (%)
        else if (caracter == '%') return 15;

        // Es una barra invertida (\)
        else if (caracter == '\\') return 16;

        // Es un signo de exclamación (!)
        else if (caracter == '!') return 17;

        // Es un signo de mayor que (>)
        else if (caracter == '>') return 18;

        // Es un signo de menor que (<)
        else if (caracter == '<') return 19;

        // Es un signo de ampersand (&)
        else if (caracter == '&') return 20;

        // Es un signo de barra vertical (|)
        else if (caracter == '|') return 21;

        // Es un salto de línea (\n)
        else if (caracter == '\n') return 22;

        // Es el fin del archivo (EOF)
        else if (caracter == '\0') return 23;

        // Es otro carácter no reconocido
        return 24;
    }

    private static int Clancy(int estado, int columna)
    {
        int[,] ClancyEstados = new int[,]
        {
            //   a-z A-Z 0-9  _   .   e   -   +   '   "   #   $   =   *   /   %   \   !   >   <   &   |  eol eof o.c
            //    0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19  20  21  22  23  24
            { 1 , -2, 3 , 0 , 0 , 1 , 17, 16, 9 , 10, 11, 12, 21, 18, 19, 20,112, 22, 23, 24, 25, 26, 0 , 0 , 0 }, //0    
            { 1 , 1 , 1 , 2 ,101, 1 ,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101}, //1    
            { 1 , 1 , 1 , 2 , -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1}, //2
            {102,102, 3 ,102, 4 , 6 ,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102}, //3    
            { -3, -3, 5 , -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3}, //4    
            {103,103, 5 ,103,103, 6 ,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103}, //5
            { -4, -4, 7 , -4, -4, -4, 8 , 8 , -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4}, //6
            {103,103, 7 ,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103}, //7
            { -5, -5, 7 , -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5}, //8
            { 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 ,104, 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , -6, -6, 9 }, //9     
            { 10, 10, 10, 10, 10, 10, 10, 10, 10,104, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, -6, -6, 10}, //10
            { 11, 11, 11, 11, 11, 11, 11, 11, 11, 11,104, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, -6, -6, 11}, //11
            { 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 13, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14,105,105, 14}, //12   
            { 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 15, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, -7, 13}, //13   
            { 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14,105,105, 14}, //14  
            { 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13,106, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, -7, 13}, //15  
            {107,107,107,107,107,107,107,128,107,107,107,107,123,107,107,107,107,107,107,107,107,107,107,107,107}, //16 
            {108,108,108,108,108,108,129,108,108,108,108,108,124,108,108,108,108,108,108,108,108,108,108,108,108}, //17 
            {109,109,109,109,109,109,109,109,109,109,109,109,125,130,109,109,109,109,109,109,109,109,109,109,109}, //18 
            {110,110,110,110,110,110,110,110,110,110,110,110,126,110,110,110,110,110,110,110,110,110,110,110,110}, //19 
            {111,111,111,111,111,111,111,111,111,111,111,111,127,111,111,111,111,111,111,111,111,111,111,111,111}, //20 
            {113,113,113,113,113,113,113,113,113,113,113,113,114,113,113,113,113,113,113,113,113,113,113,113,113}, //21 
            {122,122,122,122,122,122,122,122,122,122,122,122,115,122,122,122,122,122,122,122,122,122,122,122,122}, //22 
            {116,116,116,116,116,116,116,116,116,116,116,116,117,116,116,116,116,116,116,116,116,116,116,116,116}, //23 
            {118,118,118,118,118,118,118,118,118,118,118,118,119,118,118,118,118,118,118,118,118,118,118,118,118}, //24 
            { -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8,120, -8, -8, -8, -8}, //25 
            { -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9,121, -9, -9, -9}, //26 
        };

        Console.WriteLine($"{estado} - {columna}");
        return ClancyEstados[estado, columna];
    }

    private static bool EsUnError(int est)
    {
        if (est == -1)
        {
            Console.WriteLine("Error: -1 Descripcion: se intento terminar un identificador con un gion bajo");
            return true;
        }
        else if (est == -2)
        {
            Console.WriteLine("Error: -2 Descripcion: se intento iniciar un identificador con un caracter distinta a una minuscula");
            return true;
        }
        else if (est == -3)
        {
            Console.WriteLine("Error: -3 Descripcion: se intento iniciar un numero real sin ningun numero despues del punto");
            return true;
        }
        else if (est == -4)
        {
            Console.WriteLine("Error: -4 Descripcion: se intento iniciar un numero real con exponencial sin ningun numero o signo despues de la e");
            return true;
        }
        else if (est == -5)
        {
            Console.WriteLine("Error: -5 Descripcion: se intento iniciar un numero real con exponencial sin ningun numero despues del signo de la e");
            return true;
        }
        else if (est == -6)
        {
            Console.WriteLine("Error: -6 Descripcion: no se cerro un string");
            return true;
        }
        else if (est == -7)
        {
            Console.WriteLine("Error: -7 Descripcion: no se cerro un comentario");
            return true;
        }
        else if (est == -8)
        {
            Console.WriteLine("Error: -8 Descripcion: no se termino el signo and");
            return true;
        }
        else if (est == -9)
        {
            Console.WriteLine("Error: -9 Descripcion: no se termino el signo or");
            return true;
        }

        return false;
    }

    private static bool EsTokenIndirecto(int est)
    {
        return est == 101 || est == 102 || est == 103;
    }

    private static bool EsTokenDirecto(int est)
    {
        return est >= 104 && est <= 130;
    }

    private static int buscarEnPalabrasReservadas(string token)
    {
        if (token == "entero") return 131;
        else if (token == "real") return 132;
        else if (token == "logico") return 133;
        else if (token == "cadena") return 134;
        else if (token == "si") return 135;
        else if (token == "entonces") return 136;
        else if (token == "sino") return 137;
        else if (token == "hasta") return 138;
        else if (token == "hacer") return 139;
        else if (token == "desde") return 140;
        else if (token == "mientras") return 141;
        else if (token == "funcion") return 142;
        else if (token == "procedimiento") return 143;
        else if (token == "leer") return 144;
        else if (token == "escribir") return 145;
        else if (token == "inicio") return 146;
        else if (token == "fin") return 147;
        else if (token == "regresa") return 148;
        else if (token == "proyecto") return 149;
        else if (token == "nombre") return 150;
        else if (token == "falso") return 151;
        else if (token == "verdad") return 152;

        return 101; // Si no es una palabra reservada, devuelve el código de identificador
    }
}