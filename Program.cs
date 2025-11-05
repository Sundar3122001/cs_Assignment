using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.RegularExpressions;
using HtmlAgilityPack;
using System.Collections.Generic;

class Program
{
    static async System.Threading.Tasks.Task Main()
    {
        string url = "http://ets.aeso.ca/ets_web/ip/Market/Reports/CSDReportServlet";
        string csvFile = "WindData.csv";

        try
        {
            using var httpClient = new HttpClient();
            string html = await httpClient.GetStringAsync(url);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            // 1️⃣ Extract Last Update timestamp
            string lastUpdate = ExtractLastUpdate(doc);

            // 2️⃣ Find the WIND section
            var windTable = FindWindSection(doc);
            if (windTable == null)
            {
                Console.WriteLine("❌ WIND section not found!");
                return;
            }

            // 3️⃣ Extract rows and TNG column values
            var windData = ExtractWindData(windTable, lastUpdate);

            // 4️⃣ Write to CSV
            WriteToCsv(windData, csvFile);

            Console.WriteLine($"Extracted {windData.Count} WIND assets to {csvFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    // ------------------------------------------------------------
    //  Extract "Last Update : ..." timestamp
    // ------------------------------------------------------------
    static string ExtractLastUpdate(HtmlDocument doc)
    {
        if (doc == null || doc.DocumentNode == null)
            return "Unknown";

        // Try to locate the "Last Update" text anywhere in the document
        var node = doc.DocumentNode.SelectSingleNode("//b[contains(text(),'Last Update')]");
        if (node == null)
        {
            // Fallback: Search for "Last Update" in the entire document text
            var preText = doc.DocumentNode.InnerText;
            var fallbackMatch = Regex.Match(preText, @"Last Update\s*:\s*(.+)");
            return fallbackMatch.Success ? fallbackMatch.Groups[1].Value.Trim() : "Unknown";
        }

        // Extract and clean the text from the node
        var text = node.InnerText.Trim();
        var match = Regex.Match(text, @"Last Update\s*:\s*(.+)");
        return match.Success ? match.Groups[1].Value.Trim() : "Unknown";
    }

    // ------------------------------------------------------------
    //  Find the <table> that belongs to the WIND section
    // ------------------------------------------------------------
    static HtmlNode FindWindSection(HtmlDocument doc)
    {
        // Find <th> or <b> that contains “WIND”
        var windHeader = doc.DocumentNode.SelectSingleNode("//th[contains(.,'WIND')] | //b[contains(.,'WIND')]");
        if (windHeader == null) return null;

        // Locate the nearest table following that header
        var table = windHeader.Ancestors("table").FirstOrDefault();
        if (table == null)
        {
            // Try to find a sibling table right after the WIND heading
            var nextTable = windHeader.ParentNode.SelectSingleNode(".//following::table[1]");
            return nextTable;
        }

        return table;
    }

    // ------------------------------------------------------------
    //  Extract WIND data rows (Asset, AssetID, and TNG value)
    // ------------------------------------------------------------
    static List<(string LastUpdate, string Asset, string AssetID, string TNG)> ExtractWindData(HtmlNode table, string lastUpdate)
    {
        var data = new List<(string, string, string, string)>();

        // Select all rows except the header row
        var rows = table.SelectNodes(".//tr[position()>1]");
        if (rows == null) return data;

        foreach (var row in rows)
        {
            var cols = row.SelectNodes(".//td");
            if (cols == null || cols.Count < 3) continue;

            // Column layout: [ASSET] [MC] [TNG] [DCR]
            string assetName = "WIND-" + cols[0].InnerText.Trim(); // Extract ASSET name
            string tng = cols[2].InnerText.Trim(); // Extract TNG value as-is

            // // Debugging: Log raw values
            // Console.WriteLine($"Raw Asset: {assetName}, Raw TNG: {tng}");

            // Skip rows with invalid or total data
            if (string.IsNullOrWhiteSpace(assetName) || assetName.Contains("Total"))
                continue;

            // Extract AssetID and clean Asset name
            string assetId = ExtractAssetID(assetName);
            string asset = RemoveIdFromName(assetName);

            // Add the extracted data to the list
            data.Add((lastUpdate, asset, assetId, tng));
        }

        return data;
    }

    // Helper method to extract AssetID (e.g., "CRR2" from "Castle Rock Ridge 2 (CRR2)")
    static string ExtractAssetID(string assetName)
    {
        var match = Regex.Match(assetName, @"\(([^)]+)\)");
        return match.Success ? match.Groups[1].Value : string.Empty;
    }

    // Helper method to remove AssetID from the Asset name
    static string RemoveIdFromName(string assetName)
    {
        return Regex.Replace(assetName, @"\s*\(.*\)", "").Trim();
    }

    // ------------------------------------------------------------
    //  Clean cell text (trim, remove &nbsp;)
    // ------------------------------------------------------------
    static string Clean(string input)
    {
        return input?.Replace("&nbsp;", " ").Replace("\n", "").Replace("\r", "").Trim() ?? "";
    }

    // ------------------------------------------------------------
    //  Write extracted rows to CSV
    // ------------------------------------------------------------
    static void WriteToCsv(List<(string LastUpdate, string Asset, string AssetID, string TNG)> data, string file)
{
    using var writer = new StreamWriter(file);
    writer.WriteLine("LastUpdate,Asset,AssetID,TotalNetGeneration");
    foreach (var item in data)
    {
        // Skip rows with unwanted data
        if (item.Asset == "WIND-ASSET" || item.TNG == "TNG")
            continue;

        // Format LastUpdate to "yyyy-MM-dd HH:mm:ss"
        string formattedLastUpdate = DateTime.Parse(item.LastUpdate).ToString("yyyy-MM-dd HH:mm:ss");

        // Remove '*' and clean the Asset name
        string cleanedAsset = item.Asset.Replace("*", "").Trim();

        // Write the cleaned and formatted data to the CSV
        writer.WriteLine($"{formattedLastUpdate},{cleanedAsset},{item.AssetID},{item.TNG}");
    }
}
}