using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static CompiDEFINITIVO.Form1;
using static CompiDEFINITIVO.Sintactico;

namespace CompiDEFINITIVO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        static bool lexicoErrorr = false;
        
        public class Token
        {
            public int NumeroToken { get; set; }
            public string Lexema { get; set; }
            public int Linea { get; set; }
            public string Descripcion { get; set; }
            public int Columna { get; set; }

            public Token(int numeroToken, string lexema, int linea, string descripcion, int columna)
            {
                NumeroToken = numeroToken;
                Lexema = lexema;
                Linea = linea;
                Descripcion = descripcion;
                Columna = columna;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string rutaTxT = "";

                using (OpenFileDialog openFileDialog = new OpenFileDialog())
                {
                    openFileDialog.Filter = "txt files (.txt)|.txt|All files (.)|.";

                    if (openFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        rutaTxT = openFileDialog.FileName;

                        // 1. Leer el archivo
                        string cadena = LeerArchivoTexto(rutaTxT);

                        // 2. Análisis léxico
                        Clancy(cadena);

                        // 3. Mostrar tokens en el DataGridView
                        //AgregarValoresAlDataGridView(tokens);

                        // 4. Análisis sintáctico
                        //Sintactico analizadorSintactico = new Sintactico(tokens, lexicoErrorr);
                        //analizadorSintactico.Analizar();

                        // 5. Mostrar mensaje de éxito
                        //MessageBox.Show("Análisis completado correctamente", "Éxito",
                         //               MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public string LeerArchivoTexto(string rutaArchivo)
        {
            if (!File.Exists(rutaArchivo))
            {
                throw new FileNotFoundException("El archivo no existe", rutaArchivo);
            }

            string contenido = File.ReadAllText(rutaArchivo);
            return contenido;
        }

       

        int Clancy(string entrada)
        {
            int[,] ClancyEstados = new int[,]
             {
            //   a-z A-Z 0-9  _   .   e   -   +   '   "   #   $   =   *   /   %   \   !   >   <   &   |   ;   :   (   )   ,   {    }  eol eof o.c
            //    0   1   2   3   4   5   6   7   8   9   10  11  12  13  14  15  16  17  18  19  20  21  22  23  24  25  26  27  28  29  30   31
                { 1 , -2, 3 , 0 , 0 , 1 , 17, 16, 9 , 10, 11, 12, 21, 18, 19, 20,112, 22, 23, 24, 25, 26,155,156,157,158,159,160,161, 0 , 0 , 0 }, //0    

                { 1 , 1 , 1 , 2 ,101, 1 ,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101,101}, //1    //identificadores // tokens indirectos
                { 1 , 1 , 1 , 2 , -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1, -1}, //2

                {102,102, 3 ,102, 4 , 6 ,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102,102}, //3    // numeros enteros //tokens indirectos

                { -3, -3, 5 , -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3, -3}, //4    // numeros reales //tokens indirectos
                {103,103, 5 ,103,103, 6 ,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103}, //5
                { -4, -4, 7 , -4, -4, -4, 8 , 8 , -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4, -4}, //6
                {103,103, 7 ,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103,103}, //7
                { -5, -5, 7 , -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5, -5}, //8

                { 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 ,104, 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , 9 , -6, -6, 9 }, //9     // strings // tokens directos
                { 10, 10, 10, 10, 10, 10, 10, 10, 10,104, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, -6, -6, 10}, //10
                { 11, 11, 11, 11, 11, 11, 11, 11, 11, 11,104, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, 11, -6, -6, 11}, //11

                { 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 13, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14,105,105, 14}, //12   // comentarios simples // tokens directos
                { 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 15, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, -7, 13}, //13   // comentarios multilinea // tokens directos
                { 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 14, 105,105, 14}, //14  // comentarios simples // tokens directos
                { 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13,106, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, 13, -7, 13}, //15  // comentarios multilinea // tokens directos

                {107,107,107,107,107,107,107,128,107,107,107,107,123,107,107,107,107,107,107,107,107,107,107,107,107,107,107,107,107,107,107,107}, //16 // operador suma y sumar numero a la variable (+=) y agregar 1 (++)

                {108,108,108,108,108,108,129,108,108,108,108,108,124,108,108,108,108,108,108,108,108,108,108,108,108,108,108,108,108,108,108,108}, //17 // operador resta y restar numero a la variable (-=) y dirminuir 1 (--)
                                                                  
                {109,109,109,109,109,109,109,109,109,109,109,109,125,130,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109,109}, //18 // operador de multiplicacion y multiplicar numero al a variable (*=) y elevar (**)

                {110,110,110,110,110,110,110,110,110,110,110,110,126,110,110,110,110,110,110,110,110,110,110,110,110,110,110,110,110,110,110,110}, //19 // operador de divicion y dividir numero a la variable (/=) 
                
                {111,111,111,111,111,111,111,111,111,111,111,111,127,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111,111}, //20 // operador de modulo y modular? numero a la variable (%=)
                                                                                                   
                {113,113,113,113,113,113,113,113,113,113,113,113,114,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113,113}, //21 // operador de igualdad y comparacion de iguanldad\

                {122,122,122,122,122,122,122,122,122,122,122,122,115,122,122,122,122,122,122,122,122,122,122,122,122,122,122,122,122,122,122,122}, //22 // operador de negacion y comparacion diferente que

                {116,116,116,116,116,116,116,116,116,116,116,116,117,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116,116}, //23 // operador mayor que y igual o mayor que (>=)

                {118,118,118,118,118,118,118,118,118,118,118,118,119,118,118,118,118,118,118,118,118,118,118,118,118,118,118,118,118,118,118,118}, //24 // operador menor que y igual o menor que (<=)

                { -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8,120, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8, -8}, //25 // operador logico and

                { -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9,121, -9, -9, -9, -9, -9, -9, -9, -9, -9, -9}, //26 // operador logico or


             };

            lexicoErrorr = false;

            int estadoActual = 0;
            string tokenCreado = string.Empty;
            int indiceCaracter = 0;
            int numeroLinea = 1;
            char cco = ' ';
            List<Token> tokens = new List<Token>();
            tokens.Clear();
            while (indiceCaracter < entrada.Length)
            {
                if(lexicoErrorr)
                {
                    AgregarValoresAlDataGridView(tokens);
                    return 0;
                }
                char c = entrada[indiceCaracter];
                int indiceColumna = SaberColumnaDelCaracter(c);

                estadoActual = ClancyEstados[estadoActual, indiceColumna];

                if (estadoActual > 100)
                {
                    if (!EsTokenIndirecto(estadoActual))
                    {
                        tokenCreado += c;
                    }
                    else if (EsTokenIndirecto(estadoActual))
                    {
                        indiceCaracter--;
                    }

                    if (estadoActual != 139 && estadoActual != 140)
                    {
                        tokens.Add(new Token(estadoActual, tokenCreado, numeroLinea,
                                          ObtenerMensajeToken(estadoActual), SaberColumnaDelCaracter(c)));
                        ActualizarTokensReservados(tokens);
                    }
                    tokenCreado = string.Empty;

                    estadoActual = 0;
                }
                else if (estadoActual < 0)
                {
                    MessageBox.Show("Se genero el token de error: " + estadoActual + " en la linea: " + numeroLinea+ ObtenerMensajeError(estadoActual));
                    AgregarValoresAlDataGridView(tokens);
                    lexicoErrorr = true;
                   
                    return estadoActual;
                }
                if (estadoActual != 0) tokenCreado += c;

                if (c == '\n')
                {
                    numeroLinea++;
                }

                indiceCaracter++;
                cco = c;
            }
            

            estadoActual = ClancyEstados[estadoActual, 30];

            if (estadoActual > 100)
            {
                if (!EsTokenIndirecto(estadoActual))
                {
                    tokenCreado += cco;
                }
                else if (EsTokenIndirecto(estadoActual))
                {
                    indiceCaracter--;
                }

                if (estadoActual != 139 && estadoActual != 140)
                {
                    tokens.Add(new Token(estadoActual, tokenCreado, numeroLinea,
                                      ObtenerMensajeToken(estadoActual), SaberColumnaDelCaracter(cco)));
                    ActualizarTokensReservados(tokens);
                }
                tokenCreado = string.Empty;

                estadoActual = 0;
            }
            else if (estadoActual < 0)
            {
                MessageBox.Show("Se genero el token de error: " + estadoActual + " en la linea: " + numeroLinea+ ObtenerMensajeError(estadoActual));
                AgregarValoresAlDataGridView(tokens);
                lexicoErrorr = true;

                return estadoActual;
            }


            AgregarValoresAlDataGridView(tokens);
            Sintactico analizadorSintactico = new Sintactico(tokens, lexicoErrorr);
            analizadorSintactico.Analizar();
            return estadoActual;
        }

        private static string ObtenerMensajeError(int est)
        {
            switch (est)
            {

               
                case -1: return "Error: -1 Descripción: se intentó terminar un identificador con un guion bajo";
                case -2: return "Error: -2 Descripción: se intentó iniciar un identificador con un caracter distinto a una minúscula";
                case -3: return "Error: -3 Descripción: se intentó iniciar un número real sin ningún número después del punto";
                case -4: return "Error: -4 Descripción: se intentó iniciar un número real con exponencial sin ningún número o signo después de la e";
                case -5: return "Error: -5 Descripción: se intentó iniciar un número real con exponencial sin ningún número después del signo de la e";
                case -6: return "Error: -6 Descripción: no se cerró un string";
                case -7: return "Error: -7 Descripción: no se cerró un comentario";
                case -8: return "Error: -8 Descripción: no se terminó el signo and";
                case -9: return "Error: -9 Descripción: no se terminó el signo or";
                default: return string.Empty;
            }
        }

        private static int SaberColumnaDelCaracter(char caracter)
        {
            // Mapeo de caracteres a columnas (según tu matriz clancyEstados)
            if (caracter == 'e') return 5;
            else if (caracter >= 'a' && caracter <= 'z') return 0;
            else if (caracter >= 'A' && caracter <= 'Z') return 1;
            else if (caracter >= '0' && caracter <= '9') return 2;
            else if (caracter == '_') return 3;
            else if (caracter == '.') return 4;
            else if (caracter == '-') return 6;
            else if (caracter == '+') return 7;
            else if (caracter == '\'') return 8;
            else if (caracter == '\"') return 9;
            else if (caracter == '#') return 10;
            else if (caracter == '$') return 11;
            else if (caracter == '=') return 12;
            else if (caracter == '*') return 13;
            else if (caracter == '/') return 14;
            else if (caracter == '%') return 15;
            else if (caracter == '\\') return 16;
            else if (caracter == '!') return 17;
            else if (caracter == '>') return 18;
            else if (caracter == '<') return 19;
            else if (caracter == '&') return 20;
            else if (caracter == '|') return 21;
            else if (caracter == ';') return 22;
            else if (caracter == ':') return 23;
            else if (caracter == '(') return 24;
            else if (caracter == ')') return 25;
            else if (caracter == ',') return 26;
            else if (caracter == '{') return 27;
            else if (caracter == '}') return 28;
            else if (caracter == '\n') return 29;
            else if (caracter == '\r') return 29;
            else if (caracter == '\0') return 30;
            else if (caracter == ' ') ;
            else if (caracter == '\t');
            else {
                MessageBox.Show($"Se detecto una caracter no permitido {caracter}");
                
                lexicoErrorr = true;

            }
            return 31; // Otros caracteres
        }

        private static string ObtenerMensajeToken(int est)
        {
            switch (est)
            {
                case 101: return "Identificador creado!";
                case 102: return "Número entero creado!";
                case 103: return "Número real creado!";
                case 104: return "String creado!";
                case 105: return "Comentario de una sola línea creado!";
                case 106: return "Comentario multilínea creado!";
                case 107: return "Suma creada!";
                case 108: return "Resta creada!";
                case 109: return "Multiplicación creada!";
                case 110: return "División creada!";
                case 111: return "Módulo creado!";
                case 112: return "División entera creada!";
                case 113: return "Asignación simple creada!";
                case 114: return "Comparación igual que creada!";
                case 115: return "Comparación diferente que creada!";
                case 116: return "Comparación mayor que creada!";
                case 117: return "Comparación menor o igual que creada!";
                case 118: return "Comparación menor que creada!";
                case 119: return "Comparación menor o igual que creada!";
                case 120: return "Operador lógico AND creado!";
                case 121: return "Operador lógico OR creado!";
                case 122: return "Operador lógico de negación creado!";
                case 123: return "Signo de asignación 'sumar a' creado!";
                case 124: return "Signo de asignación 'restar a' creado!";
                case 125: return "Signo de asignación 'multiplicar a' creado!";
                case 126: return "Signo de asignación 'dividir a' creado!";
                case 127: return "Signo de asignación 'modular a' creado!";
                case 128: return "Signo de agregación más creado!";
                case 129: return "Signo de agregación menos creado!";
                case 130: return "Signo de elevado o exponencial creado!";
                case 131: return "Palabra reservada: entero";
                case 132: return "Palabra reservada: real";
                case 133: return "Palabra reservada: logico";
                case 134: return "Palabra reservada: cadena";
                case 135: return "Palabra reservada: si";
                case 136: return "Palabra reservada: entonces";
                case 137: return "Palabra reservada: sino";
                case 138: return "Palabra reservada: hasta";
                case 139: return "Palabra reservada: hacer";
                case 140: return "Palabra reservada: desde";
                case 141: return "Palabra reservada: miestras";
                case 142: return "Palabra reservada: funcion";
                case 143: return "Palabra reservada: procedimineto";
                case 144: return "Palabra reservada: leer";
                case 145: return "Palabra reservada: escribir";
                case 146: return "Palabra reservada:inicio";
                case 147: return "Palabra reservada: fin";
                case 148: return "Palbra reservada: regresa";
                case 149: return "Palabra reservada: proyecto";
                case 150: return "Palabra reservada: nombre";
                case 151: return "Palabra reservada: falso";
                case 152: return "Palabra reservada: verdad";
                case 153: return "Palabra reservada: romper";
                case 160: return "Signo de abrir llave: {";
                case 161: return "Signo de cerrar llave: }";

                case -1: return "Error: -1 Descripción: se intentó terminar un identificador con un guion bajo";
                case -2: return "Error: -2 Descripción: se intentó iniciar un identificador con un caracter distinto a una minúscula";
                case -3: return "Error: -3 Descripción: se intentó iniciar un número real sin ningún número después del punto";
                case -4: return "Error: -4 Descripción: se intentó iniciar un número real con exponencial sin ningún número o signo después de la e";
                case -5: return "Error: -5 Descripción: se intentó iniciar un número real con exponencial sin ningún número después del signo de la e";
                case -6: return "Error: -6 Descripción: no se cerró un string";
                case -7: return "Error: -7 Descripción: no se cerró un comentario";
                case -8: return "Error: -8 Descripción: no se terminó el signo and";
                case -9: return "Error: -9 Descripción: no se terminó el signo or";
                
                default: return string.Empty;
                
            }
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
            else if (token == "romper") return 153;
            return 101;
        }

        private static void ActualizarTokensReservados(List<Token> tokens)
        {
            foreach (Token token in tokens)
            {
                if (token.NumeroToken == 101)
                {
                    int codigoReservado = buscarEnPalabrasReservadas(token.Lexema);
                    if (codigoReservado != 101)
                    {
                        token.NumeroToken = codigoReservado;
                        token.Descripcion = ObtenerMensajeToken(codigoReservado);
                    }
                }
            }
        }

        private void AgregarValoresAlDataGridView(List<Token> listaDeTokens)
        {
            dataGridView1.Rows.Clear();

            foreach (Token tokenData in listaDeTokens)
            {
                dataGridView1.Rows.Add(
                    tokenData.NumeroToken.ToString(),
                    tokenData.Lexema,
                    tokenData.Linea.ToString(),
                    tokenData.Descripcion,
                    tokenData.Columna.ToString());
            }
        }

        private static bool EsTokenIndirecto(int est)
        {
            return est == 101 || est == 102 || est == 103 || est == 107 || est == 108 ||
                   est == 109 || est == 110 || est == 111 || est == 122 || est == 123 ||
                   est == 116  || est == 113 || est == 118;
        }
    }

    public class Sintactico
    {
        private List<Form1.Token> tokens;
        private int i = 0;
        private Dictionary<string, bool> variablesDeclaradas = new Dictionary<string, bool>();
        private bool HuboUnError = false;
        private bool lexicoError = false;


        public class Variables
        {
            public string Nombre { get; set; }
            public string Tipo { get; set; }
            public int Dimencion1 { get; set; }
            public int Dimencion2 { get; set; }
            public string Namespace { get; set; }

            // Constructor vacío
            public Variables() { }

            // Constructor con parámetros
            public Variables(string nombre, string tipo, int dim1, int dim2, string ns)
            {
                Nombre = nombre;
                Tipo = tipo;
                Dimencion1 = dim1;
                Dimencion2 = dim2;
                Namespace = ns;
            }
        }

        public class GuardarFuncion
        {
            public string IdFuncion { get; set; }
            public string TipoRetorno { get; set; }
            public GuardarFuncion(string identificador, string tipoRetorno) 
            {
                IdFuncion = identificador;
                TipoRetorno = tipoRetorno;
            }
        }

        private List<Variables> listaVariables = new List<Variables>();
        private List<GuardarFuncion> listaFunciones = new List<GuardarFuncion>();
        private Variables parametroAnalizar = null;

        public Sintactico(List<Form1.Token> token, bool erro)
        {
            this.tokens = token;
            bool ban = true;
            lexicoError = erro;
            tokens.RemoveAll(tokens => tokens.NumeroToken == 105);
            tokens.RemoveAll(tokens => tokens.NumeroToken == 106);


        }

        private void MensajeError(string descripcion) 
        {
            if (!HuboUnError) 
            {
                HuboUnError = true;

                MessageBox.Show($"Error en línea {tokens[i].Linea}. {descripcion}",
                               "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
        }


        public void Analizar()
        {
            HuboUnError = false;


            if (tokens.Count  <= 0)
            {
                MessageBox.Show("no se inicio la sintaxis por que no hay tokens por recorrer.", "Éxito",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            else 
            {
                if (!lexicoError)
                {
                    Bloque_Principal();

                    if (!HuboUnError)
                    {
                        MessageBox.Show("Análisis sintáctico completado con éxito.", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }


                }

                

                

            }
            
        }
        public void Bloque_Principal()
        {

            if (tokens[i].NumeroToken != 149) // proyecto
            {
                MensajeError("Se esperaba 'proyecto'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'proyecto'",
                               //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken != 101) // ID
            {
                MensajeError("Se esperaba identificador del proyecto");
               
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador del proyecto",
                               //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ';'");
                
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ';'",
                               //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken == 131 || tokens[i].NumeroToken == 132 || tokens[i].NumeroToken == 133 || tokens[i].NumeroToken == 134)
            {
                Declaracion_Variables(tokens[i].Lexema, "global");
            }
            while (tokens[i].NumeroToken == 142)
            {
                Funcion();
            }
            if (tokens[i].NumeroToken == 143)
            {
                Procedimiento();
            }

            if (tokens[i].NumeroToken == 146)//if (tokens[i].NumeroToken == 146)
            {

                Bloque("global");

            }
            else
            {
                MensajeError("Se esperaba un inicio para el bloque final");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un inicio para el bloque final. token recivido:{tokens[i].Lexema}",
                  //             "Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            
        }


        private bool EsCompatible(string tipoDato, string valor)
        {
            if (tipoDato == "entero")
            {
                int intResult;
                return int.TryParse(valor, out intResult);
            }
            else if (tipoDato == "real")
            {
                float floatResult;
                return float.TryParse(valor, out floatResult);
            }
            else if (tipoDato == "logico")
            {
                return valor == "verdad" || valor == "falso";
            }
            else if (tipoDato == "cadena")
            {
                return valor.StartsWith("\"") && valor.EndsWith("\"");
            }
            else
            {
                MessageBox.Show($"Tipo de Dato No Soportado: {tipoDato}",
                               "Error Semántico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

       




        public void Declaracion_Variables(string tipoToken, string Namespace )
        {
            string tipoDato = tipoToken;
            List <int> dimenciones = new List<int>() { -1,-1};
            string identificador = " ";
            Siguiente_token();

            while (true) 
            {
                dimenciones = new List<int>() { -1, -1 };
                identificador = " ";

                if (tokens[i].NumeroToken != 101) // ID
                {

                    MensajeError("Se esperaba identificador de variable");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                identificador = tokens[i].Lexema;

                Siguiente_token();

                if (tokens[i].NumeroToken == 160) // {
                {
                    Siguiente_token();

                    if (tokens[i].NumeroToken != 102) // numero entero
                    {
                        MensajeError("Se esperaba un numero entero");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    dimenciones[0] = int.Parse(tokens[i].Lexema);
                    Siguiente_token();

                    if (tokens[i].NumeroToken == 159) // ,
                    {
                        Siguiente_token();

                        if (tokens[i].NumeroToken != 102) // numero entero
                        {
                            MensajeError("Se esperaba un numero entero");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        dimenciones[1] = int.Parse(tokens[i].Lexema);
                        Siguiente_token();
                    }
                    if (dimenciones[0] == 0 || dimenciones[1] == 0)
                    {
                        MensajeError("Error de semantica: no se pueden declarar arrwglos de cero dimenciones");
                        return;
                    }
                    if (tokens[i].NumeroToken != 161) // }
                    {
                        MensajeError("Se esperaba signo de cerrar llave");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                    Siguiente_token();
                }

                foreach (Variables i in listaVariables) 
                {
                    if (i.Nombre == identificador && i.Namespace == "global") 
                    {

                        MensajeError("Error de semantica: se intento declarar una variable con un identificador ya usado");
                        HuboUnError = true;
                        return;

                    }
                
                }
                foreach (Variables i in listaVariables)
                {
                    if (i.Nombre == identificador && i.Namespace == Namespace)
                    {

                        MensajeError("Error de semantica: se intento declarar una variable con un identificador ya usado");
                        HuboUnError = true;
                        return;

                    }

                }

                listaVariables.Add(new Variables(identificador, tipoDato,dimenciones[0], dimenciones[1], Namespace));
                if (tokens[i].NumeroToken == 113) // =
                {
                    
                    Siguiente_token();
                    if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104) // valor
                    {
                        if (dimenciones[0] != -1)
                    {
                        MensajeError("Error de semantica: se le esta asignancio solo un valor a un arreglo");
                        return;
                    }
                        if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                        {
                            MensajeError("Error de semantica: se esta intentando asiganar un valor de distinto tipo a una variable");
                            return;

                        }
                        Siguiente_token();

                    }
                    else if (tokens[i].NumeroToken == 160) // {
                    {
                        if (dimenciones[0] == -1)
                        {
                            MensajeError("Error de semantica: se esta asignando un arreglo a una variable que no es.");
                            HuboUnError = true;
                            return;
                        }
                        Siguiente_token();
                        if (tokens[i].NumeroToken == 160) //{ 
                        {
                            if (dimenciones[1] == -1)
                            {
                                MensajeError("Error de semantica: se esta empezando asignar valores a un arreglo de dos dimencion cuando en verdad es de una dimenciones");
                                HuboUnError = true;
                                return;
                            }
                            while (true)
                            {
                                if (tokens[i].NumeroToken == 160) //{
                                {
                                    dimenciones[0] -= 1;
                                    Siguiente_token();
                                    int columnas = dimenciones[1];

                                    while (true)
                                    {
                                       
                                       

                                        if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104) // valor
                                        {
                                            columnas -= 1;
                                            if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                                            {
                                                MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                                            }
                                            Siguiente_token();

                                        }
                                        else
                                        {
                                            MensajeError("Se esperaba un valor");
                                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                            return;
                                        }
                                        if (tokens[i].NumeroToken != 159) break; //,
                                        Siguiente_token();
                                    }
                                    if (columnas < 0)
                                    {
                                        MensajeError("Error de semantica: en una matriz de dos dimenciones se le asiganron valores de mas ");
                                        return;
                                    }

                                    if (columnas > 0)
                                    {
                                        MensajeError("Error de semantica: en una matriz de dos demenciones se le asiganron menos valores");
                                        return;
                                    }

                                    if (tokens[i].NumeroToken != 161) //}
                                    {
                                        MensajeError("Se esperaba signo de cerrar llave");
                                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }
                                    Siguiente_token();

                                }
                                if (tokens[i].NumeroToken != 159) break; //,
                                Siguiente_token();
                            }
                            if (dimenciones[0] < 0 )
                            {
                                MensajeError("Error de semantica: en un arreglo de dos dimenciones no cumple con la estructura");
                            }

                            if (dimenciones[0] > 0)
                            {
                                MensajeError("Error de semantica: en un arreglo de dos dimenciones no cumple con la estructura");
                            }
                        }
                        else if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 ||  tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104)
                        {
                            if (dimenciones[1] != -1)
                            {
                                MensajeError("Error de semantica: se esta empezando asignar valores a un arreglo de una dimencion cuando en verdad es de dos dimenciones");
                            }

                            if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                            {
                                MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                            }
                            Siguiente_token();

                            dimenciones[0] -= 1;
                            while (true)
                            {
                                if (tokens[i].NumeroToken != 159) break; //,

                                Siguiente_token();

                                if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104) // valor
                                {
                                    if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                                    {
                                        MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                                    }
                                    Siguiente_token();
                                    dimenciones[0] -= 1;
                                }
                                else 
                                {
                                    MensajeError("Se esperaba un valor");
                                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }

                            }
                            if (dimenciones[0] < 0)
                            {
                                MensajeError("Error de semantica: en un arrelo de una dimencion se asignaron valores de mas");
                                return;
                            }
                            if ((dimenciones[0] > 0))
                            {
                                MensajeError("Error de semantica: en un arrelo de una dimencion se asignaron menos valores");
                                return;
                            }
                        }
                        else
                        {
                            MensajeError("Se esperaba un valor o un arreglo: ");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (tokens[i].NumeroToken != 161) //}
                        {
                            MensajeError("Se esperaba signo de cerrar llave");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        Siguiente_token();

                    }
                    else
                    {
                        MensajeError("Se esperaba un valor o un arreglo: ");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                        
                }

                if (tokens[i].NumeroToken == 159) // ,
                {
                    Siguiente_token();
                    
                }
                else break;
                
            }

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ',' o ';' ");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

        }

        public void Funcion()
        {
            Siguiente_token(); //  'funcion'

            string tipoRetorno = tokens[i].Lexema;
            if (tokens[i].NumeroToken != 131 && tokens[i].NumeroToken != 132 &&
                tokens[i].NumeroToken != 133 && tokens[i].NumeroToken != 134)
            {
                MensajeError("Se esperaba tipo de retorno");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba tipo de retorno",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();
            string ID = tokens[i].Lexema;





            if (tokens[i].NumeroToken != 101) // ID
            {
                MensajeError("Se esperaba nombre de función");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba nombre de función",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            foreach (GuardarFuncion i in listaFunciones)
            {
                if (i.IdFuncion == ID)
                {

                    MensajeError("Error de semantica: se intento declarar una funcion con un identificador ya usado");
                    HuboUnError = true;
                    return;

                }

            }

            foreach (Variables i in listaVariables)
            {
                if (i.Nombre == ID && i.Namespace == "global")
                {

                    MensajeError("Error de semantica: se intento declarar una funcion con un identificador ya usado");
                    HuboUnError = true;
                    return;

                }

            }
            listaFunciones.Add(new GuardarFuncion(ID, tipoRetorno));
            Siguiente_token();

            if (tokens[i].NumeroToken == 157) // (
            {
                Parametros(ID);
            }

            if (tokens[i].NumeroToken != 146) // inicio
            {
                MensajeError("Se esperaba 'inicio'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'inicio'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Bloque_Funcion(tipoRetorno, ID);


           
        }

        public void Procedimiento()
        {
            Siguiente_token(); // 'procedimiento'
            string tipoRetorno ="NADA";
            
  
            string ID = tokens[i].Lexema;





            if (tokens[i].NumeroToken != 101) // ID
            {
                MensajeError("Se esperaba nombre de procedimiento");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba nombre de función",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            foreach (GuardarFuncion i in listaFunciones)
            {
                if (i.IdFuncion == ID)
                {

                    MensajeError("Error de semantica: se intento declarar un procedimiento con un identificador ya usado");
                    HuboUnError = true;
                    return;

                }

            }


            foreach (Variables i in listaVariables)
            {
                if (i.Nombre == ID && i.Namespace == "global")
                {

                    MensajeError("Error de semantica: se intento declarar un procedimiento con un identificador ya usado");
                    HuboUnError = true;
                    return;

                }

            }

            listaFunciones.Add(new GuardarFuncion(ID, tipoRetorno));
            Siguiente_token();

            if (tokens[i].NumeroToken == 157) // (
            {
                Parametros(ID);
            }

            if (tokens[i].NumeroToken != 146) // inicio
            {
                MensajeError("Se esperaba inicio");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba inicio. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken == 131 || tokens[i].NumeroToken == 132 || tokens[i].NumeroToken == 133 || tokens[i].NumeroToken == 134)
            {
                Declaracion_Variables(tokens[i].Lexema, ID);
            }

            Instrucciones(ID);

            
            if (tokens[i].NumeroToken != 147) // fin
            {
                MensajeError("Se esperaba fin");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba fin. token recivido:{tokens[i].Lexema}",
                                   //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
        }

        public void Parametros(string Namespace)
        {
            Siguiente_token(); // Consumir (

            while(tokens[i].NumeroToken != 158) // )
            {
               
                string tipoDato = tokens[i].Lexema;
                List<int> dimenciones = new List<int>() { -1, -1 };
                string identificador = " ";
                    
                if (tokens[i].NumeroToken != 131 && tokens[i].NumeroToken != 132 &&
                tokens[i].NumeroToken != 133 && tokens[i].NumeroToken != 134)
                {
                    MensajeError("Se esperaba tipo de parámetro");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba tipo de parámetro",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Siguiente_token();

                identificador = tokens[i].Lexema;
                if (tokens[i].NumeroToken != 101) // ID
                {
                    MensajeError("Se esperaba nombre de parámetro");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba nombre de parámetro",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

               
                Siguiente_token();
                    if (tokens[i].NumeroToken == 160) // {
                    {
                        Siguiente_token();

                        if (tokens[i].NumeroToken != 102) // numero entero
                        {
                            MensajeError("Se esperaba un numero entero");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        dimenciones[0] = int.Parse(tokens[i].Lexema);
                        Siguiente_token();

                        if (tokens[i].NumeroToken == 159) // ,
                        {
                            Siguiente_token();

                            if (tokens[i].NumeroToken != 102) // numero entero
                            {
                                MensajeError("Se esperaba un numero entero");
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }
                            dimenciones[1] = int.Parse(tokens[i].Lexema);
                            Siguiente_token();
                        }
                        if (dimenciones[0] == 0 || dimenciones[1] == 0)
                        {
                            MensajeError("Error de semantica: no se pueden declarar arrwglos de cero dimenciones");
                            return;
                        }
                        if (tokens[i].NumeroToken != 161) // }
                        {
                            MensajeError("Se esperaba signo de cerrar llave");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        Siguiente_token();
                    }

                    listaVariables.Add(new Variables(identificador,"p-"+ tipoDato, dimenciones[0], dimenciones[1], Namespace));
                    if (tokens[i].NumeroToken == 159) // ,
                {
                    Siguiente_token();
                }
                else break;
            }

            Siguiente_token(); // Consumir )
        }

        public void Bloque(string ns)
        {
            Siguiente_token(); // Consumir "inicio"

            while (Instrucciones(ns)) // }
            {
               

            }

            if (tokens[i].NumeroToken != 147) // fin
            {
                MensajeError("Se esperaba fin");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba fin. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token(); // Consumir }

        }

        private bool VerificarTipo(string nombretipo, int valornum) 
        {
            if (nombretipo == "entero" && valornum == 102) return true;
            else if (nombretipo == "cadena" && valornum == 104) return true;
            else if (nombretipo == "real" && valornum == 103) return true;
            else if (nombretipo == "logico" && valornum == 151) return true;
            else if (nombretipo == "logico" && valornum == 152) return true;
            return false;
        }

        public void Bloque_Funcion(string tipodedato, string Namespace)
        {
            if (tokens[i].NumeroToken != 146) // inicio
            {
                MensajeError("Se esperaba inicio");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba inicio. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            while (tokens[i].NumeroToken == 131 || tokens[i].NumeroToken == 132 || tokens[i].NumeroToken == 133 || tokens[i].NumeroToken == 134)
            {
                Declaracion_Variables(tokens[i].Lexema, Namespace);
            }
            
            Instrucciones(Namespace);
            while (tokens[i].NumeroToken == 131 || tokens[i].NumeroToken == 132 || tokens[i].NumeroToken == 133 || tokens[i].NumeroToken == 134)
            {
                Declaracion_Variables(tokens[i].Lexema,Namespace);
            }

            if (tokens[i].NumeroToken != 148) // regresar
            {
                MensajeError("Se esperaba regresar");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba regresar. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            string Resultado = Expresion_AND_OR(Namespace);

            if (Resultado == "nada" || Resultado == "error") // 
            {
                MensajeError("Se esperaba una expresion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return ;
            }

            if (Resultado != tipodedato) 
            {
                MensajeError("Error de semantica: se intento retornar una expresion que no es del mismo tipo que la funcion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ;. token recivido:{tokens[i].Lexema}",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ;");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ;. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken != 147) // fin
            {
                MensajeError(" Se esperaba fin");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba fin. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();


        }
        private void Romper()
        {
            Siguiente_token();

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ;");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ;. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

        }

        public bool Instrucciones(string ns)
        {

            switch (tokens[i].NumeroToken)
            {
                //case 131: case 132: case 133: case 134: Declaracion_Variables(tokens[i].Lexema); break;
                case 101: Asignacion(tokens[i].Lexema, ns); break;
                case 135: Si(ns); break;
                case 144: Leer(ns); break;
                case 145: Escribir(ns); break;
                case 140: Desde(ns); break;
                case 139: Hacer(ns); break;
                case 153: Romper(); break;
                default:
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Instrucción no válida",
                    //              "Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
            }
            return true;


        }

        public (int fila, int columna, string tipo) ParsearCadena(string entrada)
        {
            // Valores por defecto
            int fila = 0;
            int columna = 0;
            string tipo = entrada;

            if (string.IsNullOrWhiteSpace(entrada))
                return (fila, columna, tipo);

            try
            {
                // Separar por el último guion
                int posGuion = entrada.LastIndexOf('-');

                if (posGuion == -1)
                    return (fila, columna, tipo); // No tiene formato válido

                string partePosicion = entrada.Substring(0, posGuion);
                tipo = entrada.Substring(posGuion + 1);

                // Formato esperado: a4,10
                if (!partePosicion.StartsWith("a"))
                    return (fila, columna, tipo);

                partePosicion = partePosicion.Substring(1); // quitar 'a'

                // Dividir 4,10 → ["4","10"]
                string[] partes = partePosicion.Split(',');

                if (partes.Length != 2)
                    return (fila, columna, tipo);

                // Intentar parsear enteros
                if (int.TryParse(partes[0], out fila) &&
                    int.TryParse(partes[1], out columna))
                {
                    return (fila, columna, tipo);
                }

                // Si falla, regresar valores por defecto
                return (0, 0, tipo);
            }
            catch
            {
                // Por si algo extraño ocurre
                return (fila, columna, tipo);
            }
        }

        public void Asignacion(string identificador, string Namespace)
        {
            Siguiente_token();
           



            if (tokens[i].NumeroToken == 157) // (
            {
                bool encontrado = false;
                GuardarFuncion func = null;
                foreach (GuardarFuncion i in listaFunciones)
                {
                    if (i.IdFuncion == identificador)
                    {
                        encontrado = true;
                        func = i;
                    }

                }
                if (!encontrado)
                {

                    MensajeError("Error de semantica: se intento llamar a una funcion o preocedimiento que no existe");
                    HuboUnError = true;
                    return;

                }
                Siguiente_token();
                List<Variables> parametros = new List<Variables>();

                string prefijo = "p-";

                foreach (Variables v in listaVariables)
                {
                    if (v.Namespace == identificador && v.Tipo.StartsWith(prefijo))
                    {
                        parametros.Add(v);
                    }
                }
                if (parametros.Count > 0) parametroAnalizar = parametros[0];
                else parametroAnalizar = new Variables("no parametro", "no parametro", -1, -1, "no parametro");


                string tipoRetorno = Expresion_AND_OR(Namespace);
                if (tipoRetorno == "error")
                {

                    HuboUnError = true;
                    return;

                }
                while (tipoRetorno != "nada")
                {
                    if (parametros.Count != 0)
                    {
                        if (tipoRetorno.StartsWith("a"))
                        {
                            var resultado = ParsearCadena(tipoRetorno);
                            tipoRetorno = resultado.tipo;
                            if(resultado.fila != parametros[0].Dimencion1 && resultado.columna != parametros[0].Dimencion2)
                            {
                                MensajeError("Error de semantica: Se entrego un valor donde las dimenciones no corresponde con el parametro ");
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;

                            }
                        }
                        
                        if (parametros[0].Tipo.Substring(prefijo.Length) != tipoRetorno)
                        {
                            MensajeError("Error de semantica: Se entrego un parametro del tipo que no corresponde");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        parametros.RemoveAt(0);
                        if (tokens[i].NumeroToken == 159) // ,
                        {
                            Siguiente_token();
                        }
                        else break;
                        if (parametros.Count > 0) parametroAnalizar = parametros[0];
                        else parametroAnalizar = new Variables("no parametro", "no parametro", -1, -1, "no parametro");
                        tipoRetorno = Expresion_AND_OR(Namespace);

                        if (tipoRetorno == "nada")
                        {
                            MensajeError("Se esperaba una expresion");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    else
                    {
                        MensajeError("Error de semantica: Se entregaron parametros innecesarios");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                }
                if (parametros.Count > 0)// )
                {
                    MensajeError("Error de semantica: faltaron definir paramatros para la llamada de funcion )");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un )",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (tokens[i].NumeroToken != 158)// )
                {
                    MensajeError("Se esperaba un )");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un )",
                      //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Siguiente_token();
               




                //es un operador de asignacion
            } 
            else if (tokens[i].NumeroToken == 113 ||  tokens[i].NumeroToken == 123 || tokens[i].NumeroToken == 124 || tokens[i].NumeroToken == 125 || tokens[i].NumeroToken == 126 || tokens[i].NumeroToken == 127)
            { // (133 =)  (123 +=) (124 -=) (125 *=) (126 /=) (127 %=)
                
                bool encontrado = false;
                Variables var = new Variables();
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == "global")
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                if (!encontrado)
                {
                    MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                    HuboUnError = true;
                    return;
                }
                int columnas = var.Dimencion2;
                int renglones = var.Dimencion1;
                int tokenPasado = tokens[i].NumeroToken;

                string tipodato = "";
                if (var.Tipo.StartsWith("p-"))
                {
                    tipodato = var.Tipo.Substring(2);
                }
                else tipodato = var.Tipo; 

                if (renglones != -1)
                {
                    MensajeError("Error de semantica: se le esta asignancio solo un valor a un arreglo sin definir la posicion");
                    return;
                }

                if (tokenPasado != 113 && tipodato != "entero" && tipodato != "real")
                {
                    MensajeError("Error de semantica: no se puede utilizar un operador de asignacion compuesto con un id del tipo diferente a real o entero ");
                    return;
                }
                Siguiente_token();

 
               
              

                string Resultado = Expresion_AND_OR(Namespace);
               if (Resultado == "nada" || Resultado == "error") // 
               {
                    MensajeError("Se esperaba un valor o un arreglo: ");
                    HuboUnError = true;
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
               }

               if (Resultado != tipodato)
               {
                    MensajeError("Error de semantica: se intento usar un operador de asignacion tanto la variable como la expresion tiene que ser del mismo tipo");
                    return;
               }



            }
            else if(tokens[i].NumeroToken == 129 || tokens[i].NumeroToken == 128)
            {

                bool encontrado = false;
                Variables var = new Variables();
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == "global")
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                if (!encontrado)
                {
                    MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                    HuboUnError = true;
                    return;
                }

                int columnas = var.Dimencion2;
                int renglones = var.Dimencion1;
                int tokenPasado = tokens[i].NumeroToken;

                string tipodato = "";
                if (var.Tipo.StartsWith("p-"))
                {
                    tipodato = var.Tipo.Substring(2);
                }
                else tipodato = var.Tipo;

                if (renglones != -1)
                {
                    MensajeError("Error de semantica: se le esta incrementando o decrementando a un arreglo sin definir la posicion");
                    return;
                }

                if (tipodato != "entero" && tipodato != "real")
                {
                    MensajeError("Error de semantica: no se puede utilizar un operador de incremento o decremento con un id del tipo diferente a real o entero ");
                    return;
                }
                Siguiente_token();





             

            }
            else if (tokens[i].NumeroToken == 160) // {
            {
                bool encontrado = false;
                Variables var = new Variables();
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == "global")
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                if (!encontrado)
                {
                    MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                    HuboUnError = true;
                    return;
                }
                int columnas = var.Dimencion2;
                int renglones = var.Dimencion1;
                int tokenPasado = tokens[i].NumeroToken;

                 string tipodato = "";
                if (var.Tipo.StartsWith("p-"))
                {
                    tipodato = var.Tipo.Substring(2);
                }
                else tipodato = var.Tipo; 

                Siguiente_token();



                string Resultado = Expresion_AND_OR(Namespace);
                if (Resultado == "nada" || Resultado == "error") // 
                {
                    MensajeError("Se esperaba una expresion: ");
                    HuboUnError = true;
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (Resultado != "entero")
                {
                    MensajeError("Error de semantica: se esperaba un entero");
                    return;
                }


                if (renglones == -1)
                {
                    MensajeError("Error de semantica: el id usado no es arreglo, no se le pueden ponesr posiciones");
                    return;
                }

                Siguiente_token();
                int dimencion2 = -1;
                if (tokens[i].NumeroToken == 159) // ,
                {
                    Siguiente_token();

                    Resultado = Expresion_AND_OR(Namespace);
                    if (Resultado == "nada" || Resultado == "error") // 
                    {
                        MensajeError("Se esperaba una expresion: ");
                        HuboUnError = true;
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (Resultado != "entero")
                    {
                        MensajeError("Error de semantica: se esperaba un entero");
                        return;
                    }


                    if (columnas == -1)
                    {
                        MensajeError("Error de semantica: la cantidad de dimenciones no coiciden con las del arreglo llamado");
                        return;
                    }

                    
                }
                
                if (tokens[i].NumeroToken != 161) // }
                {
                    MensajeError("Se esperaba signo de cerrar llave");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Siguiente_token();



                if (tokens[i].NumeroToken == 113 || tokens[i].NumeroToken == 123 || tokens[i].NumeroToken == 124 || tokens[i].NumeroToken == 125 || tokens[i].NumeroToken == 126 || tokens[i].NumeroToken == 127)
                { // (133 =)  (123 +=) (124 -=) (125 *=) (126 /=) (127 %=)

                   
                   
                    tokenPasado = tokens[i].NumeroToken;

                    if (tokenPasado != 113 && tipodato != "entero" && tipodato != "real")
                    {
                        MensajeError("Error de semantica: no se puede utilizar un operador de asignacion compuesto con un id del tipo diferente a real o entero ");
                        return;
                    }
                    Siguiente_token();





                    Resultado = Expresion_AND_OR(Namespace);
                    if (Resultado == "nada" || Resultado == "error") // 
                    {
                        MensajeError("Se esperaba un valor o un arreglo: ");
                        HuboUnError = true;
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    if (Resultado != tipodato)
                    {
                        MensajeError("Error de semantica: se intento usar un operador de asignacion tanto la variable como la expresion tiene que ser del mismo tipo");
                        return;
                    }



                }

                else if (tokens[i].NumeroToken == 129 || tokens[i].NumeroToken == 128)
                {

                    if (tipodato != "entero" && tipodato != "real")
                    {
                        MensajeError("Error de semantica: no se puede utilizar un operador de incremento o decremento con un id del tipo diferente a real o entero ");
                        return;
                    }
                    Siguiente_token();


                }
                else
                {
                    MensajeError("Se esperaba un operador de asignacion o ++ o --");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '(' o un operador de asignacion o ++ o --",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }




            }
            else
            {
                MensajeError("Se esperaba '(' o un operador de asignacion o ++ o --");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '(' o un operador de asignacion o ++ o --",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError(" Se esperaba ';'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ';'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();




        }

        public void Si(string Namespace)
        {
            Siguiente_token(); //  'si'

            if (tokens[i].NumeroToken != 157) // (
            {
                MensajeError("Se esperaba '('");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '('",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
            string Resultado = Expresion_AND_OR(Namespace);
            if (Resultado == "nada" && Resultado == "error") // 
            {
                MensajeError("Se esperaba una expresion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Resultado != "logico" ) // 
            {
                MensajeError("Error de semantia: se esperaba una expresion logica");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (tokens[i].NumeroToken != 158) // )
            {
                MensajeError("Se esperaba ')'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken != 136) // entonces
            {
                MensajeError("Se esperaba 'entonces'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'entonces'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (Instrucciones(Namespace))
            {

            }else if (tokens[i].NumeroToken == 146)
            {
                Bloque(Namespace);

            } else
            {
                MensajeError("Se esperaba una intruccion o un bloque");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una intruccion o un bloque",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            if (tokens[i].NumeroToken == 137) // sino
            {
                Siguiente_token();
                if (Instrucciones(Namespace))
                {

                }
                else if (tokens[i].NumeroToken == 146)
                {
                    Bloque(Namespace);

                }
                else
                {
                    MensajeError("Se esperaba una intruccion o un bloque");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una intruccion o un bloque",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
        }

        public void Leer(string Namespace)
        {
            Siguiente_token(); //  'leer'

            if (tokens[i].NumeroToken != 157) // (
            {
                MensajeError("Se esperaba '('");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '('",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken == 104) // cadena
            {
                Siguiente_token();

                if (tokens[i].NumeroToken != 159) // ,
                {
                    MensajeError("Se esperaba coma ,");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba coma ,",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                Siguiente_token();


            }
            if(tokens[i].NumeroToken != 101) // ID
            {
                MensajeError("Se esperaba un id");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un id",
                             //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
                
            }
            string identificador = tokens[i].Lexema;
            foreach (GuardarFuncion i in listaFunciones)
            {

                if (i.IdFuncion == identificador)
                {

                    MensajeError("Error de semantica: se  esperaba una variable ");
                    HuboUnError = true;
                    return;

                }

            }
            bool encontrado = false;
            Variables var = new Variables();
            foreach (Variables objeto in listaVariables)
            {
                if (identificador == objeto.Nombre && objeto.Namespace == "global")
                {

                    var = objeto;
                    encontrado = true;
                    break;
                }

            }
            foreach (Variables objeto in listaVariables)
            {
                if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                {

                    var = objeto;
                    encontrado = true;
                    break;
                }

            }
            if (!encontrado)
            {
                MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                HuboUnError = true;
                return;
            }
            Siguiente_token();


            if (tokens[i].NumeroToken != 158) // )
            {
                MensajeError("Se esperaba ')'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ';'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ';'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
        }

        public void Escribir(string Namespace)
        {
            Siguiente_token(); //  'escribir'

            if (tokens[i].NumeroToken != 157) // (
            {
                MensajeError("Se esperaba '('");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '('",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Siguiente_token();

            if (tokens[i].NumeroToken == 104) // cadena
            {
                Siguiente_token();

                if (tokens[i].NumeroToken == 159) // ,
                {
                    Siguiente_token();

                    if (tokens[i].NumeroToken != 101) // ID
                    {
                        MensajeError("Se esperaba un id");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un id",
                                     //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;

                    }
                    string identificador = tokens[i].Lexema;
                    foreach (GuardarFuncion i in listaFunciones)
                    {

                        if (i.IdFuncion == identificador)
                        {

                            MensajeError("Error de semantica: se  esperaba una variable ");
                            HuboUnError = true;
                            return;

                        }

                    }
                    bool encontrado = false;
                    Variables var = new Variables();
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == "global")
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    if (!encontrado)
                    {
                        MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                        HuboUnError = true;
                        return;
                    }
                    Siguiente_token();
                }
            }
            else if (tokens[i].NumeroToken == 101) // ID
            {
                string identificador = tokens[i].Lexema;
                foreach (GuardarFuncion i in listaFunciones)
                {

                    if (i.IdFuncion == identificador)
                    {

                        MensajeError("Error de semantica: se  esperaba una variable ");
                        HuboUnError = true;
                        return;

                    }

                }
                bool encontrado = false;
                Variables var = new Variables();
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == "global")
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                foreach (Variables objeto in listaVariables)
                {
                    if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                    {

                        var = objeto;
                        encontrado = true;
                        break;
                    }

                }
                if (!encontrado)
                {
                    MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                    HuboUnError = true;
                    return;
                }
                Siguiente_token();

            }
            else
            {
                MensajeError("Se esperaba una cadena o un id");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una cadena o un id",
                             //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            if (tokens[i].NumeroToken != 158) // )
            {
                MensajeError("Se esperaba ')'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken != 155) // ;
            {
                MensajeError("Se esperaba ';'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ';'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
        }

        public void Desde(string Namespace)
        {
            Siguiente_token(); // 'desde'

            if (tokens[i].NumeroToken != 101) // ID
            {
                MensajeError("Se esperaba variable de control");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba variable de control",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string identificador = tokens[i].Lexema;
            foreach (GuardarFuncion i in listaFunciones)
            {

                if (i.IdFuncion == identificador)
                {

                    MensajeError("Error de semantica: se  esperaba una variable ");
                    HuboUnError = true;
                    return;

                }

            }
            bool encontrado = false;
            Variables var = new Variables();
            foreach (Variables objeto in listaVariables)
            {
                if (identificador == objeto.Nombre && objeto.Namespace == "global")
                {

                    var = objeto;
                    encontrado = true;
                    break;
                }

            }
            if (!encontrado)
            {
                MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                HuboUnError = true;
                return;
            }
            if (var.Tipo != "entero")

            {
                MensajeError("Error de semantica: se esperaba una variable de tipo entero");
                HuboUnError = true;
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken != 113) // =
            {
                MensajeError("Se esperaba '='");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '='",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            string Resultado = Expresion_AND_OR(Namespace);
            if (Resultado == "nada" || Resultado == "error") // 
            {
                MensajeError("Se esperaba una expresion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Resultado != "entero" ) // hasta
            {
                MensajeError("Error de semantica: se espera un valor de tipo entero");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'hasta'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tokens[i].NumeroToken != 138) // hasta
            {
                MensajeError("Se esperaba 'hasta'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'hasta'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
            Resultado = Expresion_AND_OR(Namespace);
            if (Resultado == "nada" || Resultado == "error") // 
            {
                MensajeError("Se esperaba una expresion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Resultado != "entero") // hasta
            {
                MensajeError("Error de semantica: se espera un valor de tipo entero");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'hasta'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (Instrucciones(Namespace))
            {

            }
            else if (tokens[i].NumeroToken == 146)
            {
                Bloque(Namespace);

            }
            else
            {
                MensajeError("Se esperaba una intruccion o un bloque");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una intruccion o un bloque",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



        }

        public void Mientras(string Namespace)
        {
            Siguiente_token(); //  'mientras'

            if (tokens[i].NumeroToken != 157) // (
            {
                MensajeError("Se esperaba '('");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '('",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
            ObtenerExpresion(); // Condición

            if (tokens[i].NumeroToken != 158) // )
            {
                MensajeError("Se esperaba ')'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
            Bloque(Namespace);
        }

        public void Hacer(string Namespace)
        {
            Siguiente_token(); // 'hacer'

            if (tokens[i].NumeroToken == 146)
            {
                Bloque(Namespace);

            }
            else
            {
                MensajeError("Se esperaba una intruccion o un bloque");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una intruccion o un bloque",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
          

            if (tokens[i].NumeroToken != 141) // mientras
            {
                MensajeError("Se esperaba 'mientras'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba 'mientras'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            if (tokens[i].NumeroToken != 157) // (
            {
                MensajeError("Se esperaba '('");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba '('",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            string Resultado = Expresion_AND_OR(Namespace);
            if (Resultado == "nada" && Resultado == "error") // 
            {
                MensajeError("Se esperaba una expresion");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Resultado != "logico") // 
            {
                MensajeError("Error de semantia: se esperaba una expresion logica");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (tokens[i].NumeroToken != 158) // )
            {
                MensajeError("Se esperaba ')'");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();

            
        }

        public void Cadena()
        {
            if (tokens[i].NumeroToken != 104) // String
            {
                MensajeError("Se esperaba cadena");
                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba cadena",
                              //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Siguiente_token();
        }

        private string Factor(string Namespace)
        {
            Console.WriteLine($"Entro a Factor. Token actual: {tokens[i].Lexema}");

            // Operador de negación (!)
            if (tokens[i].NumeroToken == 122) // !
            {
                Siguiente_token();
                string tipoRetorno = Expresion_AND_OR(Namespace);
                if (tipoRetorno == "nada") // 
                {
                    MensajeError("Se esperaba una expresion");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                return tipoRetorno;
                
            }

            // Identificador
            else if (tokens[i].NumeroToken == 101) // ID
            {
                string identificador = tokens[i].Lexema;
                Siguiente_token();

                // Llamada a función
                if (tokens[i].NumeroToken == 157) // (
                {
                    bool encontrado = false;
                    GuardarFuncion func = null;
                    foreach (GuardarFuncion i in listaFunciones)
                    {
                        if (i.IdFuncion == identificador)
                        {
                            encontrado = true;
                            func = i;
                        }

                    }
                    if (!encontrado)
                    {

                        MensajeError("Error de semantica: se intento llamar a una funcion o preocedimiento que no existe");
                        HuboUnError = true;
                        return "error";

                    }
                    Siguiente_token();
                    List<Variables> parametros = new List<Variables>();

                    string prefijo = "p-";

                    foreach (Variables v in listaVariables)
                    {
                        if (v.Namespace == identificador && v.Tipo.StartsWith(prefijo))
                        {
                            parametros.Add(v);
                        }
                    }
                    if (parametros.Count > 0) parametroAnalizar = parametros[0];
                    else parametroAnalizar = new Variables("no parametro", "no parametro", -1, -1, "no parametro");


                    string tipoRetorno = Expresion_AND_OR(Namespace);
                    if (tipoRetorno == "error")
                    {

                        HuboUnError = true;
                        return "error";

                    }
                    while (tipoRetorno != "nada")
                    {
                        if (parametros.Count != 0)
                        {
                            if (tipoRetorno.StartsWith("a"))
                            {
                                var resultado = ParsearCadena(tipoRetorno);
                                tipoRetorno = resultado.tipo;
                                if (resultado.fila != parametros[0].Dimencion1 && resultado.columna != parametros[0].Dimencion2)
                                {
                                    MensajeError("Error de semantica: Se entrego un valor donde las dimenciones no corresponde con el parametro ");
                                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return "error";

                                }
                            }

                            if (parametros[0].Tipo.Substring(prefijo.Length) != tipoRetorno)
                            {
                                MensajeError("Error de semantica: Se entrego un parametro del tipo que no corresponde");
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return "error";
                            }
                            parametros.RemoveAt(0);
                            if (tokens[i].NumeroToken == 159) // ,
                            {
                                Siguiente_token();
                            }
                            else break;
                            if (parametros.Count > 0) parametroAnalizar = parametros[0];
                            else parametroAnalizar = new Variables("no parametro", "no parametro", -1, -1, "no parametro");
                            tipoRetorno = Expresion_AND_OR(Namespace);

                            if (tipoRetorno == "nada")
                            {
                                MensajeError("Se esperaba una expresion");
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return "error";
                            }
                        }

                        else
                        {
                            MensajeError("Error de semantica: Se entregaron parametros innecesarios");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return "error";
                        }

                    }
                    if (parametros.Count > 0)// )
                    {
                        MensajeError("Error de semantica: faltaron definir paramatros para la llamada de funcion )");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un )",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }

                    if (tokens[i].NumeroToken != 158)// )
                    {
                        MensajeError("Se esperaba un )");
                        //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba un )",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    Siguiente_token();

                    return func.TipoRetorno;




                    //es un operador de asignacion
                }
                // Incremento/decremento
                else if (tokens[i].NumeroToken == 128 || tokens[i].NumeroToken == 129) // ++ o --
                {

                    bool encontrado = false;
                    Variables var = new Variables();
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == "global")
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    if (!encontrado)
                    {
                        MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                        HuboUnError = true;
                        return "error";
                    }
                    int columnas = var.Dimencion2;
                    int renglones = var.Dimencion1;
                    int tokenPasado = tokens[i].NumeroToken;

                    string tipodato = "";
                    if (var.Tipo.StartsWith("p-"))
                    {
                        tipodato = var.Tipo.Substring(2);
                    }
                    else tipodato = var.Tipo;

                    if (renglones != -1)
                    {
                        MensajeError("Error de semantica: se le esta incrementando o decrementando a un arreglo sin definir la posicion");
                        return "error";
                    }

                    if (tipodato != "entero" && tipodato != "real")
                    {
                        MensajeError("Error de semantica: no se puede utilizar un operador de incremento o decremento con un id del tipo diferente a real o entero ");
                        return "error";
                    }
                    Siguiente_token();

                    return tipodato;
                }
                else
                {
                    
                   
                    bool encontrado = false;
                    Variables var = new Variables();
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == "global")
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    foreach (Variables objeto in listaVariables)
                    {
                        if (identificador == objeto.Nombre && objeto.Namespace == Namespace)
                        {

                            var = objeto;
                            encontrado = true;
                            break;
                        }

                    }
                    if (!encontrado)
                    {
                        MensajeError("Error de semantica: se trato de usar un identificador que no esta declarado");
                        HuboUnError = true;
                        return "error";
                    }



                    bool posicionDefinida = false;
                    int columnas = var.Dimencion2;
                    int renglones = var.Dimencion1;

                    string tipodato = "";
                    if (var.Tipo.StartsWith("p-"))
                    {
                        tipodato = var.Tipo.Substring(2);
                    }
                    else tipodato = var.Tipo;


                    if (tokens[i].NumeroToken == 160) // {
                    {
                        posicionDefinida = true;   


                      
                        int tokenPasado = tokens[i].NumeroToken;
                        Siguiente_token();



                        string Resultado = Expresion_AND_OR(Namespace);
                        if (Resultado == "nada" || Resultado == "error") // 
                        {
                            MensajeError("Se esperaba una expresion: ");
                            HuboUnError = true;
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return "error";
                        }

                        if (Resultado != "entero")
                        {
                            MensajeError("Error de semantica: se esperaba un entero");
                            return "error";
                        }


                        if (renglones == -1)
                        {
                            MensajeError("Error de semantica: el id usado no es arreglo, no se le pueden ponesr posiciones");
                            return "error";
                        }

                        Siguiente_token();
                        int dimencion2 = -1;
                        if (tokens[i].NumeroToken == 159) // ,
                        {
                            Siguiente_token();

                            Resultado = Expresion_AND_OR(Namespace);
                            if (Resultado == "nada" || Resultado == "error") // 
                            {
                                MensajeError("Se esperaba una expresion: ");
                                HuboUnError = true;
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return "error";
                            }

                            if (Resultado != "entero")
                            {
                                MensajeError("Error de semantica: se esperaba un entero");
                                return "error";
                            }


                            if (columnas == -1)
                            {
                                MensajeError("Error de semantica: la cantidad de dimenciones no coiciden con las del arreglo llamado");
                                return "error";
                            }


                        }

                        if (tokens[i].NumeroToken != 161) // }
                        {
                            MensajeError("Se esperaba signo de cerrar llave");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return "error";
                        }
                        Siguiente_token();


                    }


                    if (tokens[i].NumeroToken == 128 || tokens[i].NumeroToken == 129) // ++ o --
                    {
                        if (!posicionDefinida && renglones != -1 )
                        {
                            MensajeError("Error de semantica: no se puede utilizar un operador de incremento o decremento con un arreglo directamente ");
                            return "error";
                        }
                        if (tipodato != "entero" && tipodato != "real")
                        {
                            MensajeError("Error de semantica: no se puede utilizar un operador de incremento o decremento con un id del tipo diferente a real o entero ");
                            return "error";
                        }
                        Siguiente_token();

                        return tipodato;
                    }

                    if (!posicionDefinida && renglones != -1)
                    {
                        return "a" + renglones.ToString()+","+ columnas.ToString()+"-"+ tipodato; // retorna 

                    }
                    
                    return tipodato;
                
                }
            


                
            }

            // Número entero
            else if (tokens[i].NumeroToken == 102)
            {
                Siguiente_token();
                return "entero";
            }

            // Número real
            else if (tokens[i].NumeroToken == 103)
            {
                Siguiente_token();
                return "real";
            }

            // Cadena
            else if (tokens[i].NumeroToken == 104)
            {
                Siguiente_token();
                return "cadena";
            }

            // Booleanos
            else if (tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152) // falso o verdad
            {
                Siguiente_token();
                return "logico";
            }

            // Expresión entre paréntesis
            else if (tokens[i].NumeroToken == 157) // (
            {
                Siguiente_token();
                string tipoRetorno = Expresion_AND_OR(Namespace);
                if (tipoRetorno == "nada") // 
                {
                    MensajeError("Se esperaba una expresion");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }

                if (tokens[i].NumeroToken != 158) // )
                {
                    MensajeError("Se esperaba ')'");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                                  //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                Siguiente_token();
                return tipoRetorno;
            }

            else if (tokens[i].NumeroToken == 160) // {
            {
                if (parametroAnalizar == null)
                {
                    MensajeError("Error de semantica: no se puede crear un arreglo en este contexto.");
                    HuboUnError = true;
                    return "error";
                }

                if (parametroAnalizar.Nombre == "no parametro")
                {
                    MensajeError("Error de semantica: Se entregaron parametros innecesarios");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba una expresion. token recivido:{tokens[i].Lexema}",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }

                List<int> dimenciones = new List<int>() { parametroAnalizar.Dimencion1, parametroAnalizar.Dimencion2};
                string tipoDato = parametroAnalizar.Tipo.Substring(2);


                if (dimenciones[0] == -1)
                {
                    MensajeError("Error de semantica: se esta asignando un arreglo a una variable que no es.");
                    HuboUnError = true;
                    return "error";
                }
                Siguiente_token();
                if (tokens[i].NumeroToken == 160) //{ 
                {
                    if (dimenciones[1] == -1)
                    {
                        MensajeError("Error de semantica: se esta empezando asignar valores a un arreglo de dos dimencion cuando en verdad es de una dimenciones");
                        HuboUnError = true;
                        return "error";
                    }
                    while (true)
                    {
                        if (tokens[i].NumeroToken == 160) //{
                        {
                            dimenciones[0] -= 1;
                            Siguiente_token();
                            int columnas = dimenciones[1];

                            while (true)
                            {



                                if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104) // valor
                                {
                                    columnas -= 1;
                                    if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                                    {
                                        MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                                    }
                                    Siguiente_token();

                                }
                                else
                                {
                                    MensajeError("Se esperaba un valor");
                                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return "error";
                                }
                                if (tokens[i].NumeroToken != 159) break; //,
                                Siguiente_token();
                            }
                            if (columnas < 0)
                            {
                                MensajeError("Error de semantica: en una matriz de dos dimenciones se le asiganron valores de mas ");
                                return "error";
                            }

                            if (columnas > 0)
                            {
                                MensajeError("Error de semantica: en una matriz de dos demenciones se le asiganron menos valores");
                                return "error";
                            }

                            if (tokens[i].NumeroToken != 161) //}
                            {
                                MensajeError("Se esperaba signo de cerrar llave");
                                //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return "error";
                            }
                            Siguiente_token();

                        }
                        if (tokens[i].NumeroToken != 159) break; //,
                        Siguiente_token();
                    }
                    if (dimenciones[0] < 0)
                    {
                        MensajeError("Error de semantica: en un arreglo de dos dimenciones no cumple con la estructura");
                    }

                    if (dimenciones[0] > 0)
                    {
                        MensajeError("Error de semantica: en un arreglo de dos dimenciones no cumple con la estructura");
                    }
                }
                else if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104)
                {
                    if (dimenciones[1] != -1)
                    {
                        MensajeError("Error de semantica: se esta empezando asignar valores a un arreglo de una dimencion cuando en verdad es de dos dimenciones");
                    }

                    if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                    {
                        MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                    }
                    Siguiente_token();

                    dimenciones[0] -= 1;
                    while (true)
                    {
                        if (tokens[i].NumeroToken != 159) break; //,

                        Siguiente_token();

                        if (tokens[i].NumeroToken == 101 || tokens[i].NumeroToken == 102 || tokens[i].NumeroToken == 151 || tokens[i].NumeroToken == 152 || tokens[i].NumeroToken == 103 || tokens[i].NumeroToken == 104) // valor
                        {
                            if (!VerificarTipo(tipoDato, tokens[i].NumeroToken))
                            {
                                MensajeError("Error de semantica: los valores que se estan asiganando no conciden con el tipo de dato de la variable");
                            }
                            Siguiente_token();
                            dimenciones[0] -= 1;
                        }
                        else
                        {
                            MensajeError("Se esperaba un valor");
                            //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                            //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return "error";
                        }

                    }
                    if (dimenciones[0] < 0)
                    {
                        MensajeError("Error de semantica: en un arrelo de una dimencion se asignaron valores de mas");
                        return "error";
                    }
                    if ((dimenciones[0] > 0))
                    {
                        MensajeError("Error de semantica: en un arrelo de una dimencion se asignaron menos valores");
                        return "error";
                    }
                }
                else
                {
                    MensajeError("Se esperaba un valor o un arreglo: ");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba ',' o ';'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }

                if (tokens[i].NumeroToken != 161) //}
                {
                    MensajeError("Se esperaba signo de cerrar llave");
                    //MessageBox.Show($"Error de Sintaxis en línea {tokens[i].Linea}. Se esperaba identificador de variable",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                Siguiente_token();

                return "a" + dimenciones[1].ToString() + "," + dimenciones[0].ToString() + "-" + tipoDato;

            }

            return "nada";
        }


        //no habra compatibilidad entre tipos pipipipipipi

        public string ObtenerTipoFlexible(string entrada)
        {
            if (string.IsNullOrWhiteSpace(entrada))
                return "";

            int indiceGuion = entrada.LastIndexOf('-');

            // Si no hay guion, devolver tal cual
            if (indiceGuion == -1)
                return entrada;

            return entrada.Substring(indiceGuion + 1);
        }

        private string Termino(string ns)
        {
            Console.WriteLine($"Entro a Termino. Token actual: {tokens[i].Lexema}");
            string tipoRetorno = Factor(ns);
            
            if ( tipoRetorno == "error") 
            {
                MensajeError("Se esperaba un factor )");
                //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }

            while (true)
            {
                // Operadores de término: *, /, %, **, \, &&
                if (tokens[i].NumeroToken == 109 || // *
                    tokens[i].NumeroToken == 110 || // /
                    tokens[i].NumeroToken == 111 || // %
                    tokens[i].NumeroToken == 130 || // **
                    tokens[i].NumeroToken == 112 ) // \
                   
                {
                    if (tipoRetorno != "entero" && tipoRetorno != "real")
                    {
                        MensajeError("Error de semantica: se intento usar un operador de termino con un factor que no es real o entero )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    Siguiente_token();
                    string tipoRetorno2 = Factor(ns);
                    if (tipoRetorno2 == "error")
                    {
                        MensajeError("Se esperaba un factor )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    if (tipoRetorno2 != "entero" && tipoRetorno2 != "real")
                    {
                        MensajeError("Error de semantica: se intento usar un operador de termino con un factor que no es real o entero )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }


                    if (tipoRetorno != tipoRetorno2)
                    {
                        MensajeError("Error de semantica: se intento usar un operador aritmetico con dos factores que no tienen exactamente el mismo tipo de datos  )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }


                }
                
                else
                {
                    break;
                }
            }

            return tipoRetorno;
        }

        private string Expresion_Simple(string ns)
        {
            Console.WriteLine($"Entro a Expresion_Simple. Token actual: {tokens[i].Lexema}");

            // Operadores unarios + y -
            bool unario = false;


            if (tokens[i].NumeroToken == 107 || tokens[i].NumeroToken == 108) // + o -
            {
                unario = true;
                Siguiente_token();
            }

            string tipoRetorno = Termino(ns);
            if (tipoRetorno == "error")
            {
                MensajeError("Se esperaba un termino)");
                //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }
            if (unario == true && tipoRetorno != "entero" && tipoRetorno != "real")
            {
                MensajeError("Error de semantica: se intento utilizar un operador unario con un termino distinto a un valor entero)");
                //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }
            while (true)
            {
                // Operadores: +, -, ||
                if (tokens[i].NumeroToken == 107 || // +
                    tokens[i].NumeroToken == 108 ) // -
                    
                {
                    if (tipoRetorno != "entero" && tipoRetorno != "real")
                    {
                        MensajeError("Error de semantica: se intento hacer una suma o una resta con un termino que no es real o entero )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    Siguiente_token();
                    string tipoRetorno2 = Termino(ns);
                    
                    if (tipoRetorno2 == "error" || tipoRetorno2 == "nada")
                    {
                        MensajeError("Se esperaba un termino )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    if (tipoRetorno2 != "entero" && tipoRetorno2 != "real")
                    {
                        MensajeError("Error de semantica: se intento usar un operador unario con un termino que no es real o entero )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }

                    if (tipoRetorno != tipoRetorno2)
                    {
                        MensajeError("Error de semantica: se intento sumar o restar con dos terminos que no tienen exactamente el mismo tipo de datos o la misma cantidad de dimensiones )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }


                }
                 
                else
                {
                    break;
                }
            }

            return tipoRetorno;
        }


        private string Expresion(string ns)
        {
            Console.WriteLine($"Entro a Expresion. Token actual: {tokens[i].Lexema}");

            string tipoRetorno = Expresion_Simple(ns);
            if (tipoRetorno == "error")
            {
                MensajeError("Se esperaba un expresion_simple)");
                //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }
            // Operadores relacionales: ==, !=, >, <, >=, <=
            if (tokens[i].NumeroToken == 114 || // ==
                tokens[i].NumeroToken == 115) // !=

            {
                if (tipoRetorno == "nada")
                {
                    MensajeError("Error de semantica: se intento usar un operador de comparacion con una variable que no retorna nada)");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                Siguiente_token();
                string tipoRetorno2 = Expresion_Simple(ns);
                if (tipoRetorno2 == "error")
                {
                    MensajeError("Se esperaba un expresion_simple )");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                if (tipoRetorno2 == "nada")
                {
                    MensajeError("Error de semantica: se intento usar un operador de comparacion con una variable que no retorna nada)");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
               
                if(tipoRetorno != tipoRetorno2)
                {
                    MensajeError("Error de semantica: se intento comparar dos variables de tipos diferentes que no cumples con la misma catidad de dimenciones en caso de ser arreglos )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
            }
            else if (tokens[i].NumeroToken == 116 || tokens[i].NumeroToken == 118 || tokens[i].NumeroToken == 117 || tokens[i].NumeroToken == 119)
            {
                if (tipoRetorno != "entero" && tipoRetorno != "real")
                {
                    MensajeError("Error de semantica: se intento usar un operador de cantida en una expresion simple que no es entera ni real )");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                Siguiente_token();
                tipoRetorno = Expresion_Simple(ns);
                if (tipoRetorno == "error")
                {
                    MensajeError("Se esperaba un expresion_simple )");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                if (tipoRetorno != "entero" && tipoRetorno != "real")
                {
                    MensajeError("Error de semantica: se intento usar un operador de cantida en una expresion simple que no es entera ni real)");
                    //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                    //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return "error";
                }
                tipoRetorno = "logico";
            }   

                return tipoRetorno;
        }

        private string Expresion_AND_OR(string ns)
        {
            Console.WriteLine($"Entro a Expresion_Simple. Token actual: {tokens[i].Lexema}");

            // Operadores unarios + y -
           

            string tipoRetorno = Expresion(ns);
            if (tipoRetorno == "error")
            {
                MensajeError("Se esperaba una expresion)");
                //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return "error";
            }
         
            while (true)
            {
               
                if (tokens[i].NumeroToken == 121 || tokens[i].NumeroToken == 120)  // ||
                {
                    if (tipoRetorno != "logico")
                    {
                        MensajeError("Error de semantica: se intento usar un operador or(||) O and(&&) con una expresion que no era logico)");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    Siguiente_token();
                    tipoRetorno = Expresion(ns);
                    if (tipoRetorno == "error")
                    {
                        MensajeError("Se esperaba un expresion )");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                    if (tipoRetorno != "logico")
                    {
                        MensajeError("Error de semantica:  se intento usar un operador or(||) O and(&&) con una expresion que no era logico)");
                        //MessageBox.Show($"Error de sintaxis en línea {tokens[i].Linea}. Se esperaba ')'",
                        //"Error de Sintaxis", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return "error";
                    }
                }

                

                else
                {
                    break;
                }
            }

            return tipoRetorno;
        }

        private string ObtenerExpresion()
        {
            StringBuilder expresion = new StringBuilder();

            while (tokens[i].NumeroToken != 158 && // )
                tokens[i].NumeroToken != 155 && // ;
                tokens[i].NumeroToken != 159 && // ,
                tokens[i].NumeroToken != 136 && // entonces
                tokens[i].NumeroToken != 138 && // hasta
                tokens[i].NumeroToken != 139) // hacer
            {
                expresion.Append(tokens[i].Lexema);
                Siguiente_token();
            }

            return expresion.ToString();
        }

        private void Siguiente_token()
        {
            if (i < tokens.Count - 1)
            {
                i++;
            }
        }
    }
}