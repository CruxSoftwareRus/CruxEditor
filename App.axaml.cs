using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CruxEditor.ViewModels;
using CruxEditor.Views;

namespace CruxEditor {
	public partial class App : Application {
		public override void Initialize() {
			AvaloniaXamlLoader.Load(this);
		}

		public override void OnFrameworkInitializationCompleted() {
			if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop) {
				desktop.MainWindow = new MainWindow {};
				var _viewModel = new MainWindowViewModel(desktop.MainWindow);
				desktop.MainWindow.DataContext = _viewModel;
			}

			base.OnFrameworkInitializationCompleted();
		}
	}
}