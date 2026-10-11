using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace WallyWombatsAdmin.Controllers;

public class PhotosController : Controller
{
    private readonly IHttpClientFactory _http;
    private readonly IConfiguration _config;

    public PhotosController(IHttpClientFactory http, IConfiguration config)
    {
        _http = http;
        _config = config;
    }

    public async Task<IActionResult> Index(string? folder)
    {
        folder = string.IsNullOrWhiteSpace(folder) ? "locations/henderson" : folder;
        ViewData["Folder"] = folder;
        ViewData["Files"] = await ListFiles(folder);
        ViewData["PublicSite"] = _config["PublicSite:BaseUrl"];
        return View();
    }

    [HttpPost]
    [RequestSizeLimit(20_000_000)]
    public async Task<IActionResult> Upload(string folder, IFormFile? file, bool asCard)
    {
        if (file == null || file.Length == 0)
        {
            TempData["Saved"] = "Choose a picture first.";
            return RedirectToAction(nameof(Index), new { folder });
        }

        var baseUrl = _config["PublicSite:BaseUrl"];
        var key = _config["PublicSite:UploadKey"];
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key))
        {
            TempData["Saved"] = "The public site address or upload key is missing.";
            return RedirectToAction(nameof(Index), new { folder });
        }

        using var form = new MultipartFormDataContent();
        var stream = file.OpenReadStream();
        var part = new StreamContent(stream);
        part.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);
        form.Add(part, "file", file.FileName);
        form.Add(new StringContent(folder), "folder");
        if (asCard) form.Add(new StringContent("card.jpg"), "saveAs");

        var request = new HttpRequestMessage(HttpMethod.Post, baseUrl.TrimEnd('/') + "/api/media") { Content = form };
        request.Headers.TryAddWithoutValidation("X-Upload-Key", key);
        try
        {
            var client = _http.CreateClient("public");
            var response = await client.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();
            TempData["Saved"] = response.IsSuccessStatusCode
                ? "Picture saved on the public site."
                : "The public site did not take the picture. " + body;
        }
        catch (Exception ex)
        {
            TempData["Saved"] = "Could not reach the public site. " + ex.Message;
        }

        return RedirectToAction(nameof(Index), new { folder });
    }

    private async Task<List<string>> ListFiles(string folder)
    {
        var baseUrl = _config["PublicSite:BaseUrl"];
        var key = _config["PublicSite:UploadKey"];
        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key)) return new List<string>();
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, baseUrl.TrimEnd('/') + "/api/media?folder=" + Uri.EscapeDataString(folder));
            request.Headers.TryAddWithoutValidation("X-Upload-Key", key);
            var client = _http.CreateClient("public");
            var response = await client.SendAsync(request);
            if (!response.IsSuccessStatusCode) return new List<string>();
            return await response.Content.ReadFromJsonAsync<List<string>>() ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}
