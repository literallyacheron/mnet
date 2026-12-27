// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
using Microsoft.Data.Sqlite;
using System.Text.RegularExpressions;

namespace Macaw.Mnx.Runtime.IOType;

public class YMLGType
{
    private const string Table = "spigot-yml";

    private readonly string _connStr;
    private readonly SortedDictionary<(int Order, string Map), string> _lines = new();

    public YMLGType(string dbPath)
    {
        _connStr = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();
    }

    public void WriteYML(string map, params string[] values)
    {
        using var con = new SqliteConnection(_connStr);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = $"SELECT wing, dwing, cspec, argmn FROM 'spigot-yml' WHERE map = $map";
        cmd.Parameters.AddWithValue("$map", map);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new KeyNotFoundException($"'{map}' not found in MACAW.Mnx.Runtime.GType");

        var wing = r.GetString(0);
        var dwing = r.IsDBNull(1) ? "" : r.GetString(1);
        var order = r.IsDBNull(2) ? int.MaxValue : r.GetInt32(2);
        var argmn = r.IsDBNull(3) ? null : r.GetString(3);

        Restriction(map, argmn, values);

        var op = Regex.Match(dwing, @"\$op\s+(\w+)").Groups[1].Value;
        var line = op switch
        {
            "lcAPD" => Append(map, wing, values),
            "lcINS" => Insert(map, wing, values),
            _ => throw new NotSupportedException($"{map}: unknown operation '{op}'")
        };

        _lines[(order, map)] = line;
    }

    public void SaveYML(string path)
    {
        Required();
        File.WriteAllLines(path, _lines.Values);
    }
    private static string Append(string map, string wing, string[] values)
    {
        if (values.Length != 1) throw new ArgumentException($"{map} takes exactly one value");
        return wing + values[0];
    }
    private static string Insert(string map, string wing, string[] values)
    {
        if (values.Length == 0) throw new ArgumentException($"{map} needs at least one value");

        var m = Regex.Match(wing, @"%(?<sep>[^%]*)%&");
        if (m.Success)
            return wing[..m.Index]
                 + string.Join(m.Groups["sep"].Value, values)
                 + wing[(m.Index + m.Length)..];

        if (values.Length != 1) throw new ArgumentException($"{map} takes exactly one value");
        return wing.Replace("%", values[0]);
    }
    private static void Restriction(string map, string? argmn, string[] values)
    {
        if (argmn is null || !argmn.StartsWith("$restrict")) return;
        var rest = argmn["$restrict".Length..];

        foreach (var v in values)
        {
            if (rest.Contains("#int"))
            {
                var sep = Regex.Escape(Regex.Match(rest, "'(.)'").Groups[1].Value);
                if (!Regex.IsMatch(v, $@"^\d+({sep}\d+)*$"))
                    throw new ArgumentException($"{map}: '{v}' is not an integer list separated by {sep}");
            }
            else
            {
                var allowed = Regex.Matches(rest, "'([^']*)'").Select(x => x.Groups[1].Value).ToList();
                if (!allowed.Contains(v))
                    throw new ArgumentException($"{map}: '{v}' not allowed. Use: {string.Join(", ", allowed)}");
            }
        }
    }
    private void Required()
    {
        using var con = new SqliteConnection(_connStr);
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = $"SELECT map FROM 'spigot-yml' WHERE argmn = 'N'";

        var missing = new List<string>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            if (!_lines.Keys.Any(k => k.Map == r.GetString(0))) missing.Add(r.GetString(0));

        if (missing.Count > 0)
            throw new InvalidOperationException("Missing required: " + string.Join(", ", missing));
    }
}

public class OCGType
{
    private const string Table = "oraxen-yml";

    private readonly string _connStr;
    private readonly SortedDictionary<(int Order, string Map), string> _lines = new();

    public OCGType(string dbPath, string type)
    {
        _connStr = new SqliteConnectionStringBuilder
        {
            DataSource = dbPath,
            Mode = SqliteOpenMode.ReadOnly
        }.ToString();
    }

    public void Write(string map, params string[] values)
    {
        using var con = new SqliteConnection(_connStr);
        con.Open();

        using var cmd = con.CreateCommand();
        cmd.CommandText = $"SELECT wing, dwing, cspec, argmn FROM 'oraxen-yml' WHERE map = $map";
        cmd.Parameters.AddWithValue("$map", map);

        using var r = cmd.ExecuteReader();
        if (!r.Read()) throw new KeyNotFoundException($"'{map}' not found in MACAW.Mnx.Runtime.GType");

        var wing = r.GetString(0);
        var dwing = r.IsDBNull(1) ? "" : r.GetString(1);
        var order = r.IsDBNull(2) ? int.MaxValue : r.GetInt32(2);
        var argmn = r.IsDBNull(3) ? null : r.GetString(3);

        CheckRestrict(map, argmn, values);

        var op = Regex.Match(dwing, @"\$op\s+(\w+)").Groups[1].Value;
        var line = op switch
        {
            "lcAPD" => Append(map, wing, values),
            "lcINS" => Insert(map, wing, values),
            _ => throw new NotSupportedException($"{map}: unknown operation '{op}'")
        };

        _lines[(order, map)] = line;
    }

    public void Save(string path)
    {
        CheckRequired();
        File.WriteAllLines(path, _lines.Values);
    }
    private static string Append(string map, string wing, string[] values)
    {
        if (values.Length != 1) throw new ArgumentException($"{map} takes exactly one value");
        return wing + values[0];
    }
    private static string Insert(string map, string wing, string[] values)
    {
        if (values.Length == 0) throw new ArgumentException($"{map} needs at least one value");

        var m = Regex.Match(wing, @"%(?<sep>[^%]*)%&");
        if (m.Success)
            return wing[..m.Index]
                 + string.Join(m.Groups["sep"].Value, values)
                 + wing[(m.Index + m.Length)..];

        if (values.Length != 1) throw new ArgumentException($"{map} takes exactly one value");
        return wing.Replace("%", values[0]);
    }
    private static void CheckRestrict(string map, string? argmn, string[] values)
    {
        if (argmn is null || !argmn.StartsWith("$restrict")) return;
        var rest = argmn["$restrict".Length..];

        foreach (var v in values)
        {
            if (rest.Contains("#int"))
            {
                var sep = Regex.Escape(Regex.Match(rest, "'(.)'").Groups[1].Value);
                if (!Regex.IsMatch(v, $@"^\d+({sep}\d+)*$"))
                    throw new ArgumentException($"{map}: '{v}' is not an integer list separated by {sep}");
            }
            else
            {
                var allowed = Regex.Matches(rest, "'([^']*)'").Select(x => x.Groups[1].Value).ToList();
                if (!allowed.Contains(v))
                    throw new ArgumentException($"{map}: '{v}' not allowed. Use: {string.Join(", ", allowed)}");
            }
        }
    }
    private void CheckRequired()
    {
        using var con = new SqliteConnection(_connStr);
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = $"SELECT map FROM 'oraxen-yml' WHERE argmn = 'N'";

        var missing = new List<string>();
        using var r = cmd.ExecuteReader();
        while (r.Read())
            if (!_lines.Keys.Any(k => k.Map == r.GetString(0))) missing.Add(r.GetString(0));

        if (missing.Count > 0)
            throw new InvalidOperationException("Missing required: " + string.Join(", ", missing));
    }
}
