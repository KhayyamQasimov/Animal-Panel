using System;

namespace Lesson9_10
{
    internal class Program
    {
        public class Animal
        {
            public string Nickname { get; set; }
            public int Age { get; set; }
            public bool IsMale { get; set; }
            public int Energy { get; set; }
            public double Price { get; set; }
            public double Weight { get; set; }

            //public int MealQuantity { get; set; }

            const double WeightPerServe = 0.3;

            public Animal(string nickname, int age, bool isMale, int energy, double price, double weight)
            {
                Nickname = nickname;
                Age = age;
                IsMale = isMale;
                Energy = 100;
                Price = price;
                Weight = weight;
            }

            public void Feed(double mealQuantity)
            {
                double oldWeight = Weight;
                Weight += mealQuantity * WeightPerServe;
                Price = Price * (Weight / oldWeight);
                Console.WriteLine("Heyvana yemek verildi!");
            }

            public void Play()
            {
                if (Energy < 25)
                {
                    Console.WriteLine("Heyvan cox yorulub oynaya bilmeyecek");
                }
                else
                {
                    Console.WriteLine("Heyvan ile oyun oynandi");
                    Energy -= 25;
                }
            }

            public void Sleep()
            {
                if (Energy == 100)
                {
                    Console.WriteLine("heyvan yata bilmir");
                }
                else
                {
                    Console.WriteLine("Heyvan yatdi");
                    Energy += 50;
                }
            }

            public void Print()
            {
                Console.WriteLine($"adi: {Nickname}");
                Console.WriteLine($"yasi: {Age}");
                if (IsMale)
                {
                    Console.WriteLine("cinsi: kisi");
                }
                else
                {
                    Console.WriteLine("cinsi: qadin");
                }
                Console.WriteLine($"enerjisi: {Energy}");
                Console.WriteLine($"qiymeti: {Price:F2} AZN");
                Console.WriteLine($"cekisi: {Weight} kq");
            }
        }

        static void Main(string[] args)
        {
            Console.CursorVisible = false;

            string[] animalMenu = { "It", "Pisik", "Baliq", "Qus" };
            int menuIndex = 0;
            bool isSelected = false;

            while (!isSelected)
            {
                Console.Clear();
                Console.WriteLine("===HEYVAN NOVUNU SECIN ===\n");

                for (int i = 0; i < animalMenu.Length; i++)
                {
                    if (i == menuIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkBlue;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($" > [ {animalMenu[i]} ] < ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"     {animalMenu[i]} ");
                    }
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        menuIndex--;
                        if (menuIndex < 0) menuIndex = animalMenu.Length - 1;
                        break;
                    case ConsoleKey.DownArrow:
                        menuIndex++;
                        if (menuIndex >= animalMenu.Length) menuIndex = 0;
                        break;
                    case ConsoleKey.Enter:
                        isSelected = true;
                        break;
                }
            }
            Console.CursorVisible = true;
            Console.Clear();
            Console.WriteLine($"=== {animalMenu[menuIndex].ToUpper()} UCUN MELUMATLARI DAXIL EDIN ===\n");

            Console.Write("Heyvanin adini daxil edin: ");
            string name = Console.ReadLine();

            Console.Write("Heyvanin yasini daxil edin: ");
            int age = int.Parse(Console.ReadLine());

            Console.Write("Heyvanin cekisini daxil edin (kq): ");
            double weight = double.Parse(Console.ReadLine());

            Console.Write("Cinsi kisidirmi? (beli/xeyr): ");
            string genderInput = Console.ReadLine().Trim().ToLower();
            bool gender = (genderInput == "beli" || genderInput == "yes" || genderInput == "true");

            double basePrice = 0;
            double peakAge = 0;
            double ageSensitivity = 0;

            switch (menuIndex)
            {
                case 0: 
                    basePrice = 80; peakAge = 3; ageSensitivity = 25;
                    basePrice += weight * 1.5;
                    break;
                case 1:
                    basePrice = 90; peakAge = 2; ageSensitivity = 15;
                    basePrice += weight * 1.2;
                    break;
                case 2:
                    basePrice = 30; peakAge = 1; ageSensitivity = 5;
                    basePrice += weight * 7.5;
                    break;
                case 3: 
                    basePrice = 50; peakAge = 1; ageSensitivity = 7;
                    basePrice += weight * 6.5;
                    break;
            }

            double calculatedPrice = basePrice - (Math.Pow(age - peakAge, 2) * ageSensitivity);

            if (calculatedPrice < basePrice * 0.2)
            {
                calculatedPrice = basePrice * 0.2;
            }

            Console.CursorVisible = false;
            Animal a1 = new Animal(name, age, gender, 100, calculatedPrice, weight);

            string[] mainMenu = { "Yemek ver :", "Oyna :", "Yatir :", "Melumatlari goster :", "Cixis" };
            int actionIndex = 0;
            bool keepRunning = true;

            while (keepRunning)
            {
                Console.Clear();
                Console.WriteLine($"=== ANIMAL: ({a1.Nickname.ToUpper()}) ===\n");

                for (int i = 0; i < mainMenu.Length; i++)
                {
                    if (i == actionIndex)
                    {
                        Console.BackgroundColor = ConsoleColor.DarkGreen;
                        Console.ForegroundColor = ConsoleColor.White;
                        Console.WriteLine($" > [ {mainMenu[i]} ] < ");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"     {mainMenu[i]} ");
                    }
                }

                ConsoleKeyInfo pressedKey = Console.ReadKey(true);

                switch (pressedKey.Key)
                {
                    case ConsoleKey.UpArrow:
                        actionIndex--;
                        if (actionIndex < 0) actionIndex = mainMenu.Length - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        actionIndex++;
                        if (actionIndex >= mainMenu.Length) actionIndex = 0;
                        break;

                    case ConsoleKey.Enter:
                        Console.Clear();

                        if (actionIndex == 0)
                        {
                            a1.Feed(3);
                        }
                        else if (actionIndex == 1)
                        {
                            a1.Play();
                        }
                        else if (actionIndex == 2)
                        {
                            a1.Sleep();
                        }
                        else if (actionIndex == 3)
                        {
                            a1.Print();
                        }
                        else if (actionIndex == 4)
                        {
                            keepRunning = false;
                            Console.WriteLine("Proqram bitdi.");
                            break;
                        }
                        Console.WriteLine("\nMenyuya qayitmaq ucun her hansi bir duymeye basin...");
                        Console.ReadKey(true);
                        break;
                }
            }
            Console.CursorVisible = true;
        }
    }
}