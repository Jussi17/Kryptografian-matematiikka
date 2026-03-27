using System;
/*
M02

Vastaanotit viestin "MUUN JCMNYYH NUMNU NYBNUPUMNU". Tulosta purettu viesti
kaikilla mahdollisilla avaimilla, yksi viesti rivillään. Purettujen viestien
joukosta pitäisi löytyä yksi suomenkielinen lause.
Ohjelma ei saa tulostaa mitään muuta. Mikäli käytät tehtävän (M1)
funktioita, kopioi ne tähän tiedostoon. Älä koeta käyttää (M1):n ratkaisua modulina.

1) Salaamaton viesti sisältää kirjaimia a-z tai A-Z sekä välilyöntejä
   ja muita erikoismerkkejä
2) Kaikki kirjaimet muutetaan isoiksi kirjaimiksi ennen salausta
3) Välilyönnit ja erikoismerkit jätetään sellaisenaan salattuun viestiin
4) Oikealla avaimella purettu viesti on identtinen alkuperäisen
   salaamattoman viestin kanssa, lukuun ottamatta sitä, että kaikki
   kirjaimet ovat muuttuneet isoiksi.
*/

namespace Lukuteoria
{
   class MyProgram
   {
      //Write helper functions here
      const int N_ALPHABETS = 26;
      public static string D(int K, string C)
      {
         string M = "";

         foreach (char c in C)
         {
            if (c >= 'A' && c <= 'Z')
            {
               M += (char)('A' + (c - 'A' - K + N_ALPHABETS) % N_ALPHABETS);
            }
            else
            {
               M += c;
            }
         }
         return M;
      }

      static void Main()
      {
         string C = "MUUN JCMNYYH NUMNU NYBNUPUMNU";

         for (int K = 0; K < N_ALPHABETS; K++)
         {
            string M = D(K, C);
            Console.WriteLine(M);
         }

      }
   }
}
