using Microsoft.Win32;
using System;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private string currentFilePath = "";
        private bool isTextChanged = false;

        public MainWindow()
        {
            InitializeComponent();
            InitializeFormattingToolbar();
        }

        // Инициализация интерфейса
        private void InitializeFormattingToolbar()
        {
            foreach (FontFamily fontFamily in Fonts.SystemFontFamilies)
            {
                FontFamilyComboBox.Items.Add(fontFamily.Source);
            }
            FontFamilyComboBox.SelectedItem = "Consolas";

            string[] sizes = { "8", "10", "12", "14", "16", "18", "20", "22", "24", "28", "32", "36", "48", "72" };
            foreach (string size in sizes)
            {
                FontSizeComboBox.Items.Add(size);
            }
            FontSizeComboBox.SelectedItem = "16";
            FontColorComboBox.SelectedIndex = 0;

            StyleComboBox.SelectedIndex = -1;
        }

        //RichTextBox
        private string GetEditorText()
        {
            TextRange textRange = new TextRange(Editor.Document.ContentStart, Editor.Document.ContentEnd);
            string text = textRange.Text;
            if (text.EndsWith("\r\n"))
            {
                text = text.Substring(0, text.Length - 2);
            }
            return text;
        }

        private void SetEditorText(string text)
        {
            Editor.Document.Blocks.Clear();
            Paragraph paragraph = new Paragraph();
            paragraph.Inlines.Add(text);
            Editor.Document.Blocks.Add(paragraph);
        }

        private void ClearEditor()
        {
            Editor.Document.Blocks.Clear();
            Editor.Document.Blocks.Add(new Paragraph());
        }

        private void UpdateStatus()
        {
            string text = GetEditorText();
            TextRange rangeToCaret = new TextRange(Editor.Document.ContentStart, Editor.CaretPosition);
            string textBeforeCaret = rangeToCaret.Text;

            if (textBeforeCaret.EndsWith("\r\n"))
            {
                textBeforeCaret = textBeforeCaret.Substring(0, textBeforeCaret.Length - 2);
            }

            int line = 1;
            int column = 1;
            for (int i = 0; i < textBeforeCaret.Length; i++)
            {
                if (textBeforeCaret[i] == '\n')
                {
                    line++;
                    column = 1;
                }
                else if (textBeforeCaret[i] != '\r')
                {
                    column++;
                }
            }

            LineColumnText.Text = "Строка: " + line + ", Столбец: " + column;
            CharCountText.Text = "Символов: " + text.Length;
            FilePathText.Text = currentFilePath == "" ? "Новый файл" : currentFilePath;
        }

        private void Editor_TextChanged(object sender, TextChangedEventArgs e)
        {
            isTextChanged = true;
            Title = (currentFilePath == "" ? "Новый файл" : currentFilePath) + " * — Блокнот";
            UpdateStatus();
        }

        private void Editor_SelectionChanged(object sender, RoutedEventArgs e)
        {
            UpdateStatus();
        }

        // Сохранение и файлы
        private bool CheckSaveBeforeAction()
        {
            if (!isTextChanged) return true;

            MessageBoxResult result = MessageBox.Show(
                "Файл был изменён. Сохранить изменения?",
                "Сохранение",
                MessageBoxButton.YesNoCancel,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes) return SaveFile();
            if (result == MessageBoxResult.No) return true;
            return false;
        }

        private void NewFile_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckSaveBeforeAction()) return;
            ClearEditor();
            currentFilePath = "";
            isTextChanged = false;
            Title = "Новый файл — Блокнот";
            UpdateStatus();
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            if (!CheckSaveBeforeAction()) return;

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Открыть файл";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                SetEditorText(File.ReadAllText(dialog.FileName, Encoding.UTF8));
                currentFilePath = dialog.FileName;
                isTextChanged = false;
                Title = currentFilePath + " — Блокнот";
                UpdateStatus();
            }
        }

        private void SaveFile_Click(object sender, RoutedEventArgs e) => SaveFile();

        private void SaveAsFile_Click(object sender, RoutedEventArgs e) => SaveFileAs();

        private bool SaveFile()
        {
            if (currentFilePath == "") return SaveFileAs();

            File.WriteAllText(currentFilePath, GetEditorText(), Encoding.UTF8);
            isTextChanged = false;
            Title = currentFilePath + " — Блокнот";
            UpdateStatus();
            return true;
        }

        private bool SaveFileAs()
        {
            SaveFileDialog dialog = new SaveFileDialog();
            dialog.Title = "Сохранить файл как";
            dialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
            dialog.FileName = "Новый документ.txt";

            if (dialog.ShowDialog() == true)
            {
                currentFilePath = dialog.FileName;
                return SaveFile();
            }
            return false;
        }

        private void PrintFile_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog dialog = new PrintDialog();
            if (dialog.ShowDialog() == true)
            {
                dialog.PrintVisual(Editor, "Печать документа");
            }
        }

        private void Exit_Click(object sender, RoutedEventArgs e) => Close();

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!CheckSaveBeforeAction())
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }

        // Редактирование текста
        private void Undo_Click(object sender, RoutedEventArgs e) { if (Editor.CanUndo) Editor.Undo(); }
        private void Redo_Click(object sender, RoutedEventArgs e) { if (Editor.CanRedo) Editor.Redo(); }
        private void Cut_Click(object sender, RoutedEventArgs e) { Editor.Cut(); }
        private void Copy_Click(object sender, RoutedEventArgs e) { Editor.Copy(); }
        private void Paste_Click(object sender, RoutedEventArgs e) { Editor.Paste(); }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (!Editor.Selection.IsEmpty) Editor.Selection.Text = "";
        }
        private void SelectAll_Click(object sender, RoutedEventArgs e) { Editor.SelectAll(); }

        // Поиск и Замена
        private void ShowFindPanel_Click(object sender, RoutedEventArgs e)
        {
            FindPanel.Visibility = Visibility.Visible;
            ReplaceTextBlock.Visibility = Visibility.Collapsed;
            ReplaceTextBox.Visibility = Visibility.Collapsed;
            ReplaceButton.Visibility = Visibility.Collapsed;
            ReplaceAllButton.Visibility = Visibility.Collapsed;
            FindTextBox.Focus();
        }

        private void ShowReplacePanel_Click(object sender, RoutedEventArgs e)
        {
            FindPanel.Visibility = Visibility.Visible;
            ReplaceTextBlock.Visibility = Visibility.Visible;
            ReplaceTextBox.Visibility = Visibility.Visible;
            ReplaceButton.Visibility = Visibility.Visible;
            ReplaceAllButton.Visibility = Visibility.Visible;
            FindTextBox.Focus();
        }

        private void CloseFindPanel_Click(object sender, RoutedEventArgs e)
        {
            FindPanel.Visibility = Visibility.Collapsed;
            Editor.Focus();
        }

        private void FindNext_Click(object sender, RoutedEventArgs e) => FindNext();

        private void FindNext()
        {
            string findText = FindTextBox.Text;
            if (findText == "")
            {
                MessageBox.Show("Введите текст для поиска.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            StringComparison comparison = CaseSensitiveCheckBox.IsChecked == true
                ? StringComparison.CurrentCulture
                : StringComparison.CurrentCultureIgnoreCase;

            string fullText = GetEditorText();
            TextRange rangeToSelectionStart = new TextRange(Editor.Document.ContentStart, Editor.Selection.Start);
            int startIndex = rangeToSelectionStart.Text.Length + Editor.Selection.Text.Length;

            int index = fullText.IndexOf(findText, startIndex, comparison);
            if (index == -1 && startIndex > 0)
            {
                index = fullText.IndexOf(findText, 0, comparison);
            }

            if (index >= 0)
            {
                TextPointer startPointer = GetTextPointerAtOffset(Editor.Document.ContentStart, index);
                TextPointer endPointer = GetTextPointerAtOffset(startPointer, findText.Length);

                if (startPointer != null && endPointer != null)
                {
                    Editor.Selection.Select(startPointer, endPointer);
                    Editor.Focus();
                }
            }
            else
            {
                MessageBox.Show("Текст не найден.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private TextPointer GetTextPointerAtOffset(TextPointer start, int offset)
        {
            TextPointer current = start;
            int currentOffset = 0;

            while (current != null && currentOffset < offset)
            {
                if (current.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    int textLength = current.GetTextInRun(LogicalDirection.Forward).Length;
                    if (currentOffset + textLength > offset)
                    {
                        return current.GetPositionAtOffset(offset - currentOffset);
                    }
                    currentOffset += textLength;
                }
                current = current.GetNextContextPosition(LogicalDirection.Forward);
            }
            return current;
        }

        private void Replace_Click(object sender, RoutedEventArgs e)
        {
            string findText = FindTextBox.Text;
            string replaceText = ReplaceTextBox.Text;

            if (findText == "")
            {
                MessageBox.Show("Введите текст для поиска.", "Замена", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            StringComparison comparison = CaseSensitiveCheckBox.IsChecked == true
                ? StringComparison.CurrentCulture
                : StringComparison.CurrentCultureIgnoreCase;

            if (Editor.Selection.Text.Equals(findText, comparison))
            {
                Editor.Selection.Text = replaceText;
            }
            FindNext();
        }

        private void ReplaceAll_Click(object sender, RoutedEventArgs e)
        {
            string findText = FindTextBox.Text;
            string replaceText = ReplaceTextBox.Text;

            if (findText == "")
            {
                MessageBox.Show("Введите текст для поиска.", "Замена", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            StringComparison comparison = CaseSensitiveCheckBox.IsChecked == true
                ? StringComparison.CurrentCulture
                : StringComparison.CurrentCultureIgnoreCase;

            string text = GetEditorText();
            int count = 0;
            int index = 0;

            while (true)
            {
                index = text.IndexOf(findText, index, comparison);
                if (index == -1) break;

                text = text.Remove(index, findText.Length);
                text = text.Insert(index, replaceText);
                index = index + replaceText.Length;
                count++;
            }

            SetEditorText(text);
            MessageBox.Show("Выполнено замен: " + count, "Замена", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Форматирование текста
        private void WordWrap_Click(object sender, RoutedEventArgs e)
        {
            MenuItem item = sender as MenuItem;
            if (item != null)
            {
                Editor.HorizontalScrollBarVisibility = item.IsChecked ? ScrollBarVisibility.Disabled : ScrollBarVisibility.Auto;
            }
        }

        private void IncreaseFont_Click(object sender, RoutedEventArgs e)
        {
            object value = Editor.Selection.GetPropertyValue(TextElement.FontSizeProperty);
            double currentSize = 16;
            if (value != DependencyProperty.UnsetValue) currentSize = (double)value;

            double newSize = currentSize + 2;
            Editor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, newSize);
            FontSizeComboBox.Text = newSize.ToString();
            Editor.Focus();
        }

        private void DecreaseFont_Click(object sender, RoutedEventArgs e)
        {
            object value = Editor.Selection.GetPropertyValue(TextElement.FontSizeProperty);
            double currentSize = 16;
            if (value != DependencyProperty.UnsetValue) currentSize = (double)value;

            if (currentSize > 8)
            {
                double newSize = currentSize - 2;
                Editor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, newSize);
                FontSizeComboBox.Text = newSize.ToString();
            }
            Editor.Focus();
        }

        private void Bold_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(TextElement.FontWeightProperty, FontWeights.Bold);
            Editor.Focus();
        }

        private void Italic_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(TextElement.FontStyleProperty, FontStyles.Italic);
            Editor.Focus();
        }

        private void Underline_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(Inline.TextDecorationsProperty, TextDecorations.Underline);
            Editor.Focus();
        }

        private void FontFamilyComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontFamilyComboBox.SelectedItem == null) return;
            string selectedFont = FontFamilyComboBox.SelectedItem.ToString();
            Editor.Selection.ApplyPropertyValue(TextElement.FontFamilyProperty, new FontFamily(selectedFont));
            Editor.Focus();
        }

        private void FontSizeComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontSizeComboBox.SelectedItem == null) return;
            string selectedSizeText = FontSizeComboBox.SelectedItem.ToString();
            if (double.TryParse(selectedSizeText, out double selectedSize))
            {
                Editor.Selection.ApplyPropertyValue(TextElement.FontSizeProperty, selectedSize);
            }
            Editor.Focus();
        }

        private void FontColorComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (FontColorComboBox.SelectedItem == null) return;
            ComboBoxItem selectedItem = FontColorComboBox.SelectedItem as ComboBoxItem;
            if (selectedItem == null) return;

            string colorName = selectedItem.Tag.ToString();
            BrushConverter converter = new BrushConverter();
            Brush brush = converter.ConvertFromString(colorName) as Brush;

            if (brush != null)
            {
                Editor.Selection.ApplyPropertyValue(TextElement.ForegroundProperty, brush);
            }
            Editor.Focus();
        }

        private void AlignLeft_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Left);
            Editor.Focus();
        }

        private void AlignCenter_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Center);
            Editor.Focus();
        }

        private void AlignRight_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Right);
            Editor.Focus();
        }

        private void AlignJustify_Click(object sender, RoutedEventArgs e)
        {
            Editor.Selection.ApplyPropertyValue(Paragraph.TextAlignmentProperty, TextAlignment.Justify);
            Editor.Focus();
        }

        //вариант 1
        private void StyleComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (StyleComboBox.SelectedItem == null || CurrentStyleText == null) return;

            string styleName = ((ComboBoxItem)StyleComboBox.SelectedItem).Content.ToString();

            CurrentStyleText.Text = "Стиль: " + styleName;

            switch (styleName)
            {
                case "Обычный текст":
                    ApplyStyle(16, FontWeights.Normal, FontStyles.Normal, Brushes.Black);
                    break;
                case "Заголовок":
                    ApplyStyle(28, FontWeights.Bold, FontStyles.Normal, Brushes.Blue);
                    break;
                case "Подзаголовок":
                    ApplyStyle(22, FontWeights.Bold, FontStyles.Normal, Brushes.Gray);
                    break;
                case "Важное сообщение":
                    ApplyStyle(18, FontWeights.Bold, FontStyles.Normal, Brushes.Red);
                    break;
                case "Примечание":
                    ApplyStyle(14, FontWeights.Normal, FontStyles.Italic, Brushes.Green);
                    break;
            }

            Editor.Focus();
        }

        private void ApplyStyle(double fontSize, FontWeight fontWeight, FontStyle fontStyle, Brush color)
        {
            TextRange targetRange;

            if (ApplyToParagraphCheckBox.IsChecked == true)
            {
                Paragraph p = Editor.Selection.Start.Paragraph;
                if (p != null)
                {
                    targetRange = new TextRange(p.ContentStart, p.ContentEnd);
                }
                else
                {
                    targetRange = Editor.Selection;
                }
            }
            else
            {
                targetRange = Editor.Selection;
            }

            targetRange.ApplyPropertyValue(TextElement.FontSizeProperty, fontSize);
            targetRange.ApplyPropertyValue(TextElement.FontWeightProperty, fontWeight);
            targetRange.ApplyPropertyValue(TextElement.FontStyleProperty, fontStyle);
            targetRange.ApplyPropertyValue(TextElement.ForegroundProperty, color);

            targetRange.ApplyPropertyValue(Inline.TextDecorationsProperty, null);
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "WPF-Блокнот (включая Вариант 1)\n\nПрограмма позволяет создавать, открывать, редактировать, сохранять текстовые файлы и применять расширенное форматирование/стили.",
                "О программе",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}