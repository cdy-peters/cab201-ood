namespace Advance;

/// <summary>
/// The main program.
/// </summary>
internal static class Program
{
    /// <summary>
    /// The name of the bot, printed when the program is run with the 'name' argument.
    /// </summary>
    private const string BotName = "SomeName";

    /// <summary>
    /// The main entry point for the program. Plays one move for the given player, or prints the bot's name.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <returns>0 if the program succeeded, or 1 if an error occurred.</returns>
    private static int Main(string[] args)
    {
        try
        {
            PieceColor? player = ParseArgs(args);
            if (player == null)
            {
                Console.WriteLine(BotName);
                return 0;
            }

            Game game = new Game(player.Value, srcFile: args[1]);
            game.Play(destFile: args[2]);
            return 0;
        }
        catch (AdvanceException e)
        {
            Console.Error.WriteLine($"Error: {e.Message}");
            return 1;
        }
    }

    /// <summary>
    /// Validates the command line arguments and gets the player to make a move for.
    /// </summary>
    /// <param name="args">The command line arguments.</param>
    /// <returns>The player to make a move for, or null if the bot's name was requested.</returns>
    /// <exception cref="InvalidArgumentsException">Thrown if the arguments are missing or invalid.</exception>
    private static PieceColor? ParseArgs(string[] args)
    {
        if (args.Length == 0)
            throw new InvalidArgumentsException("No arguments were given. The first argument must be 'white', 'black' or 'name'.");

        switch (args[0].ToLower())
        {
            case "name":
                if (args.Length != 1)
                    throw new InvalidArgumentsException("No other arguments can be given with 'name'.");
                return null;

            case "white":
            case "black":
                if (args.Length != 3)
                    throw new InvalidArgumentsException(
                        $"Expected the player, the board file and the output file, but {args.Length} arguments were given.");
                return args[0].ToLower() == "white" ? PieceColor.White : PieceColor.Black;

            default:
                throw new InvalidArgumentsException($"'{args[0]}' is not a valid player. The first argument must be 'white', 'black' or 'name'.");
        }
    }
}
