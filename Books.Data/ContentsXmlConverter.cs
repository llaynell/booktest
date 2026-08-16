using System;
using System.Xml.Linq;

namespace Books.Data
{
    public static class ContentsXmlConverter
    {
        private const string RootElementName = "contents";
        private const string HtmlElementName = "html";
        private const string CDataEnd = "]]>";

        public static string FromHtml(string html)
        {
            var htmlElement = new XElement(HtmlElementName);
            AddCData(htmlElement, html ?? string.Empty);

            var document = new XDocument(
                new XElement(RootElementName, htmlElement));

            return document.ToString(SaveOptions.DisableFormatting);
        }

        public static string ToHtml(string contentsXml)
        {
            if (string.IsNullOrWhiteSpace(contentsXml))
            {
                throw new ArgumentException("Table of contents XML is required.", nameof(contentsXml));
            }

            var document = XDocument.Parse(contentsXml, LoadOptions.PreserveWhitespace);
            var root = document.Root;
            var htmlElement = root?.Element(HtmlElementName);

            if (root?.Name != RootElementName || htmlElement == null)
            {
                throw new FormatException("Table of contents XML must contain contents and html elements.");
            }

            return htmlElement.Value;
        }

        private static void AddCData(XElement element, string html)
        {
            var start = 0;
            var cDataEndIndex = html.IndexOf(CDataEnd, StringComparison.Ordinal);

            while (cDataEndIndex >= 0)
            {
                element.Add(new XCData(html.Substring(start, cDataEndIndex - start + 2)));
                start = cDataEndIndex + 2;
                cDataEndIndex = html.IndexOf(CDataEnd, start, StringComparison.Ordinal);
            }

            element.Add(new XCData(html.Substring(start)));
        }
    }
}
