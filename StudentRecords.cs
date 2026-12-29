using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Assignemt_4._3
{
    internal static class StudentRecords
    {
        public static Student Create(string id, string name, string gpa, CultureInfo culture)
        {
            int parsedId;
            decimal parsedGpa;
            if (!int.TryParse(id, NumberStyles.Integer, culture, out parsedId) || parsedId <= 0)
                throw new ArgumentException("Student ID must be a positive whole number.");
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Student name is required.");
            if (!decimal.TryParse(gpa, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint |
                NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, culture, out parsedGpa) ||
                parsedGpa < 0 || parsedGpa > 4)
                throw new ArgumentException("GPA must be a number between 0 and 4.");
            return new Student { ID = parsedId, Name = name.Trim(), GPA = parsedGpa };
        }

        public static void Validate(IEnumerable<Student> students)
        {
            var ids = new HashSet<int>();
            foreach (var student in students)
            {
                if (student == null || student.ID <= 0 || string.IsNullOrWhiteSpace(student.Name) ||
                    student.GPA < 0 || student.GPA > 4)
                    throw new ArgumentException("The file contains an invalid student record.");
                if (!ids.Add(student.ID))
                    throw new ArgumentException("Student IDs must be unique.");
            }
        }

        public static List<Student> Load(string path)
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = 10000000
            };
            using (var reader = XmlReader.Create(path, settings))
            {
                var document = XDocument.Load(reader);
                if (document.Root == null || document.Root.Name != "ArrayOfStudent" ||
                    document.Root.Elements().Any(element => element.Name != "Student" ||
                        element.HasAttributes || element.Elements().Count() != 3 ||
                        new[] { "ID", "Name", "GPA" }.Any(field => element.Elements(field).Count() != 1) ||
                        element.Elements().Any(field => field.HasAttributes || field.HasElements)))
                    throw new ArgumentException("The file has an invalid student record format.");
                var records = (List<Student>)new XmlSerializer(typeof(List<Student>)).Deserialize(document.CreateReader());
                if (records == null)
                    throw new ArgumentException("The file does not contain student records.");
                Validate(records);
                return records;
            }
        }

        public static void Save(string path, IEnumerable<Student> students)
        {
            var records = students.ToList();
            Validate(records);
            records.Sort();
            string directory = Path.GetDirectoryName(Path.GetFullPath(path));
            string temporary = Path.Combine(directory, "." + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                    new XmlSerializer(typeof(List<Student>)).Serialize(stream, records);
                if (File.Exists(path))
                    File.Replace(temporary, path, null);
                else
                    File.Move(temporary, path);
            }
            finally
            {
                if (File.Exists(temporary))
                    File.Delete(temporary);
            }
        }
    }
}
