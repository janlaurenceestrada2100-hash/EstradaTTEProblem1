using System.Collections;

namespace estradatteproblem1
{
    class Program
    {
        public static void Main(string[] args)
        {
            try
            {
                var participantID = new HashSet<string>();
                var participantNAME = new Hashtable();
                var participantSCORE = new Dictionary<string, int>();

                string choice = "m";
                while (choice != "5")
                {
                    Console.WriteLine("===========================================");
                    Console.WriteLine("  TOURNAMENT RANKING MANAGEMENT SYSTEM ");
                    Console.WriteLine("===========================================");
                    Console.WriteLine("\n[1] REGISTER PARTICIPANT");
                    Console.WriteLine("[2] SEARCH PARTICIPANT");
                    Console.WriteLine("[3] DISPLAY ALL PARTICIPANTS");
                    Console.WriteLine("[4] DISPLAY TOP SCORER");
                    Console.WriteLine("[5] EXIT");

                    Console.Write("\nEnter choice: ");

                    choice = Console.ReadLine();
                    switch (choice)
                    {
                        case "1":
                            Console.Write("\nEnter Participant ID: ");
                            string ID = Console.ReadLine();
                            if (participantID.Contains(ID) == false)
                            {
                                participantID.Add(ID);

                                Console.Write("Enter Participant Name: ");
                                string NAME = Console.ReadLine();
                                participantNAME.Add(ID, NAME);

                                Console.Write("Enter Participant Score: ");
                                int SCORE = Convert.ToInt32(Console.ReadLine());
                                if (SCORE >= 0)
                                {
                                    participantSCORE.Add(ID, SCORE);
                                    Console.Write("\nSuccessfully Registered Participant! ");
                                    Console.WriteLine(" ");

                                }
                                else
                                {
                                    Console.WriteLine("INVALID SCORE. TRY AGAIN");
                                    participantID.Remove(ID);
                                    participantNAME.Remove(ID);
                                }
                            }
                            else { Console.WriteLine("ID ALREADY EXISTS.. TRY AGAIN\n"); }
                            Console.WriteLine("\n ");
                            
                            break;

                        case "2":
                            Console.Write("\nEnter Participant ID: ");
                            ID = Console.ReadLine();

                            if (participantID.Contains(ID)==true)
                            {
                                Console.WriteLine("\nPARTICIPANT FOUND! ");
                                Console.WriteLine($"ID: {ID}");
                                Console.WriteLine($"Name: {participantNAME[ID]} ");
                                Console.WriteLine($"Score: {participantSCORE[ID]}");
                                Console.WriteLine(" ");

                            }
                            else { Console.WriteLine("Participant ID NOT Found\n"); }
                            break;
                        case "3":
                            if (participantID.Count == 0) { Console.WriteLine("There are no participants..."); }
                            else
                            {
                                Console.WriteLine("\nREGSTERED PARTICIPANTS: ");
                                Console.WriteLine($"ID\t\tNAME\t\tSCORE");

                                foreach (var idkey in participantID)
                                {
                                    Console.WriteLine($"{idkey}\t\t{participantNAME[idkey]}\t\t{participantSCORE[idkey]}");
                                }
                                Console.WriteLine($"\nTotal Participants: {participantID.Count}");

                            }
                            break;
                        case "4":
                            if (participantID.Count == 0) { Console.WriteLine("There are no participants..."); }
                            else
                            {
                                int highscore = 0;
                                foreach (var idkey in participantID)
                                {
                                    if (participantSCORE[idkey] > highscore)
                                    {
                                        highscore = participantSCORE[idkey];
                                    }
                                }
                                Console.WriteLine($"===== TOURNAMENT TOP SCORER =====");
                                Console.WriteLine("");
                                Console.WriteLine($"ID\t\tNAME\t\tSCORE");

                                foreach (var idkey in participantID)
                                {
                                    if (participantSCORE[idkey] == highscore)
                                    {
                                        Console.WriteLine($"{idkey}\t\t{participantNAME[idkey]}\t\t{participantSCORE[idkey]}");
                                    }
                                }
                            }
                            break;
                        case "5":
                            Console.WriteLine($"Left the program");

                            break;
                    }

                }

            }



            catch (Exception e)
            {
                Console.WriteLine("Error Encountered " + e.ToString());
            }
            finally
            {
                Console.ReadKey();
            }
        }
    }
}