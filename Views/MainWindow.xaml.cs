using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Microsoft.Win32;
using ModPad.Controls;
using ModPad.Models;
using ModPad.Services;

namespace ModPad.Views
{
    public partial class MainWindow : Window
    {
        private readonly FileService _fileService = new FileService();
        private readonly List<OpenFileModel> _openFiles = new List<OpenFileModel>();

        public MainWindow()
        {
            InitializeComponent();
            AddNewTab();
        }

        private void AddNewTab(string? filePath = null)
        {
            TabItem tab = new TabItem();
            tab.Header = filePath == null ? ""Untitled"" : System.IO.Path.GetFileName(filePath);
            tab.ToolTip = filePath ?? ""Unsaved file"";

            TabContentControl contentControl;
            if (filePath != null && _fileService.IsBinaryFile(filePath))
            {
                contentControl = new BinaryEditor();
                ((BinaryEditor)contentControl).LoadFile(filePath);
            }
            else
            {
                contentControl = new TextEditor();
                if (filePath != null) ((TextEditor)contentControl).LoadFile(filePath);
            }

            tab.Content = contentControl;
            TabControlMain.Items.Add(tab);
            TabControlMain.SelectedItem = tab;

            _openFiles.Add(new OpenFileModel { FilePath = filePath, TabItem = tab, ContentControl = contentControl });
            UpdateStatus($""Opened {(filePath ?? ""new file"")}"");
        }

        private void UpdateStatus(string message)
        {
            StatusBarText.Content = message;
        }

        private OpenFileModel? GetCurrentOpenFile()
        {
            if (TabControlMain.SelectedItem == null) return null;
            var tab = TabControlMain.SelectedItem as TabItem;
            return _openFiles.Find(f => f.TabItem == tab);
        }

        private void CloseClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void MinimizeClick(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void MaximizeClick(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        }

        private void TabControlMain_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var openFile = GetCurrentOpenFile();
            if (openFile != null && openFile.FilePath != null)
                UpdateStatus($""Editing {System.IO.Path.GetFileName(openFile.FilePath)}"");
            else
                UpdateStatus(""Editing new file"");
        }

        private void SaveFile(bool saveAs = false)
        {
            var openFile = GetCurrentOpenFile();
            if (openFile == null) return;

            string? filePath = openFile.FilePath;
            if (saveAs || filePath == null)
            {
                SaveFileDialog dlg = new SaveFileDialog();
                dlg.Filter = ""All Files (*.*)|*.*"";
                if (dlg.ShowDialog() != true) return;
                filePath = dlg.FileName;
            }

            try
            {
                if (openFile.ContentControl is TextEditor textEditor)
                {
                    File.WriteAllText(filePath, textEditor.GetText(), Encoding.UTF8);
                }
                else if (openFile.ContentControl is BinaryEditor binaryEditor)
                {
                    File.WriteAllBytes(filePath, binaryEditor.GetBytes());
                }
                openFile.FilePath = filePath;
                openFile.TabItem.Header = System.IO.Path.GetFileName(filePath);
                openFile.TabItem.ToolTip = filePath;
                UpdateStatus($""Saved {System.IO.Path.GetFileName(filePath)}"");
            }
            catch (Exception ex)
            {
                MessageBox.Show($""Failed to save file: {ex.Message}"", ""Error"", MessageBoxButton.OK, MessageBoxImage.Error);
                UpdateStatus(""Save failed"");
            }
        }

        private void OpenFile()
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = ""All Files (*.*)|*.*"";
            if (dlg.ShowDialog() != true) return;
            AddNewTab(dlg.FileName);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyboardDevice.Modifiers == ModifierKeys.Control)
            {
                if (e.Key == Key.S)
                {
                    SaveFile();
                    e.Handled = true;
                }
                else if (e.Key == Key.O)
                {
                    OpenFile();
                    e.Handled = true;
                }
            }
            base.OnKeyDown(e);
        }
    }
}
