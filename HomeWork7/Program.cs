using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace lesson7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const string FILENAME = "C:\\Users\\User\\Desktop\\HomeWork7\\Phone.xml";

            XDocument doc = XDocument.Load(FILENAME);

            phone p = new phone();

            p.addCall(doc);
            doc.Save(FILENAME);
            Console.WriteLine("שיחה חדשה נוספה ונשמרה בקובץ.");

            string numberToCheck = "0583276588";
            var longCalls = p.getLongCalls(doc, numberToCheck);

            Console.WriteLine($"\n שיחות ארוכות מהמכשיר {numberToCheck}:");
            foreach (var call in longCalls)
            {
                Console.WriteLine($"⏰ התחלה: {call.Attribute("start_converstion")?.Value}, משך: {call.Attribute("how_long")?.Value}, יעד: {call.Attribute("who")?.Value}");
            }

            string dest = "0527184596";
            var phonesThatCalled = p.getPhones(doc, dest);
            Console.WriteLine($"\n מכשירים שדיברו עם {dest}:");
            foreach (var phoneElem in phonesThatCalled)
            {
                Console.WriteLine($"מספר: {phoneElem.Attribute("number")?.Value}");
            }

            var phonesAtFive = p.getPhonesAtFive(doc);
            Console.WriteLine("\n מכשירים שביצעו שיחה בשעה 05:00:");
            foreach (var phoneElem in phonesAtFive)
            {
                Console.WriteLine($"מספר: {phoneElem.Attribute("number")?.Value}");
            }

            string phoneToTest = "0583276859";
            if (p.isPhoneBroken(doc, phoneToTest))
            {
                Console.WriteLine($"\nהטלפון {phoneToTest} מקולקל (אין שיחות).");
            }
            else
            {
                Console.WriteLine($"\n הטלפון {phoneToTest} תקין – יש לו שיחות.");
            }

            Console.WriteLine("\nהפעולה הסתיימה. לחץ על מקש כלשהו לסיום...");
            Console.ReadKey();
        }
    }
}
