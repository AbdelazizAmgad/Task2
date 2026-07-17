using System.Collections.Generic;
using System.Globalization;


namespace Task2
{ 
    internal class Program
    {
        static List<int> nums = new List<int>();// Declared at class level so the list persists if process() is called again.
        static void Main(string[] args)
        {
            

            
            process();
            

        }


        static void process()
        {
            char choice;
            
            do
            {
                Console.WriteLine();
                Console.WriteLine("P - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean of the numbers");
                Console.WriteLine("S - Display the smallest number");
                Console.WriteLine("L - Display the largest number");
                Console.WriteLine("F - search");
                Console.WriteLine("C - clear");
                Console.WriteLine("R - Remove a number");
                Console.WriteLine("Q - Quit");
                Console.Write("Enter your choice: ");
                choice = Convert.ToChar(Console.ReadLine());



                if (choice == 'P' || choice == 'p')// Print the list
                {
                    if (nums.Count == 0)
                    {
                        Console.WriteLine("[] - the list is empty");
                    }
                    else
                    {
                        Console.Write("[ ");
                        for (int i = 0; i < nums.Count; i++)
                        {
                            Console.Write(nums[i]);
                            if (i < nums.Count - 1)
                            {
                                Console.Write(", ");
                            }
                        }
                        Console.WriteLine("]");
                    }
                }
                else if (choice == 'A' || choice == 'a')// Add a number to the list && No repeated numbers are allowed in the list (Bouns)
                {
                    Console.Write("Enter an integer to add to the list: ");
                    int numToAdd = Convert.ToInt32(Console.ReadLine());
                    bool validInput = false;
                    for (int i = 0; i < nums.Count; i++)
                    {
                        if (nums[i] == numToAdd)
                        {
                            validInput = true;
                            break;
                        }
                    }
                    if (validInput)
                    {
                        Console.WriteLine($"{numToAdd} is already in the list");
                    }
                    else
                    {


                        nums.Add(numToAdd);
                        Console.WriteLine($"{numToAdd} added");
                    }
                }
                else if (choice == 'M' || choice == 'm')// Calculate the mean of the numbers
                {
                    if (nums.Count == 0)
                    {
                        Console.WriteLine("Unable to calculate the mean - no data");
                    }
                    else
                    {
                        int sum = 0;

                        for (int i = 0; i < nums.Count; i++)
                        {
                            sum += nums[i];
                        }
                        double mean = (double)sum / nums.Count;
                        Console.WriteLine("The mean is: " + mean);

                    }
                }
                else if (choice == 'S' || choice == 's')// Find the smallest number in the list
                {
                    if (nums.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                    else
                    {
                        int smallest = nums[0];

                        for (int i = 1; i < nums.Count; i++)
                        {
                            if (nums[i] < smallest)
                                smallest = nums[i];
                        }
                        Console.WriteLine($"The smallest number is: {smallest}");
                    }
                }
                else if (choice == 'L' || choice == 'l')// Find the largest number in the list
                {
                    if (nums.Count == 0)
                    {
                        Console.WriteLine("TUnable to determine the largest number - list is empty");
                    }
                    else
                    {
                        int largest = nums[0];
                        for (int i = 1; i < nums.Count; i++)
                        {
                            if (nums[i] > largest)
                                largest = nums[i];

                        }
                        Console.WriteLine("The largest number is: " + largest);
                    }
                }
                else if (choice == 'Q' || choice == 'q')// Quit the program
                {
                    Console.WriteLine("Goodbye");
                }
                else if (choice == 'C' || choice == 'c') // Clear the list(Additional)
                {
                    nums.Clear();
                    Console.WriteLine("List cleared");
                }
                else if (choice == 'F' || choice == 'f')// Find a  number in the list(Additional)
                {

                    Console.Write("Enter a number to search for: ");
                    int numToSearch = Convert.ToInt32(Console.ReadLine());
                    
                    int index = -1;
                    for (int i = 0; i < nums.Count; i++)
                    {
                        if (nums[i] == numToSearch)
                        {
                            
                            index = i;

                            break;
                        }
                    }
                    if (index != -1)
                    {
                        Console.WriteLine($"{numToSearch} is in the list at index {index}");
                    }
                    else
                    {
                        Console.WriteLine($"{numToSearch} is not in the list");
                    }
                }
                else if (choice == 'R' || choice == 'r')// Remove a number from the list(Bouns)
                {
                    Console.Write("Enter the number to remove: ");
                    int numToRemove = Convert.ToInt32(Console.ReadLine());

                    if (nums.Remove(numToRemove))
                    {
                        Console.WriteLine($"{numToRemove} removed");
                    }
                    else
                    {
                        Console.WriteLine($"{numToRemove} is not in the list");
                    }
                }
                else
                {
                    Console.WriteLine("Unkown selection, please Try again");

                }
            } while (choice != 'Q' && choice != 'q');
        }

        
        
            
            
    }

    

}