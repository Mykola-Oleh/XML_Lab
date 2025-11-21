using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace XML_Lab.Strategy
{
    public class LinqToXmlStrategy : IXmlParsingStrategy
    {
        public string Analyze(string xmlFilePath, string searchKey, string searchValue)
        {
            try
            {
                var doc = XDocument.Load(xmlFilePath);
                var results = doc.Root
                                 .Elements("Книга")
                                 .Where(e => e.Attribute(searchKey)?.Value == searchValue)
                                 .Select(e =>
                                    $"ID: {e.Attribute("id")?.Value}, " +
                                    $"Назва: {e.Element("Назва")?.Value}, " +
                                    $"Автор: {e.Element("Автор")?.Attribute("ПІП")?.Value}");

                if (!results.Any())
                {
                    return "Помилка: Не знайдено жодної книги за вказаними критеріями.";
                }

                return "Знайдені книги (LINQ to XML):\n" + string.Join("\n", results);
            }
            catch (Exception ex)
            {
                return $"Помилка: LINQ to XML: {ex.Message}";
            }
        }
    }
}
