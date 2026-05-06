using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CruxEditor;

public partial class ErrorWindow : Window {
	public ErrorWindow(string ErrorText) {
		InitializeComponent();
		ErrorTextBlock.Text = ErrorText;
	}
}