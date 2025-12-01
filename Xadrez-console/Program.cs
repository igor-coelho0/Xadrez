using System;
using tabuleiro;
using xadrez;
using Xadrez_console;

namespace xadrez_console
{
    class Programa
    {
        static void Main(string[] args)
        {

            PosicaoXadrez pos = new PosicaoXadrez('a', 1);

            Console.WriteLine(pos);
            Console.WriteLine(pos.toPosicao());

            Console.ReadLine();
        }
    }
}