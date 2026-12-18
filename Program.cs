using System;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Linq;
using System.Diagnostics.CodeAnalysis;
class Monster_Inspector
{

    static string name = "";
    static int age = 0;
    static int health = 0;
    static int strength = 0;
    static int dexterity = 0;
    static int intelligence = 0;
    static int wisdom = 0;


    [STAThread] // Damit Windows Forms funktioniert


    //Main Menu
    static void Main()


    { 
            Console.Clear();
            Console.CursorVisible = false;

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("========================================");
            Console.WriteLine("           MONSTER INSPECTOR");
            Console.WriteLine("========================================");

            Console.ResetColor();

            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("              MAIN MENU");
            Console.ResetColor();

            Console.WriteLine();

            Console.WriteLine("[1] Inspect Creeper");
            Console.WriteLine("[2] Inspect Bobby");
            Console.WriteLine("[3] Create Monster");

            Console.WriteLine();

            Console.WriteLine("[SPACE] Import Monster");
            Console.WriteLine("[L] View Monster Collection");
            Console.WriteLine("[F] Monster Battle");
            Console.WriteLine("[T] Enter Dungeon");

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("Choose an option...");

            ConsoleKeyInfo input = Console.ReadKey(true);

            Console.CursorVisible = true;

            switch (input.Key)
            {
                case ConsoleKey.D1:
                    LoadMonster("..\\..\\..\\Creeper-Stats.txt");
                    break;

                case ConsoleKey.D2:
                    LoadMonster("..\\..\\..\\Bobby-Stats.txt");
                    break;

                case ConsoleKey.D3:
                    CreateMonster();
                    break;

                case ConsoleKey.Spacebar:
                    using (OpenFileDialog dialog = new OpenFileDialog())
                    {
                        if (dialog.ShowDialog() == DialogResult.OK)
                            LoadMonster(dialog.FileName);
                    }
                    break;

                case ConsoleKey.L:
                    MonsterList();
                    break;

                case ConsoleKey.F:
                    Console.Clear();
                    MonsterBattle();
                    break;

                case ConsoleKey.T:
                    Console.Clear();
                    DungeonSelect();
                    break;

                case ConsoleKey.M:
                    Console.Clear();
                    DungeonSkeleton();
                    break;

                case ConsoleKey.N:
                    Console.Clear();
                    DungeonZombie();
                    break;

                default:
                    Console.WriteLine("Invalid input!");
                    Console.ReadKey();
                    Main();
                    break;
            
            }


    }


    //Allows to create own monsters and save them as an .txt file
    static void CreateMonster()
    {
        Console.Clear();
        Console.WriteLine("---Create your Monster---");
        Console.WriteLine("");

        name = ReadString("Name: ");
        age = ReadInt("Age: ");
        health = ReadInt("Health: ");
        strength = ReadInt("Strength: ");
        dexterity = ReadInt("Dexterity: ");
        intelligence = ReadInt("Intelligence: ");
        wisdom = ReadInt("Wisdom: ");

        Console.WriteLine("");
        Console.WriteLine("-Preview-");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
        Console.WriteLine($"Strength: {strength}");
        Console.WriteLine($"Dexterity: {dexterity}");
        Console.WriteLine($"Intelligence: {intelligence}");
        Console.WriteLine($"Wisdom: {wisdom}");

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Saved in Libary");
        Console.ResetColor();


        using (SaveFileDialog saveFileDialog = new SaveFileDialog())
        {
            saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            saveFileDialog.Title = "Save Monster";
            saveFileDialog.FileName = name + "-Stats.txt";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string[] lines =
                    {
                    "name=" + name,
                    "age=" + age,
                    "health=" + health,
                    "strength=" + strength,
                    "dexterity=" + dexterity,
                    "intelligence=" + intelligence,
                    "wisdom=" + wisdom
                    };

                try
                {
                    File.WriteAllLines(saveFileDialog.FileName, lines);
                    AddToMonsterList(saveFileDialog.FileName);
                }
                catch (Exception ex) { }



            }

        }
        Console.ReadKey();
        Console.Clear();
        Main();
        return;



    }


    //Allows to import existing .txt monster files and use them in this program
    static void LoadMonster(string filePath)
    {
        try
        {


            Console.Clear();


            Console.WriteLine("His stats are: ");
            Console.WriteLine();

            string[] monsterStats = File.ReadAllLines(filePath);



            foreach (string line in monsterStats)
            {
                if (line.Contains("="))
                {
                    string[] monsterText = line.Split('=');

                    string desc = monsterText[0].Trim();
                    string value = monsterText[1].Trim();

                    switch (desc)
                    {
                        case "name":
                            name = value;
                            break;
                        case "age":
                            age = int.Parse(value);
                            break;
                        case "health":
                            health = int.Parse(value);
                            break;
                        case "strength":
                            strength = int.Parse(value);
                            break;
                        case "dexterity":
                            dexterity = int.Parse(value);
                            break;
                        case "intelligence":
                            intelligence = int.Parse(value);
                            break;
                        case "wisdom":
                            wisdom = int.Parse(value);
                            break;

                    }

                }


            }

            if (name == "" || age == 0 || health == 0 ||
                strength == 0 || dexterity == 0 ||
                intelligence == 0 || wisdom == 0)
            {
                throw new FormatException();
            }

            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Health: " + health);
            Console.WriteLine("Strength: " + strength);
            Console.WriteLine("Dexterity: " + dexterity);
            Console.WriteLine("Intelligence: " + intelligence);
            Console.WriteLine("Wisdom: " + wisdom);

            int powerLevel = health / 2 + strength * 2 + dexterity + intelligence + wisdom / 2;

            Console.ForegroundColor = ConsoleColor.Blue;
            Console.SetCursorPosition(0, 12);
            Console.WriteLine("PowerLevel: " + powerLevel);



            string rarity = "";

            if (powerLevel > 5000)

                rarity = "immortal (Highest rarity)";
            else if (powerLevel > 2500)
                rarity = "godly";
            else if (powerLevel > 1000)
                rarity = "mythical";
            else if (powerLevel > 500)
                rarity = "legendary";
            else if (powerLevel > 250)
                rarity = "epic";
            else if (powerLevel > 100)
                rarity = "rare";
            else if (powerLevel < 100)
                rarity = "common";

            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(0, 13);
            Console.WriteLine("Rarity: " + rarity);
            Console.ResetColor();


            string type = "";

            if (strength > 500)
                type = "Berserk";
            else if (health > 500)
                type = "Tank";
            else if (intelligence > 500)
                type = "Mage";
            else if (dexterity > 500)
                type = "Assasin";
            else if (wisdom > 500)
                type = "Sage";
            else
                type = "Normal";

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(0, 14);
            Console.WriteLine("Type: " + type);
            Console.ResetColor();






            Console.SetCursorPosition(0, 10);
            Console.WriteLine("Exit[1]");

            ConsoleKeyInfo Input = Console.ReadKey();

            if (Input.Key == ConsoleKey.D1)
            {
                Console.Clear();
                Main();
            }
            else
            {
                Console.WriteLine("Invalid Input");
                Console.ReadKey();
                Console.Clear();
                Main();
            }
        }
        catch (Exception error)
        {
            Console.Clear();

            Console.WriteLine(error.Message);
            Console.WriteLine("Please choose another file.");
            Console.ReadKey();

            Main();
        }
    }


    // MonsterList
    static string monsterListPath = "..\\..\\..\\MonsterList.txt";
    static string skeletonPath = "..\\..\\..\\Skeleton-Stats.txt";
    static string zombiePath = "..\\..\\..\\Zombie-Stats.txt";
    static string golemPath = "..\\..\\..\\Golem-Stats.txt";
    static string thiefPath = "..\\..\\..\\Thief-Stats.txt";




    static void AddToMonsterList(string filePath)
    {

        if (!File.Exists(monsterListPath))
            File.Create(monsterListPath).Close();

        string[] existing = File.ReadAllLines(monsterListPath);

        if (!existing.Contains(filePath))
        {
            File.AppendAllText(monsterListPath, filePath + Environment.NewLine);
        }


    }


    //Shows the monsters the user created
    static void MonsterList()
    {
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("--- My Monsters ---");
        Console.ResetColor();
        Console.WriteLine();

        string[] paths = GetMonsterList();

        if (paths.Length == 0)
        {
            Console.WriteLine("(no monsters created yet)");
            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
            Console.Clear();
            Main();
            return;
        }


        for (int i = 0; i < paths.Length; i++)
        {

            Console.WriteLine("[" + (i + 1) + "] " + Path.GetFileName(paths[i]));
        }

        Console.WriteLine();
        Console.WriteLine("Enter number to inspect");

        string input = Console.ReadLine();
        int choice;
        if (!int.TryParse(input, out choice))
        {
            Console.Clear();
            Main();
            return;
        }

        if (choice == 0)
        {
            Console.Clear();
            Main();
            return;
        }

        if (choice >= 1 && choice <= paths.Length)
        {

            string selectedPath = paths[choice - 1];
            LoadMonster(selectedPath);

            Console.Clear();
            Console.WriteLine("His stats are: ");
            Console.WriteLine();


            Console.WriteLine();
            Console.WriteLine("Press any key...");
            Console.ReadKey();
        }
        else
        {
            Console.WriteLine("Invalid number.");
            Console.ReadKey();
        }

        Console.Clear();
        Main();

    }


    //Takes the Monsterlist txt file
    static string[] GetMonsterList()
    {
        if (!File.Exists(monsterListPath))
            return new string[0];

        string[] paths = File.ReadAllLines(monsterListPath);

        string[] existingPaths = paths
            .Where(path => File.Exists(path))
            .ToArray();

        File.WriteAllLines(monsterListPath, existingPaths);

        return existingPaths;
    }


    static string ReadString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine();
            if (int.TryParse(input, out int value) && value > 0)
                return value;



        }
    }
    

    // Battle your created monster with eachother
    static void MonsterBattle()
    {
        string[] paths = GetMonsterList();

        if (paths.Length < 2)
        {
            Console.WriteLine("You need at least 2 Monsters!");
            Console.ReadKey();
            Console.Clear();
            Main();
            return;
        }

        int firstMonster = -1;
        int secondMonster = -1;

        while (true)
        {
            Console.WriteLine("--- Choose your 2 Monsters to Fight ---");
            Console.WriteLine();

            for (int i = 0; i < paths.Length; i++)
            {
                if (i == firstMonster || i == secondMonster)
                    Console.ForegroundColor = ConsoleColor.Green;

                Console.WriteLine($"[{i + 1}] {Path.GetFileName(paths[i])}");
                Console.ResetColor();
            }

            Console.WriteLine();
            Console.WriteLine("Enter to Start Fight");
            Console.WriteLine("ESC to go back");

            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Escape)
            {
                Console.Clear();
                Main();
                return;
            }

            if (key.Key == ConsoleKey.Enter)
            {
                if (firstMonster != -1 && secondMonster != -1)
                    break;
            }

            if (int.TryParse(key.KeyChar.ToString(), out int choice))
            {
                int index = choice - 1;

                if (index >= 0 && index < paths.Length)
                {
                    if (index == firstMonster)
                        firstMonster = -1;

                    else if (index == secondMonster)
                        secondMonster = -1;

                    else if (firstMonster == -1)
                        firstMonster = index;

                    else if (secondMonster == -1)
                        secondMonster = index;
                }
            }

            Console.Clear();
        }

        // FIGHT RESULT

        Console.Clear();

        int power1 = GetPowerLevel(paths[firstMonster]);
        int power2 = GetPowerLevel(paths[secondMonster]);

        Console.WriteLine("---------- FIGHT RESULT ----------");
        Console.WriteLine();

        Console.WriteLine(Path.GetFileName(paths[firstMonster]));
        Console.WriteLine("PowerLevel: " + power1);

        Console.WriteLine();

        Console.WriteLine(Path.GetFileName(paths[secondMonster]));
        Console.WriteLine("PowerLevel: " + power2);

        Console.WriteLine();

        if (power1 > power2)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(Path.GetFileName(paths[firstMonster]) + " WINS!");
        }
        else if (power2 > power1)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(Path.GetFileName(paths[secondMonster]) + " WINS!");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("DRAW!");
        }

        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();

        Console.Clear();
        Main();
    }


    // Calculates the Powerlevel of a monster
    static int GetPowerLevel(string filePath)
    {
        string[] lines = File.ReadAllLines(filePath);

        int health = 0;
        int strength = 0;
        int dexterity = 0;
        int intelligence = 0;
        int wisdom = 0;

        foreach (string line in lines)
        {
            if (!line.Contains("="))
                continue;

            string[] parts = line.Split('=');

            string desc = parts[0].Trim();
            string value = parts[1].Trim();

            switch (desc)
            {
                case "health":
                    health = int.Parse(value);
                    break;

                case "strength":
                    strength = int.Parse(value);
                    break;

                case "dexterity":
                    dexterity = int.Parse(value);
                    break;

                case "intelligence":
                    intelligence = int.Parse(value);
                    break;

                case "wisdom":
                    wisdom = int.Parse(value);
                    break;
            }
        }

        return health / 2 + strength * 2
            + dexterity + intelligence + wisdom / 2;
    }


    // The loading screen in the beginning of the dungeon
    static void LoadingScreen()
    {
        Console.SetCursorPosition(70, 13);   // Position the title text
        Console.WriteLine("Loading Run...");

        Console.SetCursorPosition(50, 15);   // Position the progress bar
        Console.BackgroundColor = ConsoleColor.White;
        Console.ForegroundColor = ConsoleColor.White;

        // A string of 'l' characters is written one-by-one to look like a filling bar
        LoadingAnimation("lllllllllllllllllllllllllllllllllllllllllllllllllll");

        Console.SetCursorPosition(0, 0);
        Console.ResetColor();
        Console.Clear();
    }

    static void LoadingAnimation(string loadingBar)
    {
        foreach (char buchstabe in loadingBar)
        {
            Console.Write(buchstabe);
            Thread.Sleep(25); // and wait 50 ms before each character
        }
    }


    // Before you can play the dungeon you have to select the monster you want to play with
    static void DungeonSelect()
    {
        Console.Clear();
        Console.CursorVisible = false;
        string[] paths = GetMonsterList();

        Console.WriteLine("Choose your Character");
        Console.WriteLine();

        int selectedMonster = -1;

        for (int i = 0; i < paths.Length; i++)
        {
            Console.WriteLine($"[{i + 1}] {Path.GetFileName(paths[i])}");

        }


        while (selectedMonster < 1 || selectedMonster > paths.Length)
        {

            int.TryParse(Console.ReadLine(), out selectedMonster);

        }

        string selectedPath = paths[selectedMonster -1];

            int stats = GetPowerLevel(selectedPath);

            DungeonMenu(selectedPath, stats);
        

    }


    // The Dungeonmenu
    static void DungeonMenu(string monsterPath, int stats)
    {
        Console.Clear();
        Console.CursorVisible = false;
        int gold = 0;  
        int gems = 0;



        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("---DUNGEON---");
        Console.WriteLine();
        Console.WriteLine();
        Console.ResetColor();

        Console.WriteLine("Selected Character: " + Path.GetFileNameWithoutExtension(monsterPath));
        Console.WriteLine("Power Level: " + stats);

        Console.ForegroundColor = ConsoleColor.Green;
      
        Console.SetCursorPosition(0, 25);
        Console.WriteLine("START THE DUNGEON[2]");
        Console.ResetColor();

        
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.SetCursorPosition(80, 8);
            Console.WriteLine("Gold: " + gold);
            Console.SetCursorPosition(90, 8);
            Console.WriteLine("Gems: " + gems);
            Console.ResetColor();
        

        ConsoleKeyInfo Input = Console.ReadKey();

       
        if(Input.Key == ConsoleKey.D2)
        {
            DungeonStart(monsterPath);
        }



    }

    // Fight transition
    static void SpiralTransition()
    {
        Console.CursorVisible = false;
        Console.Clear();

        int width = Console.WindowWidth;
        int height = Console.WindowHeight;

        string[] frames =
        {
        "╱", "─", "╲", "│",
        "╱", "─", "╲", "│",
        "✦", "✧", "✦", "✧"
    };

        for (int i = 0; i < 12; i++)
        {
            Console.Clear();

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    int distance = Math.Abs(x - width / 2)
                                 + Math.Abs(y - height / 2);

                    if ((distance + i * 2) % 8 == 0)
                    {
                        Console.SetCursorPosition(x, y);
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.Write(frames[(x + y + i) % frames.Length]);
                    }
                }
            }

            Thread.Sleep(80);
        }

        Console.ResetColor();
        Console.Clear();
        Console.CursorVisible = true;
    }
   

    // The fight mechanic when you encounter an enemy
    static bool EnemyBattle(string monsterPath, string enemyPath)
    {
        Console.CursorVisible = false;
        int playerHealth = 0;
        int playerStrength = 0;
        int playerDexterity = 0;

        
        string[] playerStats = File.ReadAllLines(monsterPath);

        foreach (string line in playerStats)
        {
            if (!line.Contains("="))
                continue;

            string[] parts = line.Split('=');
            string desc = parts[0].Trim();
            string value = parts[1].Trim();

            switch (desc)
            {
                case "health":
                    playerHealth = int.Parse(value);
                    break;

                case "strength":
                    playerStrength = int.Parse(value);
                    break;

                case "dexterity":
                    playerDexterity = int.Parse(value);
                    break;
            }
        }

        int enemyHealth = 0;
        int enemyStrength = 0;
        int enemyDexterity = 0;

        string enemyName = Path.GetFileNameWithoutExtension(enemyPath);
        string[] enemyStats = File.ReadAllLines(enemyPath);

        foreach (string line in enemyStats)
        {
            if (!line.Contains("="))
                continue;

            string[] parts = line.Split('=');
            string desc = parts[0].Trim();
            string value = parts[1].Trim();

            switch (desc)
            {
                case "health":
                    enemyHealth = int.Parse(value);
                    break;

                case "strength":
                    enemyStrength = int.Parse(value);
                    break;

                case "dexterity":
                    enemyDexterity = int.Parse(value);
                    break;
                case "name":
                    enemyName = value;
                    break;
            }
        }

        Console.WriteLine($"Your monster fights against: {enemyName}");
        Console.Write("You encountered a ");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("FIGHT");
        Console.ResetColor();

        while (enemyHealth > 0 && playerHealth > 0)
        {
            Console.WriteLine("\n\n[1] Attack");
            Console.WriteLine("[2] Run");

            ConsoleKey choice = Console.ReadKey(true).Key;

            if (choice == ConsoleKey.D1)
            {
                enemyHealth -= playerStrength;

                Console.WriteLine($"You attacked {enemyName}!");
                Console.WriteLine($"{enemyName}'s Health: {enemyHealth}");

                Thread.Sleep(1000);

                if (enemyHealth <= 0)
                {
                    Console.WriteLine("\nYou won!");
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey();
                    return true;
                }


                // Check if the player dodges the enemy attack
                int dodgeChance = Math.Min(playerDexterity, 75);
                int dodgeRoll = Random.Shared.Next(1, 101);

                Console.WriteLine($"{enemyName} attacks!");

                if (dodgeRoll <= dodgeChance)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("You dodged the attack!");
                    Console.ResetColor();
                }
                else
                {
                    playerHealth -= enemyStrength;

                    Console.WriteLine($"You got hit!");
                    Console.WriteLine($"Your Health: {playerHealth}");
                }

                if (playerHealth <= 0)
                {
                    Console.WriteLine("\nYou lost!");
                    Console.ReadKey();
                    Console.Clear();
                    Main();
                    return false;
                    
                }
            }
            else if (choice == ConsoleKey.D2)
            {
                int escapeChance = Math.Min(playerDexterity, 75);
                int escapeRoll = Random.Shared.Next(1, 101);

                if (escapeRoll <= escapeChance)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("You successfully escaped!");
                    Console.ResetColor();

                    Console.WriteLine("Continuing your dungeon run...");
                    Console.ReadKey();

                    return true;
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Escape failed!");
                    Console.ResetColor();

                    Console.WriteLine($"{enemyName} attacks!");

                    // The enemy gets a free attack
                    playerHealth -= enemyStrength;

                    Console.WriteLine($"Your Health: {playerHealth}");

                    if (playerHealth <= 0)
                    {
                        Console.WriteLine("You lost!");
                        Console.ReadKey();
                        Console.Clear();
                        Main();

                        return false;
                    }
                }
            }

        }
        return false;
    }


    // The main dungeon run with all the texts
    static void DungeonStart(string monsterPath)
    
    {
        Console.Clear();
        LoadingScreen();
        Console.CursorVisible = false;

        LoadingAnimation("You wake up in the middle of a cave. You look around and spot ");
        Console.ForegroundColor= ConsoleColor.Red;
        LoadingAnimation("TWO PATHWAYS");
        Console.ResetColor();
        LoadingAnimation(", the right one looks like an endless blackhole and on the left path you hear birds singing. ");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Green;
        LoadingAnimation("What are you going to choose? (l/r)");
        Console.ResetColor();


        ConsoleKeyInfo Input = Console.ReadKey();

        if (Input.Key == ConsoleKey.L)
        {
            Console.Clear();

            LoadingAnimation("You follow the birdsong through the left path. ");
            LoadingAnimation("The cave opens into an ancient forest. ");
            LoadingAnimation("Suddenly, the ground begins to shake...");

            Thread.Sleep(1000);
            Console.Clear();

            Console.WriteLine("A Golem rises from the forest floor!");
            Console.WriteLine("Press any key to fight...");
            Console.ReadKey();

            SpiralTransition();

            bool golemWon = EnemyBattle(monsterPath, golemPath);

            if (golemWon)
            {
                Console.Clear();

                LoadingAnimation("The Golem falls apart, revealing a hidden path. ");
                LoadingAnimation("You follow it and hear someone laughing in the shadows...");

                Thread.Sleep(1000);
                Console.Clear();

                Console.WriteLine("A Thief jumps out and blocks your way!");
                Console.WriteLine("Press any key to fight...");
                Console.ReadKey();

                SpiralTransition();

                bool thiefWon = EnemyBattle(monsterPath, thiefPath);

                if (thiefWon)
                {
                    Console.Clear();

                    Console.WriteLine("You cleared the Dungeon");
                    Console.WriteLine("Press any key to return to the main menu...");
                    Console.ReadKey();
                    Main();
                }
            }

        }
        else if( Input.Key == ConsoleKey.R)
        {
            Console.Clear();
            LoadingAnimation("A Wild Zombie appeared! ");
            
            LoadingAnimation("Be ready to ");
           
            Console.ForegroundColor = ConsoleColor.Red;
            LoadingAnimation("FIGHT");
            Console.ResetColor();

            Thread.Sleep(1000);
            Console.Clear();
            SpiralTransition();

            bool won = EnemyBattle(monsterPath, zombiePath);

            if (won)
            {
                Console.Clear();
                Console.WriteLine("A Skeleton appears!");
                Console.WriteLine("Press any key to fight...");
                Console.ReadKey();

                bool skeletonWon = EnemyBattle(monsterPath, skeletonPath);

                if (skeletonWon)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("You cleared the dungeon!");
                    Console.ResetColor();

                    Console.WriteLine("Press any key to return to the main menu...");
                    Console.ReadKey();
                    Main();
                }
            }



        }
    }

  
    // Dungeon enemy
    static void DungeonSkeleton()
    {
        string[] skeletonStats = File.ReadAllLines(skeletonPath);

        string[] skeletonFile = {skeletonPath};



        //Show Stats (To Show press M)
        foreach (string line in skeletonStats)
        {
            if (line.Contains("="))
            {
                string[] enemyText = line.Split('=');

                string desc = enemyText[0].Trim();
                string value = enemyText[1].Trim();

                switch (desc)
                {
                    case "name":
                        name = value;
                        break;
                    case "age":
                        age = int.Parse(value);
                        break;
                    case "health":
                        health = int.Parse(value);
                        break;
                    case "strength":
                        strength = int.Parse(value);
                        break;
                    case "dexterity":
                        dexterity = int.Parse(value);
                        break;
                    case "intelligence":
                        intelligence = int.Parse(value);
                        break;
                    case "wisdom":
                        wisdom = int.Parse(value);
                        break;

                }

            }

            

           

        }

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Strength: " + strength);
        Console.WriteLine("Dexterity: " + dexterity);
        Console.WriteLine("Intelligence: " + intelligence);
        Console.WriteLine("Wisdom: " + wisdom);
        //

    }

    // Dungeon enemy
    static void DungeonZombie()
    {
        string[] zombieStats = File.ReadAllLines(zombiePath);

        string[] zombieFile = { zombiePath };









        //Show Stats (To Show press N)
        foreach (string line in zombieStats)
        {
            if (line.Contains("="))
            {
                string[] enemyText = line.Split('=');

                string desc = enemyText[0].Trim();
                string value = enemyText[1].Trim();

                switch (desc)
                {
                    case "name":
                        name = value;
                        break;
                    case "age":
                        age = int.Parse(value);
                        break;
                    case "health":
                        health = int.Parse(value);
                        break;
                    case "strength":
                        strength = int.Parse(value);
                        break;
                    case "dexterity":
                        dexterity = int.Parse(value);
                        break;
                    case "intelligence":
                        intelligence = int.Parse(value);
                        break;
                    case "wisdom":
                        wisdom = int.Parse(value);
                        break;

                }

            }





        }

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Strength: " + strength);
        Console.WriteLine("Dexterity: " + dexterity);
        Console.WriteLine("Intelligence: " + intelligence);
        Console.WriteLine("Wisdom: " + wisdom);
        //

    }


    // Dungeon enemy
    static void DungeonGolem()
    {
        string[] golemStats = File.ReadAllLines(golemPath);

        string[] golemFile = { golemPath };









        //Show Stats (To Show press N)
        foreach (string line in golemStats)
        {
            if (line.Contains("="))
            {
                string[] enemyText = line.Split('=');

                string desc = enemyText[0].Trim();
                string value = enemyText[1].Trim();

                switch (desc)
                {
                    case "name":
                        name = value;
                        break;
                    case "age":
                        age = int.Parse(value);
                        break;
                    case "health":
                        health = int.Parse(value);
                        break;
                    case "strength":
                        strength = int.Parse(value);
                        break;
                    case "dexterity":
                        dexterity = int.Parse(value);
                        break;
                    case "intelligence":
                        intelligence = int.Parse(value);
                        break;
                    case "wisdom":
                        wisdom = int.Parse(value);
                        break;

                }

            }





        }

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Strength: " + strength);
        Console.WriteLine("Dexterity: " + dexterity);
        Console.WriteLine("Intelligence: " + intelligence);
        Console.WriteLine("Wisdom: " + wisdom);
        //

    }

    // Dungeon enemy
    static void DungeonThief()
    {
        string[] thiefStats = File.ReadAllLines(thiefPath);

        string[] thiefFile = { thiefPath };









        //Show Stats (To Show press N)
        foreach (string line in thiefStats)
        {
            if (line.Contains("="))
            {
                string[] enemyText = line.Split('=');

                string desc = enemyText[0].Trim();
                string value = enemyText[1].Trim();

                switch (desc)
                {
                    case "name":
                        name = value;
                        break;
                    case "age":
                        age = int.Parse(value);
                        break;
                    case "health":
                        health = int.Parse(value);
                        break;
                    case "strength":
                        strength = int.Parse(value);
                        break;
                    case "dexterity":
                        dexterity = int.Parse(value);
                        break;
                    case "intelligence":
                        intelligence = int.Parse(value);
                        break;
                    case "wisdom":
                        wisdom = int.Parse(value);
                        break;

                }

            }





        }

        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
        Console.WriteLine("Health: " + health);
        Console.WriteLine("Strength: " + strength);
        Console.WriteLine("Dexterity: " + dexterity);
        Console.WriteLine("Intelligence: " + intelligence);
        Console.WriteLine("Wisdom: " + wisdom);
        //

    }

}









