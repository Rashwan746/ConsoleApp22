namespace ConsoleApp22
{
    internal class Program
    {
        
            static void Main()
            {
                List<int> numbers = new List<int>();
                bool quit = false;

                while (!quit)
                {
                    Console.WriteLine("\nMenu:");
                    Console.WriteLine("P - Print numbers");
                    Console.WriteLine("A - Add a number");
                    Console.WriteLine("M - Display mean of the numbers");
                    Console.WriteLine("S - Display the smallest number");
                    Console.WriteLine("L - Display the largest number");
                    Console.WriteLine("F - Find a number in the list");
                    Console.WriteLine("C - Clear the list");
                    Console.WriteLine("O - Sort ascending");
                    Console.WriteLine("D - Sort descending");
                    Console.WriteLine("R - Reverse the list");
                    Console.WriteLine("Q - Quit");
                    Console.Write("Enter your choice: ");

                    string choice = Console.ReadLine();
                    if (choice == null) choice = "";
                    choice = choice.ToLower();

                    if (choice == "p")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("[] - the list is empty");
                        }
                        else
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                Console.Write(numbers[i] + " ");
                            }
                            Console.WriteLine("]");
                        }
                    }
                    else if (choice == "a")
                    {
                        Console.Write("Enter an integer to add: ");
                        string input = Console.ReadLine();
                        int num;
                        if (int.TryParse(input, out num))
                        {
                            bool exists = false;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                if (numbers[i] == num)
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (exists)
                            {
                                Console.WriteLine(num + " is already in the list - duplicates not allowed");
                            }
                            else
                            {
                                numbers.Add(num);
                                Console.WriteLine(num + " added");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input - please enter an integer");
                        }
                    }
                    else if (choice == "m")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to calculate the mean - no data");
                        }
                        else
                        {
                            int sum = 0;
                            for (int i = 0; i < numbers.Count; i++)
                            {
                                sum += numbers[i];
                            }
                            double mean = (double)sum / numbers.Count;
                            Console.WriteLine("The mean is " + mean);
                        }
                    }
                    else if (choice == "s")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the smallest number - list is empty");
                        }
                        else
                        {
                            int smallest = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] < smallest)
                                {
                                    smallest = numbers[i];
                                }
                            }
                            Console.WriteLine("The smallest number is " + smallest);
                        }
                    }
                    else if (choice == "l")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("Unable to determine the largest number - list is empty");
                        }
                        else
                        {
                            int largest = numbers[0];
                            for (int i = 1; i < numbers.Count; i++)
                            {
                                if (numbers[i] > largest)
                                {
                                    largest = numbers[i];
                                }
                            }
                            Console.WriteLine("The largest number is " + largest);
                        }
                    }
                    else if (choice == "f")
                    {
                        if (numbers.Count == 0)
                        {
                            Console.WriteLine("The list is empty - nothing to search");
                        }
                        else
                        {
                            Console.Write("Enter number to search: ");
                            string input = Console.ReadLine();
                            int num;
                            if (int.TryParse(input, out num))
                            {
                                int index = -1;
                                for (int i = 0; i < numbers.Count; i++)
                                {
                                    if (numbers[i] == num)
                                    {
                                        index = i;
                                        break;
                                    }
                                }

                                if (index != -1)
                                {
                                    Console.WriteLine(num + " found at index " + index);
                                }
                                else
                                {
                                    Console.WriteLine(num + " not found");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid input - please enter an integer");
                            }
                        }
                    }
                    else if (choice == "c")
                    {
                        numbers.Clear();
                        Console.WriteLine("List cleared");
                    }
                    else if (choice == "o")
                    {
                        // sort ascending manually
                        for (int i = 0; i < numbers.Count - 1; i++)
                        {
                            for (int j = i + 1; j < numbers.Count; j++)
                            {
                                if (numbers[i] > numbers[j])
                                {
                                    int temp = numbers[i];
                                    numbers[i] = numbers[j];
                                    numbers[j] = temp;
                                }
                            }
                        }
                        Console.WriteLine("List sorted ascending");
                    }
                    else if (choice == "d")
                    {
                        // sort descending manually
                        for (int i = 0; i < numbers.Count - 1; i++)
                        {
                            for (int j = i + 1; j < numbers.Count; j++)
                            {
                                if (numbers[i] < numbers[j])
                                {
                                    int temp = numbers[i];
                                    numbers[i] = numbers[j];
                                    numbers[j] = temp;
                                }
                            }
                        }
                        Console.WriteLine("List sorted descending");
                    }
                    else if (choice == "r")
                    {
                        // reverse manually
                        for (int i = 0; i < numbers.Count / 2; i++)
                        {
                            int temp = numbers[i];
                            numbers[i] = numbers[numbers.Count - 1 - i];
                            numbers[numbers.Count - 1 - i] = temp;
                        }
                        Console.WriteLine("List reversed");
                    }
                    else if (choice == "q")
                    {
                        Console.WriteLine("Goodbye");
                        quit = true;
                    }
                    else
                    {
                        Console.WriteLine("Unknown selection, please try again");
                    }
                }
            }
        }

    }

