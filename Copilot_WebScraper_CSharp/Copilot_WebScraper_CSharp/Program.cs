// See https://aka.ms/new-console-template for more information

using HtmlAgilityPack;
using System.Net.Http;

// Scrape quotes from all pages of http://quotes.toscrape.com

// The starting URL for the quotes website
var url = "http://quotes.toscrape.com";

// Create a single HttpClient instance for all requests
using var httpClient = new HttpClient();

// Loop through all pages until there is no "next" page
while (url != null)
{
    // Download the HTML content of the current page
    var html = await httpClient.GetStringAsync(url);

    // Load the HTML into an HtmlDocument for parsing
    var htmlDoc = new HtmlDocument();
    htmlDoc.LoadHtml(html);

    // Select all quote blocks on the page
    var quoteNodes = htmlDoc.DocumentNode.SelectNodes("//div[@class='quote']");

    if (quoteNodes != null)
    {
        // Iterate through each quote block and extract the text and author
        foreach (var quoteNode in quoteNodes)
        {
            var text = quoteNode.SelectSingleNode(".//span[@class='text']")?.InnerText.Trim();
            var author = quoteNode.SelectSingleNode(".//small[@class='author']")?.InnerText.Trim();
            Console.WriteLine($"{text} — {author}");
        }
    }

    // Find the "next" page link, if it exists
    var nextPageNode = htmlDoc.DocumentNode.SelectSingleNode("//li[@class='next']/a");
    if (nextPageNode != null)
    {
        // Get the href attribute for the next page and build the full URL
        var nextPageHref = nextPageNode.GetAttributeValue("href", null);
        url = nextPageHref != null ? $"http://quotes.toscrape.com{nextPageHref}" : null;
    }
    else
    {
        // No more pages to scrape; exit the loop
        url = null;
    }
}