
using System.Data;

// lista som innehåller namn på 5 spel
List<string> spel = new List<string> {"minecraft", "fifa", "fortnite", "Gta", "apex legends"};

//tom lista som innehåller betyg
List<int> betyg = new List<int>();

// Loopen som frågar användaren om betyget
for (int i = 0; i < spel.Count; i++)
{
    int poäng;
    while (true)
    {
        
      Console.WriteLine($"vilket betyg ger du {spel[i]} (1-10):");
      string poängtext = Console.ReadLine();
      bool succes = int.TryParse(poängtext, out poäng);


    //If sats som bestämmer vad som får skrivas och vad som inte får skrivas
      if(poäng <= 0 || poäng > 10)
         {
            Console.WriteLine("Not a valid value");
         }
        else
        {
            break;
        }   
    }
    betyg.Add(poäng);
}
// Detta skriver ut spelen och deras betyg
Console.WriteLine("\n spelbetyg:");
int summa = 0;
for (int i = 0; i < spel.Count; i++)
{
    Console.WriteLine($"{spel[i]} : {betyg [i]}");
    summa +=  betyg[i];
}

//Detta skriver ut medelvärdet
double medelvärde = (double)summa / betyg.Count;
Console.WriteLine($"\nmedelvärde: {medelvärde}");
Console.ReadKey();

    


    
