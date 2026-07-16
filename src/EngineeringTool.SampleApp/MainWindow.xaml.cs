using System.IO;
using System.Windows;

namespace EngineeringTool.SampleApp;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void GenerateButton_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var outputPath = OutputPathTextBox.Text.Trim();
            if (string.IsNullOrWhiteSpace(outputPath))
            {
                StatusTextBlock.Text = "Output path is required";
                return;
            }

            var directory = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrWhiteSpace(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(outputPath, FileContentTextBox.Text);
            StatusTextBlock.Text = $"File created: {outputPath}";
        }
        catch (Exception exception)
        {
            StatusTextBlock.Text = $"Generation failed: {exception.Message}";
        }
    }
}

