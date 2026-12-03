using System.ComponentModel.Design;
using System.Runtime.InteropServices;

namespace WindchillCalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variabler för mitt program
            double temperature = 0;
            double windSpeed = 0;
            double wct = 0;

            //Sålänge keepRunning är true så kommer while loopen fortsätta att köras
            bool keepRunning = true;
            while (keepRunning)
            {
                //Skriver ut menyn
                Console.WriteLine("===Wind Chill-Kalkylator===");
                Console.WriteLine(" 1. Beräkna wind chill-faktor");
                Console.WriteLine(" 2. Avsluta");
                Console.Write("Välj ett alternativ: ");
                //Skapar en variabel för input från användaren
                int userInput = 0;
                //Läser in användarens input och omvandlar den till en int, om inmatningen är ogiltig 
                if (!int.TryParse(Console.ReadLine(), out userInput))
                {
                    Console.WriteLine("Ogiltig input. Försök igen. \n");
                    break;
                }

                //Switch sats för menyvalet, väljer användaren 1 så körs case 1, 2 så körs case 2, något annat så anges svaret som ogiltigt och den startar om från while loopen
                switch (userInput)
                {
                    //Koden körs om användaren väljer 1. 
                    case 1:
                        //Ber användaren ange temperatur, tar emot input och försöker konvertera till double. Om det inte går så skrivs ett felmeddelande ut och while loopen startar om.
                        Console.Write("Ange temperatur i Celsius: ");
                        if(!double.TryParse(Console.ReadLine(), out temperature))
                        {
                            Console.WriteLine("Ogiltig temperatur. Försök igen.\n");
                            break;
                        }

                        //Ber användaren ange vindhastighet, tar emot input och försöker konvertera till double. Om det inte går så skrivs ett felmeddelande ut och while loopen startar om.
                        Console.Write("Ange vindhastighet i km/h eller m/s: ");
                        if(!double.TryParse(Console.ReadLine(), out windSpeed))
                        {
                            Console.WriteLine("Ogiltig vindhastighet. Försök igen.\n");
                            break;
                        }

                        //Skriver ut en fråga till användaren om m/s eller km/h är angivet.
                        Console.Write("Skriv 1 om du valde m/s, skriv 2 om du valde km/h: ");
                        //Läser in användarens input och omvandlar den till en int
                        int unitChoice = 0;
                        int.TryParse(Console.ReadLine(), out unitChoice);
                        //En if sats som kollar om användaren valde m/s eller km/h, därefter beräknas WCT värdet.
                        if (unitChoice == 1)
                        {
                            windSpeed = windSpeed * 3.6; // konverterar m/s to km/h genom att gångra windspeed med 3,6
                        }
                        else if (unitChoice != 2)
                        {
                            Console.WriteLine("Ogiltigt val. Försök igen.\n");
                            break;
                        }
                        /*Debugger
                         * Jag gjorde en breakpoint där WCT räknas ut med formeln. Där valde jag -12 Celsius och vindhastighet 14 i m/s. Jag såg att detta räknades om till 50.4km/h
                         * innan formeln för WCT påbörjats. Jag ser även att värderna för userInput, unitChoice har sparats samt att keepRunning är true. 
                         * Detta hjälpte mig se hur alla värden sparas och ändras.
                         */
                        //Beräknar WCT värdet
                        wct = 13.12 + (0.6215 * temperature) - (11.37 * Math.Pow(windSpeed, 0.16)) + (0.3965 * temperature * Math.Pow(windSpeed, 0.16));
                        //Skriver ut WCT värdet med en decimal
                        Console.WriteLine($"\nWind chill-faktorn är: {wct.ToString("F1")} Celsius");


                        //Koden nedan kollar värdet på wct och skriver ut ett meddelande till användaren.
                        if (wct > -25)
                        {
                            Console.WriteLine("Kallt");
                        }
                        else if(wct > -35)
                        {
                            Console.WriteLine("Mycket kallt");
                        }
                        else if(wct >= -60)
                        {
                            Console.WriteLine("Risk för frostskada");
                        }
                        else
                        {
                            Console.WriteLine("Stor risk för frostskada");
                        }
                        break;


                    //Koden körs om användaren väljer 2 i menyvalet. Programmet avslutas och keepRunning sätts till false vilket gör att while loopen inte körs igen.
                    case 2:
                        Console.WriteLine("Tack för att du använde mitt program. Hejdå!");
                        keepRunning = false;
                        break;
                    //Koden körs om användaren väljer något annat än 1 eller 2 i menyvalet. Koden körs och while loopen startar om igen.
                    default:
                        Console.WriteLine("Ogiltigt alternativ. Försök igen. Skriv 1 eller 2.");
                        break;

                }
              
            
            }
        }
    }
}
