using System.Diagnostics.Metrics;

ConsoleKeyInfo keyInfo;
Console.WriteLine("        << MAIN MENU >>");
Console.WriteLine("_________________________________");
Console.WriteLine("|Press Enter to start the game  |");
Console.WriteLine("|Press Esc to close the game    |");
Console.WriteLine("|_______________________________|");
{
    keyInfo = Console.ReadKey(true);
}
while (keyInfo.Key != ConsoleKey.Enter)

{
    keyInfo = Console.ReadKey(false);
}
if (keyInfo.Key != ConsoleKey.Escape) Console.WriteLine("Press the button again");
Console.Clear();


Console.WriteLine("Enter your cat's name: ");
string PlayerName = Console.ReadLine();
Console.WriteLine("Enter your cat's age: ");
int PlayerAge = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Your cat's name is {PlayerName}, Your cat's age is {PlayerAge}, save changes?");
Console.WriteLine("Type 'y' to change something, or 'n' to continue.");
string userInput = Console.ReadLine().ToLower();

if (userInput == "y")
{
    Console.WriteLine("You selected 'y', so please choose your character's name and age.");
    Console.WriteLine("Enter your cat's name: ");
    string ReturnName = Console.ReadLine();
    Console.WriteLine("Enter your cat's age: ");
    int ReturnAge = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine($"Your cat's name is {ReturnName}, Your cat's age is {ReturnAge}, save changes?");
    Console.WriteLine("Press \"C\" to continue. ");
    string additionalInput = Console.ReadLine().ToLower();
    if (additionalInput == "c")
    {
        Console.WriteLine("Stepping into this captivating world... ");
    }
}
else if (userInput == "n")
{
    Console.WriteLine("Stepping into this captivating world...");
}
Console.ReadKey();
Console.Clear();


int playerX = 115;
int playerY = 25;
Console.CursorVisible = false;

static bool CheckTrigger()

{
    int triggerX = 2;
    int triggerY = 5;
    int playerX = 115;
    int playerY = 25;
    return triggerX == playerX && triggerY == playerY;
}

while (true)
{
    Console.Clear();
    Console.WriteLine("Controls: W to move up, S to move down, A to move left, D to move right, Q to quit. Approach the house.");
    Console.WriteLine("  _");
    Console.WriteLine(" / \\");
    Console.WriteLine("/   \\");
    Console.WriteLine("|   |");
    Console.WriteLine("|___|");

    Console.SetCursorPosition(playerX, playerY);
    Console.Write("^o_o^");
    ConsoleKeyInfo keyWhy = Console.ReadKey(true);
    char key = keyWhy.KeyChar;
    switch (key)
    {
        case 'w':
        case 'ц':
            playerY--;
            break;
        case 's':
        case 'ы':
            playerY++;
            break;
        case 'a':
        case 'ф':
            playerX--;
            break;
        case 'd':
        case 'в':
            playerX++;
            break;
        case 'q':
        case 'й':
            Console.CursorVisible = true;
            return;
    }

    if (CheckTrigger())
    {
        Console.Clear();
        break;
    }
}