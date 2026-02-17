using EquipoManolo.Models;

namespace EquipoManolo.Services.Interfaces
{
    public interface IRedSocialServices
    {
        Task<List<YoutubeModels>> BuscarVideosAsync(string query);
    }
}
