using System.Text;
using System.Text.Json;

namespace CS392Midterm.Services;

public class AIService
{
    private readonly HttpClient _httpClient;
    private readonly ProductService _productService;
    private readonly IConfiguration _config;

    public AIService(HttpClient httpClient, ProductService productService, IConfiguration config)
    {
        _httpClient = httpClient;
        _productService = productService;
        _config = config;
    }

    public async Task<string> AskQuestionAsync(string question)
    {
        var products = _productService.GetAll();

        var productData = string.Join("\n", products.Select(product =>
            $"- Product ID: {product.ProductId}, Name: {product.Name}, SKU: {product.Sku}, " +
            $"Category: {product.Category}, Price: ${product.Price}, In Stock: {product.InStock}, Quantity: {product.Quantity}"
        ));

        var prompt = $"""
        You are Bobby's Marketplace AI product assistant.

        Use ONLY the MongoDB product data below to answer the user's question.
        Do not make up products that are not listed.
        If the answer cannot be found in the data, say the information is not available in the database.

        MongoDB Product Data:
        {productData}

        User Question:
        {question}
        """;

        var baseUrl = _config["AISettings:BaseUrl"];
        var model = _config["AISettings:Model"];
        var apiKey = _config["AISettings:ApiKey"];

        var requestBody = new
        {
            contents = new[]
            {
                new
                {
                    parts = new[]
                    {
                        new { text = prompt }
                    }
                }
            }
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var url = $"{baseUrl}models/{model}:generateContent?key={apiKey}";

        var response = await _httpClient.PostAsync(url, content);
        var responseText = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            return "AI service error: " + responseText;
        }

        using var document = JsonDocument.Parse(responseText);

        return document.RootElement
            .GetProperty("candidates")[0]
            .GetProperty("content")
            .GetProperty("parts")[0]
            .GetProperty("text")
            .GetString() ?? "No response generated.";
    }
}