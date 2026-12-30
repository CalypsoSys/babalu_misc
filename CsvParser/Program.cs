using System;
using System.IO;
using System.Linq;
using System.Text;
using CsvExample;

const string sample = "item,note\r\n\"apple, green\",\"say \"\"hi\"\"\"\npear,\"two\nlines\"";
using var reader = new StreamReader(new MemoryStream(Encoding.UTF8.GetBytes(sample)));
var rows = new CsvParser(reader).ReadParseLine().ToList();
if (rows.Count != 3 || rows.Any(row => row.Count != 2) ||
    !rows[1].SequenceEqual(new object[] { "apple, green", "say \"hi\"" }) ||
    !rows[2].SequenceEqual(new object[] { "pear", "two\nlines" }))
    throw new InvalidDataException("Unexpected CSV output.");

foreach (var row in rows)
    Console.WriteLine(string.Join(" | ", row));
