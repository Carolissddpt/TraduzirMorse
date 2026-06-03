using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using TraduzirMorse;

namespace TraduzirMorse
{
    public partial class TraduzirMorse : Form
    {
        private Dictionary<string, string> morse = new Dictionary<string, string>()
{
{".-", "A"},
{"-...", "B"},
{"-.-.", "C"},
{"-..", "D"},
{".", "E"},
{"..-.", "F"},
{"--.", "G"},
{"....", "H"},
{"..", "I"},
{".---", "J"},
{"-.-", "K"},
{".-..", "L"},
{"--", "M"},
{"-.", "N"},
{"---", "O"},
{".--.", "P"},
{"--.-", "Q"},
{".-.", "R"},
{"...", "S"},
{"-", "T"},
{"..-", "U"},
{"...-", "V"},
{".--", "W"},
{"-..-", "X"},
{"-.--", "Y"},
{"--..", "Z"},
        {"-----", "0"},
                {".----", "1"},
        {"..---", "2"},
        { "...--", "3"},
        { "....-", "4"},
        { ".....", "5"},
        { "-....", "6"},
        { "--...", "7"},
        { "---..", "8"},
        { "----.", "9"}
    };

public TraduzirMorse()
{
    InitializeComponent();
}

private void btnTraduzir_Click(object sender, EventArgs e)
{
    string entrada = txtEntrada.Text.Trim();

    if (string.IsNullOrEmpty(entrada))
    {
        MessageBox.Show("Digite um texto ou código Morse.");
        return;
    }

    bool ehMorse = true;

    foreach (char c in entrada)
    {
        if (c != '.' && c != '-' && c != ' ' && c != '/')
        {
            ehMorse = false;
            break;
        }
    }

    if (ehMorse)
        MorseParaTexto(entrada);
    else
        TextoParaMorse(entrada);
}

private void MorseParaTexto(string codigo)
{
    StringBuilder resultado = new StringBuilder();

    string[] letras = codigo.Split(' ');

    foreach (string letra in letras)
    {
        if (morse.ContainsKey(letra))
            resultado.Append(morse[letra]);
        else if (letra == "/")
            resultado.Append(" ");
    }

    MessageBox.Show(resultado.ToString(), "Texto Traduzido");
}

private void TextoParaMorse(string texto)
{
    StringBuilder resultado = new StringBuilder();

    foreach (char letra in texto.ToUpper())
    {
        if (letra == ' ')
        {
            resultado.Append("/ ");
            continue;
        }

        foreach (var item in morse)
        {
            if (item.Value == letra.ToString())
            {
                resultado.Append(item.Key + " ");
                break;
            }
        }
    }

    MessageBox.Show(resultado.ToString(), "Código Morse");
}

private void btnApagar_Click(object sender, EventArgs e)
{
    txtEntrada.Clear();
    txtEntrada.Focus();
}
}
}
