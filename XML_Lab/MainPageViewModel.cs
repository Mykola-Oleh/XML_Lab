using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Xml.Linq;
using XML_Lab.Service;
using XML_Lab.Strategy;

namespace XML_Lab
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;


        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public class MainPageViewModel : ObservableObject
    {
        private XmlProcessorContext _context;
        private string _xmlFilePath;
        private string _outputResult;
        private string _selectedStrategyName;
        private string _selectedSearchKey;
        private string _selectedSearchValue;
        private ObservableCollection<string> _availableAttributes;
        private ObservableCollection<string> _availableValues;

        public ICommand SelectFileCommand { get; }
        public ICommand AnalyzeCommand { get; }
        public ICommand TransformCommand { get; }
        public ICommand ClearCommand { get; }
        public ObservableCollection<string> ParsingStrategies { get; }
        public bool IsSearchValuePickerEnabled => !string.IsNullOrEmpty(SelectedSearchKey);


        public MainPageViewModel()
        {
            _context = new XmlProcessorContext(new LinqToXmlStrategy());

            // Колекції для UI
            ParsingStrategies = new ObservableCollection<string> { "LINQ to XML", "DOM API" };
            AvailableAttributes = new ObservableCollection<string>();
            AvailableValues = new ObservableCollection<string>();

            // Команди
            SelectFileCommand = new Command(async () => await ExecuteSelectFileCommand());
            AnalyzeCommand = new Command(ExecuteAnalyzeCommand);
            TransformCommand = new Command(ExecuteTransformCommand);
            ClearCommand = new Command(ExecuteClearCommand);

            // Початковий вибір
            SelectedStrategyName = ParsingStrategies.First();
        }
        public string XmlFilePath
        {
            get => _xmlFilePath;
            set { _xmlFilePath = value; OnPropertyChanged(); }
        }

        public string OutputResult
        {
            get => _outputResult;
            set { _outputResult = value; OnPropertyChanged(); }
        }

        public string SelectedStrategyName
        {
            get => _selectedStrategyName;
            set
            {
                _selectedStrategyName = value;
                OnPropertyChanged();
                UpdateContextStrategy(value);
            }
        }

        public ObservableCollection<string> AvailableAttributes
        {
            get => _availableAttributes;
            set { _availableAttributes = value; OnPropertyChanged(); }
        }

        public string SelectedSearchKey
        {
            get => _selectedSearchKey;
            set
            {
                _selectedSearchKey = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsSearchValuePickerEnabled));
                LoadAvailableValues(value);
            }
        }

        public ObservableCollection<string> AvailableValues
        {
            get => _availableValues;
            set { _availableValues = value; OnPropertyChanged(); }
        }

        public string SelectedSearchValue
        {
            get => _selectedSearchValue;
            set { _selectedSearchValue = value; OnPropertyChanged(); }
        }

        private async Task ExecuteSelectFileCommand()
        {
            var options = new PickOptions
            {
                PickerTitle = "Оберіть XML-файл",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
                {
                    { DevicePlatform.WinUI, new[] { ".xml" } },
                })
            };

            var result = await FilePicker.Default.PickAsync(options);
            if (result != null)
            {
                XmlFilePath = result.FullPath;
                LoadDataForDynamicSearch(XmlFilePath);
                OutputResult = $"Файл завантажено: {Path.GetFileName(XmlFilePath)}";
            }
        }

        private void ExecuteAnalyzeCommand()
        {
            if (string.IsNullOrEmpty(XmlFilePath) || string.IsNullOrEmpty(SelectedSearchKey) || string.IsNullOrEmpty(SelectedSearchValue))
            {
                OutputResult = "Необхідно вибрати файл, ключ і значення для аналізу.";
                return;
            }

            OutputResult = _context.ExecuteAnalysis(
                XmlFilePath,
                SelectedSearchKey,
                SelectedSearchValue
            );
        }

        private void ExecuteTransformCommand()
        {
            if (string.IsNullOrEmpty(XmlFilePath))
            {
                OutputResult = "❌ Спершу оберіть XML-файл для трансформації.";
                return;
            }
            try
            {
                OutputResult = TransformationService.TransformXmlToHtml(XmlFilePath);
            }
            catch (Exception ex)
            {
                OutputResult = $"❌ Критична помилка трансформації: {ex.Message}";
            }
        }
    

        private void ExecuteClearCommand()
        {
            XmlFilePath = string.Empty;
            OutputResult = string.Empty;
            SelectedSearchKey = null;
            SelectedSearchValue = null;
            AvailableAttributes.Clear();
            AvailableValues.Clear();
        }

        // ----------------------------------------------------
        // ЛОГІКА ДИНАМІЧНОГО ПОШУКУ
        // ----------------------------------------------------

        private void LoadDataForDynamicSearch(string xmlPath)
        {
            AvailableAttributes.Clear();
            AvailableValues.Clear();
            SelectedSearchKey = null;

            try
            {
                var doc = XDocument.Load(xmlPath);
                var bookElements = doc.Root.Elements("Книга");
                var attributes = bookElements
                    .SelectMany(e => e.Attributes())
                    .Select(a => a.Name.LocalName)
                    .Distinct();

                foreach (var attrName in attributes)
                {
                    AvailableAttributes.Add(attrName);
                }
            }
            catch (Exception ex)
            {
                OutputResult = $"Помилка підгрузки атрибутів: {ex.Message}";
            }
        }

        private void LoadAvailableValues(string key)
        {
            AvailableValues.Clear();
            SelectedSearchValue = null;

            if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(XmlFilePath)) return;

            try
            {
                var doc = XDocument.Load(XmlFilePath);
                var values = doc.Root
                    .Elements("Книга")
                    .Select(e => e.Attribute(key)?.Value)
                    .Where(v => !string.IsNullOrEmpty(v))
                    .Distinct();

                foreach (var val in values)
                {
                    AvailableValues.Add(val);
                }
            }
            catch (Exception ex)
            {
                OutputResult = $"Помилка завантаження значень: {ex.Message}";
            }
        }


        private void UpdateContextStrategy(string strategyName)
        {
            IXmlParsingStrategy newStrategy = strategyName switch
            {
                "DOM API" => new DomParsingStrategy(),
                "LINQ to XML" => new LinqToXmlStrategy(),
                _ => new LinqToXmlStrategy()
            };

            _context.SetStrategy(newStrategy);
        }
    }
}