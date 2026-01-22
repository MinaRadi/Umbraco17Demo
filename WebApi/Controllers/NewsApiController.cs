using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Umbraco.Cms.Api.Common.Attributes;
using Umbraco.Cms.Core.Models;
using Umbraco.Cms.Core.Services;
using Umbraco.Cms.Web.Common.Authorization;
using WebApi.Models;

namespace WebApi.Controllers
{
    [MapToApi("news-api-v1")]
    [Route("api/[controller]")]
    [ApiController]
    public class NewsApiController : ControllerBase
    {
        private readonly IContentService _contentService;
        private readonly IContentTypeService _contentTypeService;

        public NewsApiController(IContentService contentService, IContentTypeService contentTypeService)
        {
            _contentService = contentService;
            _contentTypeService = contentTypeService;
        }

        [HttpGet("getTest")]
        public IActionResult Get()
        {
            return Ok(new { message = "NewsApi is working" });
        }

        [HttpPost("CreateNews")]
        public IActionResult CreateNews(NewsDto newsDto)
        {
            if (string.IsNullOrWhiteSpace(newsDto.TitleEn) && string.IsNullOrWhiteSpace(newsDto.TitleAr))
                return BadRequest(new { Message = "At least one title (English or Arabic) is required" });

            var contentName = newsDto.NameEn ?? newsDto.TitleEn ?? newsDto.NameAr ?? newsDto.TitleAr;
            var parentId = GetNewsListParentId();

            var news = _contentService.Create(contentName!, parentId, "newsItem");

            SetCultureValues(news, "en-US", newsDto.NameEn ?? contentName, newsDto.TitleEn, newsDto.DescriptionEn);
            SetCultureValues(news, "ar", newsDto.NameAr ?? contentName, newsDto.TitleAr, newsDto.DescriptionAr);

            _contentService.Save(news);
            _contentService.Publish(news, GetCultures(newsDto));

            return Ok(new
            {
                Message = "News created successfully",
                Id = news.Id,
                Key = news.Key
            });
        }

        private int GetNewsListParentId()
        {
            var newsListType = _contentTypeService.Get("newsList");
            if (newsListType == null) return -1;

            var newsListPage = _contentService.GetPagedOfType(newsListType.Id, 0, 1, out _, null).FirstOrDefault();
            return newsListPage?.Id ?? -1;
        }

        private void SetCultureValues(IContent content, string culture, string? name, string? title, string? description)
        {
            if (string.IsNullOrWhiteSpace(title) && string.IsNullOrWhiteSpace(description)) return;

            content.SetCultureName(name!, culture);

            if (!string.IsNullOrWhiteSpace(title))
                content.SetValue("title", title, culture);

            if (!string.IsNullOrWhiteSpace(description))
                content.SetValue("description", description, culture);
        }

        private string[] GetCultures(NewsDto dto)
        {
            var cultures = new List<string>();

            if (!string.IsNullOrWhiteSpace(dto.TitleEn) || !string.IsNullOrWhiteSpace(dto.DescriptionEn))
                cultures.Add("en-US");

            if (!string.IsNullOrWhiteSpace(dto.TitleAr) || !string.IsNullOrWhiteSpace(dto.DescriptionAr))
                cultures.Add("ar");

            return cultures.Count > 0 ? cultures.ToArray() : ["*"];
        }
    }
}
