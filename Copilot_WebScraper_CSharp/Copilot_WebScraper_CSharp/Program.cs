// See https://aka.ms/new-console-template for more information

using HtmlAgilityPack;
using System.Net.Http;

// Scrape quotes from http://quotes.toscrape.com and the next page

var url = "http://quotes.toscrape.com";
using var httpClient = new HttpClient();

for (int i = 0; i < 2 && url != null; i++)
{
    var html = await httpClient.GetStringAsync(url);

    var htmlDoc = new HtmlDocument();
    htmlDoc.LoadHtml(html);

    var quoteNodes = htmlDoc.DocumentNode.SelectNodes("//div[@class='quote']");

    foreach (var quoteNode in quoteNodes)
    {
        var text = quoteNode.SelectSingleNode(".//span[@class='text']")?.InnerText.Trim();
        var author = quoteNode.SelectSingleNode(".//small[@class='author']")?.InnerText.Trim();
        Console.WriteLine($"{text} — {author}");
    }

    var nextPageNode = htmlDoc.DocumentNode.SelectSingleNode("//li[@class='next']/a");
    if (nextPageNode != null)
    {
        var nextPageHref = nextPageNode.GetAttributeValue("href", null);
        url = nextPageHref != null ? $"http://quotes.toscrape.com{nextPageHref}" : null;
    }
    else
    {
        url = null;
    }
}