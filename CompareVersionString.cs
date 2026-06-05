using System.Text.RegularExpressions;

static int CompareVersionString(string x, string y)
{
    var regex = new Regex(@"^([0-9\.\*]+).*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    var matchesX = regex.Match(x);
    if (!matchesX.Success) {
        throw new ArgumentException($"Unknown version format: parameter x");
    }
    var matchesY = regex.Match(y);
    if (!matchesY.Success) {
        throw new ArgumentException($"Unknown version format: parameter y");
    }
    var versionX = matchesX.Groups[1].Value;
    var versionY = matchesY.Groups[1].Value;

    var partsX = versionX.Split('.');
    var partsY = versionY.Split('.');
    var partsLength = Math.Max(partsX.Length, partsY.Length);
    for (var index = 0; index < partsLength; index++) {
        if (index >= partsX.Length) {
            return -1;
        }
        if (index >= partsY.Length) {
            return 1;
        }
        if (partsX[index] == "*" || partsY[index] == "*") {
            return 0;
        }
        var partX = int.Parse(partsX[index]);
        var partY = int.Parse(partsY[index]);
        if (partX != partY) {
            return Math.Sign(partX - partY);
        }
    }
    return 0;
}

static string ToSign(int x) {
    return x == 0 ? "=" : x < 0 ? "<" : ">";
}

Console.WriteLine("# Compare a and x");
Console.WriteLine($"1 and 0: {ToSign(CompareVersionString("1", "0"))}");
Console.WriteLine($"1 and 1: {ToSign(CompareVersionString("1", "1"))}");
Console.WriteLine($"1 and 2: {ToSign(CompareVersionString("1", "2"))}"); 
Console.WriteLine($"1 and *: {ToSign(CompareVersionString("1", "*"))}"); 
Console.WriteLine("# Compare a.b and x.y");
Console.WriteLine($"2.1 and 1: {ToSign(CompareVersionString("2.1", "1"))}");
Console.WriteLine($"2.1 and 2: {ToSign(CompareVersionString("2.1", "2"))}");
Console.WriteLine($"2.1 and 3: {ToSign(CompareVersionString("2.1", "3"))}");
Console.WriteLine($"2.1 and 1.*: {ToSign(CompareVersionString("2.1", "1.*"))}");
Console.WriteLine($"2.1 and 2.0: {ToSign(CompareVersionString("2.1", "2.0"))}");
Console.WriteLine($"2.1 and 2.1: {ToSign(CompareVersionString("2.1", "2.1"))}");
Console.WriteLine($"2.1 and 2.2: {ToSign(CompareVersionString("2.1", "2.2"))}");
Console.WriteLine($"2.1 and 2.*: {ToSign(CompareVersionString("2.1", "2.*"))}");
Console.WriteLine($"2.1 and 3.*: {ToSign(CompareVersionString("2.1", "3.*"))}");
Console.WriteLine("# Compare a.b.c and x.y.z");
Console.WriteLine($"3.2.1 and 2: {ToSign(CompareVersionString("3.2.1", "2"))}");
Console.WriteLine($"3.2.1 and 3: {ToSign(CompareVersionString("3.2.1", "3"))}");
Console.WriteLine($"3.2.1 and 4: {ToSign(CompareVersionString("3.2.1", "4"))}");
Console.WriteLine($"3.2.1 and 2.*: {ToSign(CompareVersionString("3.2.1", "2.*"))}");
Console.WriteLine($"3.2.1 and 3.1: {ToSign(CompareVersionString("3.2.1", "3.1"))}");
Console.WriteLine($"3.2.1 and 3.2: {ToSign(CompareVersionString("3.2.1", "3.2"))}");
Console.WriteLine($"3.2.1 and 3.3: {ToSign(CompareVersionString("3.2.1", "3.3"))}");
Console.WriteLine($"3.2.1 and 3.*: {ToSign(CompareVersionString("3.2.1", "3.*"))}");
Console.WriteLine($"3.2.1 and 4.*: {ToSign(CompareVersionString("3.2.1", "4.*"))}");
Console.WriteLine($"3.2.1 and 3.2.0: {ToSign(CompareVersionString("3.2.1", "3.2.0"))}");
Console.WriteLine($"3.2.1 and 3.2.1: {ToSign(CompareVersionString("3.2.1", "3.2.1"))}");
Console.WriteLine($"3.2.1 and 3.2.2: {ToSign(CompareVersionString("3.2.1", "3.2.2"))}");
Console.WriteLine($"3.2.1 and 3.2.*: {ToSign(CompareVersionString("3.2.1", "3.2.*"))}");

Console.WriteLine("# Sort versions");
var vers = new List<string> {
    "0", "1", "2", "3", "4", "100",
    "2.0", "2.1", "2.2",
    "3.1", "3.2", "3.3", "3.10", "3.100",
    "3.2.0", "3.2.1", "3.2.2",
    "3"
};
Console.WriteLine($"Sort src: {string.Join(", ", vers)}");
vers.Sort((x, y) => CompareVersionString(x, y));
Console.WriteLine($"Sort dst: {string.Join(", ", vers)}");

// $ dotnet script CompareVersionString.csx
// # Compare a and x
// 1 and 0: >
// 1 and 1: =
// 1 and 2: <
// 1 and *: =
// # Compare a.b and x.y
// 2.1 and 1: >
// 2.1 and 2: >
// 2.1 and 3: <
// 2.1 and 1.*: >
// 2.1 and 2.0: >
// 2.1 and 2.1: =
// 2.1 and 2.2: <
// 2.1 and 2.*: =
// 2.1 and 3.*: <
// # Compare a.b.c and x.y.z
// 3.2.1 and 2: >
// 3.2.1 and 3: >
// 3.2.1 and 4: <
// 3.2.1 and 2.*: >
// 3.2.1 and 3.1: >
// 3.2.1 and 3.2: >
// 3.2.1 and 3.3: <
// 3.2.1 and 3.*: =
// 3.2.1 and 4.*: <
// 3.2.1 and 3.2.0: >
// 3.2.1 and 3.2.1: =
// 3.2.1 and 3.2.2: <
// 3.2.1 and 3.2.*: =
// # Sort versions
// Sort src: 0, 1, 2, 3, 4, 100, 2.0, 2.1, 2.2, 3.1, 3.2, 3.3, 3.10, 3.100, 3.2.0, 3.2.1, 3.2.2
// Sort dst: 0, 1, 2, 2.0, 2.1, 2.2, 3, 3.1, 3.2, 3.2.0, 3.2.1, 3.2.2, 3.3, 3.10, 3.100, 4, 100
