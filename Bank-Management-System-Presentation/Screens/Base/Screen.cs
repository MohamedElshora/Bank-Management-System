namespace Bank_Management_System.Presentation.Screens.Base
{
    public abstract class Screen
    {
        private readonly string _title;

        protected Screen(string title)
        {
            _title = title;
        }

        public abstract void Show();

        protected void RenderHeader()
        {
            Console.WriteLine($"=== {_title} ===");
            Console.WriteLine();
        }

        protected string Read(string prompt)
        {
            Console.Write($"{prompt}: ");
            string? input = Console.ReadLine();
            return input is null ? string.Empty : input.Trim();
        }

        protected string? ReadOptional(string prompt)
        {
            string value = Read(prompt);
            return string.IsNullOrWhiteSpace(value) ? null : value;
        }

        protected bool TryReadDecimal(string prompt, out decimal value)
        {
            string input = Read(prompt);
            if (decimal.TryParse(input, out value))
                return true;

            ShowError("Please enter a valid amount.");
            return false;
        }

        protected void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        protected void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
        }

        protected void ShowResult(bool success, Enum code)
        {
            if (success)
                ShowSuccess("Operation completed successfully.");
            else
                ShowError($"Operation failed: {code}.");
        }

        protected void Pause()
        {
            Console.WriteLine();
            Console.Write("Press Enter to continue...");
            Console.ReadLine();
        }

    }
}
