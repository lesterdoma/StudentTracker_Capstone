using System.Data;
using System.Text;

namespace StudentTracker;

static class CsvExporter
{
    // Quote every text field and double any quote marks inside it.
    static string Q(string s) => "\"" + (s ?? "").Replace("\"", "\"\"") + "\"";

    public static void Export(DataTable table, string path, string title)
    {
        var sb = new StringBuilder();
        sb.AppendLine(Q(title));
        sb.AppendLine(Q("Generated " + DateTime.Now.ToString("yyyy-MM-dd HH:mm")));
        sb.AppendLine();
        sb.AppendLine(string.Join(",", table.Columns.Cast<DataColumn>().Select(c => Q(c.ColumnName))));
        foreach (DataRow r in table.Rows)
            sb.AppendLine(string.Join(",", r.ItemArray.Select(v => Q(Convert.ToString(v)))));
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true)); // BOM so Excel reads UTF-8
    }
}
