using System.Collections.Generic;
using System.Text;

namespace MelodyDuo.EditorTools.Config
{
    /// <summary>
    /// CSV parser (RFC 4180, as Google Sheets exports it): comma separated, fields in double quotes may hold
    /// commas, line breaks and doubled quotes ("" = ").
    /// </summary>
    public static class CsvReader
    {
        public static List<string[]> Parse(string text)
        {
            var rows = new List<string[]>();
            var row = new List<string>();
            var field = new StringBuilder();
            var quoted = false;
            var i = 0;
            if (text.Length > 0 && text[0] == '﻿') i = 1; // UTF-8 BOM

            for (; i < text.Length; i++)
            {
                var c = text[i];
                if (quoted)
                {
                    if (c != '"') field.Append(c);
                    else if (i + 1 < text.Length && text[i + 1] == '"') { field.Append('"'); i++; }
                    else quoted = false;
                    continue;
                }
                switch (c)
                {
                    case '"':
                        quoted = true;
                        break;
                    case ',':
                        row.Add(field.ToString());
                        field.Clear();
                        break;
                    case '\r':
                        break;
                    case '\n':
                        row.Add(field.ToString());
                        field.Clear();
                        rows.Add(row.ToArray());
                        row.Clear();
                        break;
                    default:
                        field.Append(c);
                        break;
                }
            }
            if (field.Length > 0 || row.Count > 0)
            {
                row.Add(field.ToString());
                rows.Add(row.ToArray());
            }
            return rows;
        }
    }
}
