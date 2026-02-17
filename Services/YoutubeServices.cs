using EquipoManolo.Services.Interfaces;
using EquipoManolo.Models;
using Google.Apis.Services;
using Google.Apis.YouTube.v3;
using Microsoft.Extensions.Options;

namespace EquipoManolo.Services
{
    public class YoutubeServices : IRedSocialServices
    {
        private readonly YoutubeSettings _settings;

        public YoutubeServices(IOptions<YoutubeSettings> settings)
        {
            _settings = settings.Value;
        }
        public async Task<List<YoutubeModels>> BuscarVideosAsync(string query)
        {
            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _settings.ApiKey,
                ApplicationName = "RedSocialYoutube"
            });

            var searchRequest = youtubeService.Search.List("snippet");
            searchRequest.Q = query;
            searchRequest.MaxResults = 5;
            searchRequest.Type = "videos";

            var searchResponse = await searchRequest.ExecuteAsync();
            var videos = searchResponse.Items.Select(item => new YoutubeModels
            {
                Title = item.Snippet.Title,
                Descripcion = item.Snippet.Description,
                Idvideo = item.Id.VideoId,
                Thumbnaiurl = item.Snippet.Thumbnails.Default__.Url
            }).ToList();
            return videos;
        }
    }
}
