using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Assignemt_4._3;

internal static class Program
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Reject(Action action)
    {
        try { action(); }
        catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException) { return; }
        throw new Exception("Expected invalid input to be rejected.");
    }

    private static int Main()
    {
        string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            var culture = CultureInfo.GetCultureInfo("en-US");
            var first = StudentRecords.Create("1", " Ada ", "3.75", culture);
            Check(first.GPA == 3.75m && first.Name == "Ada", "Decimal GPA or name was changed.");
            Check(StudentRecords.Create("2", "Ben", "3,25", CultureInfo.GetCultureInfo("fr-FR")).GPA == 3.25m,
                "Local decimal separator was not accepted.");
            foreach (var gpa in new[] { "-0.01", "4.01", "not a number", "1,23" })
                Reject(() => StudentRecords.Create("1", "Ada", gpa, culture));
            foreach (var id in new[] { "0", "-1", "1.5", "bad", "999999999999999" })
                Reject(() => StudentRecords.Create(id, "Ada", "3", culture));
            Reject(() => StudentRecords.Create("1", " ", "3", culture));
            Reject(() => StudentRecords.Validate(new[] { first, first }));
            Check(StudentRecords.Create("3", "Cal", "0", culture).GPA == 0m, "Zero GPA rejected.");
            Check(StudentRecords.Create("4", "Dee", "4", culture).GPA == 4m, "Maximum GPA rejected.");

            var original = new List<Student> { first, new Student { ID = 2, Name = "Ben", GPA = 4m },
                new Student { ID = 3, Name = "Cal", GPA = 0m } };
            string path = Path.Combine(directory, "records.xml");
            StudentRecords.Save(path, original);
            var loaded = StudentRecords.Load(path);
            Check(loaded.Select(s => s.ID).SequenceEqual(new[] { 2, 1, 3 }), "Records are not sorted descending.");
            Check(loaded[1].GPA == 3.75m, "GPA did not survive the round trip.");
            Check(original[0].ID == 1, "Save reordered the in-memory records.");
            StudentRecords.Save(path, loaded);
            Check(StudentRecords.Load(path).Count == 3, "Overwriting records failed.");
            StudentRecords.Save(path, new List<Student>());
            Check(StudentRecords.Load(path).Count == 0, "Empty records did not round-trip.");

            File.WriteAllText(path, "<ArrayOfStudent><Student><ID>1</ID><Name>A</Name></Student></ArrayOfStudent>");
            Reject(() => StudentRecords.Load(path));
            File.WriteAllText(path, "<ArrayOfStudent><Student><ID>1</ID><Name>A</Name><GPA>5</GPA></Student></ArrayOfStudent>");
            Reject(() => StudentRecords.Load(path));
            File.WriteAllText(path, "<ArrayOfStudent><Student><ID>1</ID><Name>A</Name><GPA>3</GPA></Student><Student><ID>1</ID><Name>B</Name><GPA>2</GPA></Student></ArrayOfStudent>");
            Reject(() => StudentRecords.Load(path));
            File.WriteAllText(path, "<!DOCTYPE x [<!ENTITY e SYSTEM 'file:///etc/passwd'>]><ArrayOfStudent>&e;</ArrayOfStudent>");
            try { StudentRecords.Load(path); throw new Exception("DTD was accepted."); }
            catch (System.Xml.XmlException) { }
            Console.WriteLine("All student record checks passed.");
            return 0;
        }
        finally
        {
            Directory.Delete(directory, true);
        }
    }
}
