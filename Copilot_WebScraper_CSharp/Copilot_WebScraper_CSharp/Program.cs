// See https://aka.ms/new-console-template for more information

using HtmlAgilityPack;
using System.Net.Http;
using System.Text.Json;

// Scrape quotes from all pages of http://quotes.toscrape.com

// Configuration
const string BASE_URL = "http://quotes.toscrape.com";
const int REQUEST_DELAY_MS = 1000; // 1 second delay between requests to be respectful

// Create a single HttpClient instance for all requests
using var httpClient = new HttpClient();
httpClient.DefaultRequestHeaders.Add("User-Agent", 
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");

var quotes = new List<Quote>();
var url = BASE_URL;
var pageCount = 0;

Console.WriteLine("Starting web scraping...");

// Loop through all pages until there is no "next" page
while (url != null)
{
    try
    {
        pageCount++;
        Console.WriteLine($"Scraping page {pageCount}: {url}");

        // Download the HTML content of the current page
        var html = await httpClient.GetStringAsync(url);

        // Load the HTML into an HtmlDocument for parsing
        var htmlDoc = new HtmlDocument();
        htmlDoc.LoadHtml(html);

        // Select all quote blocks on the page
        var quoteNodes = htmlDoc.DocumentNode.SelectNodes("//div[@class='quote']");

        if (quoteNodes != null)
        {
            // Iterate through each quote block and extract the text, author, and tags
            foreach (var quoteNode in quoteNodes)
            {
                var text = quoteNode.SelectSingleNode(".//span[@class='text']")?.InnerText?.Trim();
                var author = quoteNode.SelectSingleNode(".//small[@class='author']")?.InnerText?.Trim();
                
                // Extract tags
                var tagNodes = quoteNode.SelectNodes(".//div[@class='tags']/a");
                var tags = tagNodes?.Select(tag => tag.InnerText?.Trim()).Where(t => !string.IsNullOrEmpty(t)).ToList() ?? new List<string>();

                if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(author))
                {
                    var quote = new Quote
                    {
                        Text = text,
                        Author = author,
                        Tags = tags
                    };
                    quotes.Add(quote);
                    
                    // Display the quote with tags
                    Console.WriteLine($"\"{text}\" — {author}");
                    if (tags.Any())
                    {
                        Console.WriteLine($"  Tags: {string.Join(", ", tags)}");
                    }
                    Console.WriteLine();
                }
            }
        }

        // Find the "next" page link, if it exists
        var nextPageNode = htmlDoc.DocumentNode.SelectSingleNode("//li[@class='next']/a");
        if (nextPageNode != null)
        {
            // Get the href attribute for the next page and build the full URL
            var nextPageHref = nextPageNode.GetAttributeValue("href", null);
            url = nextPageHref != null ? $"{BASE_URL}{nextPageHref}" : null;
            
            // Add delay between requests to be respectful to the server
            if (url != null)
            {
                await Task.Delay(REQUEST_DELAY_MS);
            }
        }
        else
        {
            // No more pages to scrape; exit the loop
            url = null;
        }
    }
    catch (HttpRequestException ex)
    {
        Console.WriteLine($"Network error on page {pageCount}: {ex.Message}");
        break;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error processing page {pageCount}: {ex.Message}");
        break;
    }
}

// Summary and save results
Console.WriteLine($"Scraping completed! Total quotes scraped: {quotes.Count} from {pageCount} pages.");

// Save to JSON file
try
{
    var jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
    
    var json = JsonSerializer.Serialize(quotes, jsonOptions);
    var fileName = $"quotes_{DateTime.Now:yyyyMMdd_HHmmss}.json";
    await File.WriteAllTextAsync(fileName, json);
    Console.WriteLine($"Quotes saved to: {fileName}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error saving to file: {ex.Message}");
}

// Display statistics
var authorStats = quotes.GroupBy(q => q.Author)
    .Select(g => new { Author = g.Key, Count = g.Count() })
    .OrderByDescending(x => x.Count)
    .Take(5);

Console.WriteLine("\nTop 5 authors by quote count:");
foreach (var stat in authorStats)
{
    Console.WriteLine($"  {stat.Author}: {stat.Count} quotes");
}

// Quote record to represent scraped data
public record Quote
{
    public string Text { get; init; } = string.Empty;
    public string Author { get; init; } = string.Empty;
    public List<string> Tags { get; init; } = new();
}