using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace lesson7
{
    public class phone
    {
        public List<XElement> getLongCalls(XDocument doc, string number)
        {
            var phone = doc.Root.Elements()
                         .FirstOrDefault(e => e.Attribute("number")?.Value == number);
            if (phone == null)
                return new List<XElement>();

            var longCalls = phone.Elements("converstion")
                                 .Where(c =>
                                 {
                                     var parts = c.Attribute("how_long")?.Value.Split(':');
                                     int minutes = int.Parse(parts[0]);
                                     int seconds = int.Parse(parts[1]);
                                     return (minutes * 60 + seconds) >= 45;
                                 })
                                 .ToList();
            return longCalls;
        }

        public List<XElement> getPhones(XDocument doc, string dest)
        {
            var phones = doc.Root.Elements()
                           .Where(p => p.Elements("converstion")
                           .Any(c => c.Attribute("who")?.Value == dest))
                           .ToList();
            return phones;
        }

        public List<XElement> getPhonesAtFive(XDocument doc)
        {
            var phones = doc.Root.Elements()
                           .Where(p => p.Elements("converstion")
                           .Any(c => c.Attribute("start_converstion")?.Value.Contains("05:00") == true))
                           .ToList();
            return phones;
        }

        public void addCall(XDocument doc)
        {
            XElement newCall = new XElement("converstion",
                                 new XAttribute("start_converstion", "05.11.25 14:32"),
                                 new XAttribute("how_long", "00:30"),
                                 new XAttribute("who", "0775404858"));

            var phone = doc.Root.Elements()
                          .FirstOrDefault(e => e.Attribute("number")?.Value == "0583276588");
            phone?.Add(newCall);
        }

        public bool isPhoneBroken(XDocument doc, string number)
        {
            var phone = doc.Root.Elements()
                           .FirstOrDefault(p => p.Attribute("number")?.Value == number);
            if (phone == null) return true;
            return !phone.Elements("converstion").Any();
        }
    }
}
