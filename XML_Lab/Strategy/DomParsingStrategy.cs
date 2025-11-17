using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace XML_Lab.Strategy
{
    public class DomParsingStrategy : IXmlParsingStrategy
    {
        public string Analyze(string xmlFilePath, string searchKey, string searchValue)
        {
            var results = new StringBuilder();

            try
            {
                var doc = new XmlDocument();
                doc.Load(xmlFilePath);
                string xpath = $"//Книга[@{searchKey}='{searchValue}']";
                var nodes = doc.SelectNodes(xpath);

                if (nodes != null && nodes.Count > 0)
                {
                    results.AppendLine($"📚 Знайдені книги (DOM API) за критерієм {searchKey}='{searchValue}':");

                    foreach (XmlNode node in nodes)
                    {
                        var id = node.Attributes?["id"]?.Value ?? "N/A";
                        var title = node.SelectSingleNode("Назва")?.InnerText ?? "Назва відсутня";
                        var author = node.SelectSingleNode("Автор")?.Attributes?["ПІП"]?.Value ?? "Автор невідомий";

                        results.AppendLine($"- ID: {id} | Назва: \"{title}\" | Автор: {author}");
                    }
                }
                else
                {
                    results.AppendLine($"❌ Не знайдено жодної книги за критерієм {searchKey}='{searchValue}' (DOM API).");
                }
            }
            catch (FileNotFoundException)
            {
                results.AppendLine("❌ Помилка: XML-файл не знайдено.");
            }
            catch (XmlException ex)
            {
                results.AppendLine($"❌ Помилка XML: Документ має некоректний формат. {ex.Message}");
            }
            catch (Exception ex)
            {
                results.AppendLine($"❌ Загальна помилка DOM API: {ex.Message}");
            }

            return results.ToString();
        }
    }
}
