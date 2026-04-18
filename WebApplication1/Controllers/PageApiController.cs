using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/page")]
    public class PageApiController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        // ⚠️ CHÚ Ý: DÁN PAGE ACCESS TOKEN VÀO ĐÂY
        private readonly string _accessToken = "";

        private readonly string _fbGraphUrl = "https://graph.facebook.com/v18.0";

        public PageApiController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet("{pageId}")]
        public async Task<IActionResult> GetPageInfo(string pageId)
        {
            var url = $"{_fbGraphUrl}/{pageId}?fields=id,name,followers_count,fan_count&access_token={_accessToken}";
            var response = await _httpClient.GetAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("{pageId}/posts")]
        public async Task<IActionResult> GetPagePosts(string pageId)
        {
            var url = $"{_fbGraphUrl}/{pageId}/posts?access_token={_accessToken}";
            var response = await _httpClient.GetAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpPost("{pageId}/posts")]
        public async Task<IActionResult> CreatePost(string pageId, [FromBody] PostRequest request)
        {
            var url = $"{_fbGraphUrl}/{pageId}/feed?message={Uri.EscapeDataString(request.Message)}&access_token={_accessToken}";
            var response = await _httpClient.PostAsync(url, null);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpDelete("post/{postId}")]
        public async Task<IActionResult> DeletePost(string postId)
        {
            var url = $"{_fbGraphUrl}/{postId}?access_token={_accessToken}";
            var response = await _httpClient.DeleteAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("{pageId}/insights")]
        public async Task<IActionResult> GetInsights(string pageId)
        {
            var url = $"{_fbGraphUrl}/{pageId}/insights?metric=page_impressions&period=day&access_token={_accessToken}";
            var response = await _httpClient.GetAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("post/{postId}/comments")]
        public async Task<IActionResult> GetComments(string postId)
        {
            var url = $"{_fbGraphUrl}/{postId}/comments?access_token={_accessToken}";
            var response = await _httpClient.GetAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }

        [HttpGet("post/{postId}/likes")]
        public async Task<IActionResult> GetLikes(string postId)
        {
            var url = $"{_fbGraphUrl}/{postId}/likes?access_token={_accessToken}";
            var response = await _httpClient.GetAsync(url);
            return Content(await response.Content.ReadAsStringAsync(), "application/json");
        }
    }

    public class PostRequest
    {
        public string Message { get; set; } = string.Empty;
    }
}