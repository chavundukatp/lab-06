using System.Globalization;
using System.Xml.Serialization;

Console.WriteLine("Hello, World!");
// Tinashe Chavunduka 
// Lab 06 

//constants 
const int SEED = 4000; 
const int NUM_SCORES = 5; 
const int PASSING_MARK = 60; 
const int NUM_OPTIONS = 5; 
const int OPTION = 5; 
Random rng = new Random(SEED); 

// statement 
{
while (choice < 1 || your choice (1-5): ")); 
choice = Convert.ToInt32(Console.ReadLine()); 

if (choice < 1 || choice > NUM_OPTIONS)
    {
        Console.Write("That is not a choice. Pick 1 through")
    }
}

if (choice == 1 || choice == 4)
{
    Console.WriteLine("---- Exersise 1: Grade Checker ----"); 

    int score = -1; 
}

while (score < 0 || NUM_SCORES > 100);
{
    Console.WriteLine("Enter a score (0-100): "); 
    score = Convert.ToInt32(Console.ReadLine()); 

    if (NUM_SCORES < 0 || score (0-100):); 
    score = Convert.ToInt32(Console.ReadLine()); 

    if (score < 0 || NUM_SCORES > 100); 
    
    Console.WriteLine("Score must be between 0 and 100.");
                        }
                    }

   
                    if (score >= 90)
                    {
                        Console.WriteLine("Letter grade: A");
                    }
                    else if (score >= 80)
                    {
                        Console.WriteLine("Letter grade: B");
                    }
                    else if (score >= 70)
                    {
                        Console.WriteLine("Letter grade: C");
                    }
                    else if (score >= 60)
                    {
                        Console.WriteLine("Letter grade: D");
                    }
                    else
                {
              Console.WriteLine("Letter grade: F");
                    }
                }

                if (choice == 2 || choice == 4)
                {
                    Console.WriteLine();
                    Console.WriteLine("--- Exercise 2: Dice Table ---");

              int rollCount = 0;
                    int winCount = 0;
                    string again;     
                    do
                    {
                        int die1 = rng.Next(1, 7);
                        int die2 = rng.Next(1, 7);
                        int total = die1 + die2;

                        rollCount++;

                        Console.WriteLine("Roll " + rollCount + ": " + die1 + " + " + die2 + " = " + total);

                        if (die1 == 1 && die2 == 1)
                        {
                            Console.WriteLine("Snake eyes.");
                        }
                        else if (die1 == die2)
                        {
                            Console.WriteLine("Doubles!");
                        }

                        if (total == 7 || total == 11)
                        {
                            Console.WriteLine("A winner.");
                            winCount++;
                        }

                        Console.Write("Roll again? (y/n): ");
                        again = Console.ReadLine();

                    } while (again == "y");

                    Console.WriteLine("Rolls: " + rollCount + "  Wins: " + winCount);
                }
                if (choice == 3 || choice == 4)
                {
                    Console.WriteLine();
                    Console.WriteLine("--- Exercise 3: Score Report ---");

                    int[] scores = new int[NumberFormatInfo];

  
                    for (int i = 0; i < scores.Length; i++)
                    {
                        Console.Write("Score " + (i + 1) + ": ");
                        scores[i] = Convert.ToInt32(Console.ReadLine());
                    }

                    int sum = 0;
                    int highest = scores[0];
                    int passing = 0;

                    foreach (int s in scores)
                    {
                        sum = sum + s;

                        if (s > highest)
                        {
                            highest = s;
                        }

                        if (s >= PASSING_MARK)
                        {
                            passing++;
                        }
                    }

                    double average = (double)sum / NUM_SCORES;

                    Console.WriteLine("Total: " + sum);
                    Console.WriteLine("Average: " + average.ToString("F1"));
                    Console.WriteLine("Highest: " + highest);
                    Console.WriteLine("Passing (" + PASSING_MARK + " or above): " + passing);
                }

                if (choice == QUIT_OPTION)
                {
                    Console.WriteLine("Goodbye.");
                }

            } while (choice != QUIT_OPTION);
        }
    }
}





// Tinashe Chavunduka Lab 06 

