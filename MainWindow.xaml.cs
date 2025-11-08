using System.Windows;

namespace CodeDiffPromptApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void GeneratePrompt_Click(object sender, RoutedEventArgs e)
        {
            string original = OriginalCodeBox.Text.Trim();
            string modified = ModifiedCodeBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(original) && string.IsNullOrWhiteSpace(modified))
            {
                MessageBox.Show("Please enter both original and modified code.", "Input Required", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string prompt = $"Analyze the following code change in terms of readability, maintainability, performance, and stylistic clarity.\n\n" +
                            $"Original Code:\n{original}\n\n" +
                            $"Modified Code:\n{modified}\n\n" +
                            $"Please address the following:\n" +
                            $"- Does the modified code improve clarity or introduce cognitive overhead?\n" +
                            $"- Are there any language features combined in a way that reduces readability or debuggability?\n" +
                            $"- Is the change idiomatic for the language and consistent with modern best practices?\n" +
                            $"- Could the change impact runtime performance positively or negatively?\n" +
                            $"- Are there any edge cases or null-safety concerns introduced?\n" +
                            $"- Would this change be considered maintainable in a team setting?\n" +
                            $"- Suggest improvements or alternatives if applicable.";

            PromptOutputBox.Text = prompt;
        }

        private void CopyToClipboard_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(PromptOutputBox.Text))
                return;

            Clipboard.SetText(PromptOutputBox.Text);

            // Show a subtle visual cue
            CopyToClipboardButton.Content = "Copied!";
            CopyToClipboardButton.Foreground = System.Windows.Media.Brushes.Green;

            // Reset after 2 seconds
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, args) =>
            {
                CopyToClipboardButton.Content = "Copy to Clipboard";
                CopyToClipboardButton.Foreground = System.Windows.Media.Brushes.Black;
                timer.Stop();
            };
            timer.Start();
        }

    }
}
