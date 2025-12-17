using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Sem3Pract5.Models;

namespace Sem3Pract5.Services
{
    public class XmlService
    {
        private readonly string _filePath = "arrays.xml";

        public void SaveArraysToXml(List<IntArray> arrays)
        {
            var xml = new XElement("IntArrays",
                arrays.Select((array, index) => new XElement("IntArray",
                    new XElement("Id", index + 1),
                    new XElement("Count", array.Count),
                    new XElement("Items",
                        array.Items.Select(item => new XElement("Item", item))
                    )
                ))
            );

            xml.Save(_filePath);
        }

        public List<IntArray> LoadArraysFromXml()
        {
            if (!File.Exists(_filePath))
                return new List<IntArray>();

            var doc = XDocument.Load(_filePath);

            return doc.Descendants("IntArray")
                .Select(x => new IntArray(
                    x.Element("Items").Elements("Item").Select(i => (int)i).ToArray()
                ))
                .ToList();
        }

        public XDocument GetXmlDocument()
        {
            return File.Exists(_filePath) ? XDocument.Load(_filePath) : new XDocument();
        }
    }
}