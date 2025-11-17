using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace XML_Lab
{
    public interface IXmlParsingStrategy
    {
        string Analyze(string FilePath, string searchKey, string searchValue);
    }
    public class XmlProcessorContext
    {
        private IXmlParsingStrategy _strategy;

        public XmlProcessorContext(IXmlParsingStrategy strategy)
        {
            this._strategy = strategy ?? throw new ArgumentNullException(nameof(strategy));
        }

        public void SetStrategy(IXmlParsingStrategy strategy)
        {
            this._strategy = strategy;
        }

        public string ExecuteAnalysis(string? xmlFilePath, string? searchKey, string? searchValue)
        {
            if (string.IsNullOrEmpty(xmlFilePath) || string.IsNullOrEmpty(searchKey) || string.IsNullOrEmpty(searchValue))
            {
                return "Помилка: Необхідно вказати файл та критерії пошуку.";
            }
            return _strategy.Analyze(xmlFilePath, searchKey, searchValue);
        }
    }
}

