import requests
from bs4 import BeautifulSoup

def scrape_quotes():
    base_url = "http://quotes.toscrape.com"
    url = base_url
    all_quotes = []

    while url:
        response = requests.get(url)
        soup = BeautifulSoup(response.text, "html.parser")

        for quote_div in soup.find_all("div", class_="quote"):
            text = quote_div.find("span", class_="text").text
            author = quote_div.find("small", class_="author").text
            tags = [tag.text for tag in quote_div.find("div", class_="tags").find_all("a", class_="tag")]
            all_quotes.append({"text": text, "author": author, "tags": tags})

        next_button = soup.find("li", class_="next")
        if next_button:
            next_page_url = next_button.find("a")["href"]
            url = base_url + next_page_url
        else:
            url = None
    
    return all_quotes

if __name__ == "__main__":
    scraped_quotes = scrape_quotes()
    for quote in scraped_quotes:
        print(f"Quote: {quote['text']}")
        print(f"Author: {quote['author']}")
        print(f"Tags: {', '.join(quote['tags'])}")
        print("---")
