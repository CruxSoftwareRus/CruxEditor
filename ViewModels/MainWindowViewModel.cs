using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace CruxEditor.ViewModels {
	public partial class MainWindowViewModel : ViewModelBase {
		private const int _fontSizeMin = 10;
		private const int _fontSizeMax = 64;

		private Window _thisWindow;
		private readonly IStorageProvider _storageProvider;
		private string _currentFile;
		private bool _saved = true;
		public MainWindowViewModel(Window parent) {
			_thisWindow = parent;
			_storageProvider = parent.StorageProvider;
			_currentFile = "";

			_thisWindow.KeyDown += OnSpecialWrite;
		}

		[ObservableProperty]
		private string _windowTitle = "Crux Editor | New file";

		[ObservableProperty]
		private string _content = "";

		[ObservableProperty]
		private int _fontSize = 12;

		[ObservableProperty]
		private string _fontSizeView = "Font size: 12";

		[ObservableProperty]
		private string _cursorInfoView = "Row: 0 | Column: 0 | Symbol: 0";

		[ObservableProperty]
		private int _caretIndex;

		[RelayCommand]
		private void CreateDocument() {
			if (_saved) {
				_currentFile = "";
				Content = "";
			}
		}

		[RelayCommand]
		private async Task OpenDocument() {
			var result = await _storageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Select file", AllowMultiple = false});
			if (result.Count > 0) {
				try {
					_currentFile = result[0].Path.LocalPath;
                    Content = File.ReadAllText(_currentFile);
					WindowTitle = $"Crux Editor | {result[0].Name}";
				}
				catch (FileLoadException ex) {
					Debug.WriteLine(ex.Message);
					var window = new ErrorWindow(ex.Message);
					await window.ShowDialog(_thisWindow);
				}
			}
		}

		[RelayCommand]
		private async Task SaveDocument() {
			if (_currentFile == "") {
				var result = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Save file" });
				_currentFile = result.Path.LocalPath;
			}
			File.WriteAllText(_currentFile, Content);
			WindowTitle = $"Crux Editor | {Path.GetFileName(_currentFile)}";
			_saved = true;
		}

		[RelayCommand]
		private async Task SaveAsDocument() {
			var result = await _storageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Save file" });
			_currentFile = result.Path.LocalPath;
			File.WriteAllText(_currentFile, Content);
			WindowTitle = $"Crux Editor | {Path.GetFileName(_currentFile)}";
			_saved = true;
		}

		[RelayCommand]
		private void FontScale(string dir) {
			switch (dir) {
				case "+":
					if (FontSize + 2 <= _fontSizeMax) { FontSize += 2; }
					break;
				case "-":
					if (FontSize - 2 >= _fontSizeMin) { FontSize -= 2; }
					break;
			}

			FontSizeView = $"Font size: {FontSize}";
		}

		[RelayCommand]
		private void ExitApplication() {
			_thisWindow.Close();
		}

		partial void OnContentChanged(string value) {
			//throw new NotImplementedException();
			if (_saved && Path.Exists(_currentFile)) {
				WindowTitle = $"Crux Editor | {Path.GetFileName(_currentFile)}*";
				_saved = false;
			}
		}

		private void OnSpecialWrite(object? sender, KeyEventArgs args) {
			if (args.Key == Key.OemOpenBrackets) {

			}
		}

		partial void OnCaretIndexChanged(int value) {
			//throw new NotImplementedException();
			Debug.WriteLine(value);
		}
	}
}