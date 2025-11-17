using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Xsl;
using System.Xml;
using System.IO;

namespace XML_Lab.Service
{
    public static class TransformationService
    {
        private const string xslFileName = "library.xsl";
        private const string XslContent = @"<?xml version=""1.0"" encoding=""UTF-8""?>
<xsl:stylesheet version=""1.0"" xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"">
<xsl:template match=""/"">
  <html>
    <head>
      <title>Каталог Кафедральної Бібліотеки</title>
      <style>body { font-family: sans-serif; } table { border-collapse: collapse; width: 80%; margin: 20px auto; } th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }</style>
    </head>
    <body>
      <h2>Каталог Книг</h2>
      <table>
        <tr>
          <th>ID</th>
          <th>Назва</th>
          <th>Автор</th>
          <th>Тип</th>
        </tr>
        <xsl:for-each select=""Бібліотека/Книга"">
          <tr>
            <td><xsl:value-of select=""@id""/></td>
            <td><xsl:value-of select=""Назва""/></td>
            <td><xsl:value-of select=""Автор/@ПІП""/></td>
            <td><xsl:value-of select=""@тип""/></td>
          </tr>
        </xsl:for-each>
      </table>
    </body>
  </html>
</xsl:template>
</xsl:stylesheet>";
        public static string EnsureXslFileExists()
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string xslPath = Path.Combine(desktopPath, xslFileName);

            if (!File.Exists(xslPath))
            {
                try
                {
                    File.WriteAllText(xslPath, XslContent, Encoding.UTF8);
                    System.Diagnostics.Debug.WriteLine($"XSL-файл успішно створено за шляхом: {xslPath}");
                }
                catch (Exception ex)
                {
                    return $"❌ Помилка при створенні XSL-файлу: {ex.Message}";
                }
            }
            return xslPath;
        }
        public static string TransformXmlToHtml(string xmlFilePath)
        {
            string xslFilePath = EnsureXslFileExists();
            if (xslFilePath.StartsWith("❌"))
            {
                return xslFilePath;
            }
            try
            {
                var xslt = new XslCompiledTransform();
                xslt.Load(xslFilePath);

                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string htmlOutputPath = Path.Combine(desktopPath, "library_report.html");

                xslt.Transform(xmlFilePath, htmlOutputPath);

                return $"✅ Трансформація успішна. HTML-звіт збережено на Робочому столі: {htmlOutputPath}";
            }
            catch (Exception ex)
            {
                return $"❌ Помилка трансформації: {ex.Message}";
            }
        }
    }
}
