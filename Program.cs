using Raylib_cs;

class Program
{
    static List<string> countries = ["austria", "belgium", "france", "germany", "indonesia", "italy", "japan", "luxembourg", "monaco", "netherlands", "poland"];
    static Random rand = new();
    static int flagNum = 0;
    static bool needNewFlag = true;
    static Texture2D? currentFlagTexture = null;



    static void Main()
    {
        Raylib.InitWindow(800, 600, "flag-quiz 2");
        Raylib.SetTraceLogLevel(TraceLogLevel.Error);
        Raylib.SetTargetFPS(60);
        Console.WriteLine("Guess the flags!");
        Console.WriteLine("(for the netherlands just type \"netherlands\")");

        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Beige);
            DrawFlag();
            Raylib.DrawText("warning: if you unfocus this window you might not be able to focus it again!", 5, 575, 20, Color.RayWhite);
            Raylib.DrawText("press Ctrl+C in the terminal to close this window", 5, 550, 20, Color.RayWhite);
            Raylib.EndDrawing();
            Prompt();
        }

        Raylib.CloseWindow();
    }

    static void DrawFlag()
    {
        if (countries.Count > 0)
        {
            if (needNewFlag)
            {
                if (currentFlagTexture.HasValue)
                {
                    Raylib.UnloadTexture(currentFlagTexture.Value);
                }
                flagNum = rand.Next(0, countries.Count);

                Image flagImage = Raylib.LoadImage($"assets/{countries[flagNum]}.png");
                Raylib.ImageResize(ref flagImage, 600, 400);
                currentFlagTexture = Raylib.LoadTextureFromImage(flagImage);
                Raylib.UnloadImage(flagImage);

                needNewFlag = false;
            }
            if (currentFlagTexture.HasValue)
            {
                Raylib.DrawTexture(currentFlagTexture.Value, 100, 100, Color.White);
            }
            

        }
        else
        {
            Raylib.DrawText("You Win!", 300, 250, 40, Color.Green);
        }
    }

    static void Prompt()
    {
        Console.Write("Guess the flag: ");
        string? guess = Console.ReadLine();

        if (guess?.ToLower() == countries[flagNum])
        {
            Console.WriteLine("You found it!");
            countries.RemoveAt(flagNum);
            needNewFlag = true;
        }
        else
        {
            Console.WriteLine("You didn't find it");
        }
    }
}
