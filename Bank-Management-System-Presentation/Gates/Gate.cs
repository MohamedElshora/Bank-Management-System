using Bank_Management_System.Presentation.Screens.Base;

namespace Bank_Management_System.Presentation.Gates
{
    public abstract class Gate
    {
        protected abstract string Title { get; }
        protected abstract void DisplayOptions();
        protected abstract bool HandleOption(int selection);

        public void Run()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine($"=== {Title} ===");
                Console.WriteLine();
                DisplayOptions();
                Console.WriteLine();
                Console.Write("Select an option: ");
                string? readInput = Console.ReadLine();
                string input = readInput is null ? string.Empty : readInput.Trim();

                if (!int.TryParse(input, out int selection))
                {
                    ShowInvalidSelection();
                    continue;
                }

                if (!HandleOption(selection))
                    return;
            }
        }

        protected static void ShowInvalidSelection()
        {
            Console.WriteLine("Invalid selection. Press Enter to continue...");
            Console.ReadLine();
        }
    }
}
