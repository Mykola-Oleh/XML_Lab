using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Text;
using System;
using System.IO;
namespace XML_Lab.Strategy
{
    public class SaxParsingStrategy : IXmlParsingStrategy
    {
        public string Analyze(string xmlFilePath, string searchKey, string searchValue)
        {
            var results = new StringBuilder();
            int count = 0;

            try
            {
                using (var reader = XmlReader.Create(xmlFilePath))
                {
                    string? currentId = null;
                    string? currentTitle = null;
                    string? currentAuthor = null;
                    bool isTargetBook = false; 

                    while (reader.Read())
                    {
                        switch (reader.NodeType)
                        {
                            case XmlNodeType.Element:
                                if (reader.Name == "Книга")
                                {
                                    isTargetBook = false;
                                    currentId = null;
                                    currentTitle = null;
                                    currentAuthor = null;
                                    string? attributeValue = reader.GetAttribute(searchKey);

                                    if (attributeValue != null && attributeValue.Equals(searchValue, StringComparison.OrdinalIgnoreCase))
                                    {
                                        isTargetBook = true;
                                        currentId = reader.GetAttribute("id");
                                    }
                                }
                                else if (isTargetBook)
                                {
                                    if (reader.Name == "Назва")
                                    {
                                        if (reader.Read() && reader.NodeType == XmlNodeType.Text)
                                        {
                                            currentTitle = reader.Value;
                                        }
                                    }
                                    else if (reader.Name == "Автор")
                                    {
                                        currentAuthor = reader.GetAttribute("ПІП");
                                    }
                                }
                                break;

                            case XmlNodeType.EndElement:
                                if (reader.Name == "Книга" && isTargetBook)
                                {
                                    count++;
                                    results.AppendLine($"- ID: {currentId ?? "N/A"} | Назва: \"{currentTitle ?? "N/A"}\" | Автор: {currentAuthor ?? "N/A"}");
                                    isTargetBook = false;
                                }
                                break;
                        }
                    }
                }

                if (count > 0)
                {
                    results.Insert(0, $"Знайдені книги (SAX API, {count} шт.) за критерієм {searchKey}='{searchValue}':\n");
                }
                else
                {
                    results.AppendLine($"Помилка: Не знайдено жодної книги за критерієм {searchKey}='{searchValue}' (SAX API).");
                }
            }
            catch (FileNotFoundException)
            {
                results.AppendLine("Помилка: XML-файл не знайдено.");
            }
            catch (Exception ex)
            {
                results.AppendLine($"Загальна помилка SAX API: {ex.Message}");
            }

            return results.ToString();
        }
    }
}
