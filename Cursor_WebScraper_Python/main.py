import requests
from bs4 import BeautifulSoup

def scrape_quotes():
    # Base URL of the website to scrape
    base_url = "http://quotes.toscrape.com"
    url = base_url
    all_quotes = []

    # Loop through all pages until there is no next page
    while url:
        # Send a GET request to the current page
        response = requests.get(url)
        # Parse the HTML content using BeautifulSoup
        soup = BeautifulSoup(response.text, "html.parser")

        # Find all quote blocks on the page
        for quote_div in soup.find_all("div", class_="quote"):
            # Extract the quote text
            text = quote_div.find("span", class_="text").text
            # Extract the author of the quote
            author = quote_div.find("small", class_="author").text
            # Extract all tags associated with the quote
            tags = [tag.text for tag in quote_div.find("div", class_="tags").find_all("a", class_="tag")]
            # Append the quote data as a dictionary to the list
            all_quotes.append({"text": text, "author": author, "tags": tags})

        # Check if there is a 'next' button to go to the next page
        next_button = soup.find("li", class_="next")
        if next_button:
            # Get the URL for the next page
            next_page_url = next_button.find("a")["href"]
            url = base_url + next_page_url
        else:
            # No more pages to scrape
            url = None
    
    # Return the list of all quotes found
    return all_quotes

if __name__ == "__main__":
    # Scrape all quotes from the website
    scraped_quotes = scrape_quotes()
    # Print each quote with its author and tags
    for quote in scraped_quotes:
        print(f"Quote: {quote['text']}")
        print(f"Author: {quote['author']}")
        print(f"Tags: {', '.join(quote['tags'])}")
        print("---")
