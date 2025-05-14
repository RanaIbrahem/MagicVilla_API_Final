using Magic_Villa_Web.Models.DTO;

namespace Magic_Villa_Web.Services.IServices
{
    public interface IVillaService
    {
        Task<T> GetAllAsync<T>();
        Task<T> GetAsync<T>(int id);
        Task<T> CreateAsync<T>(VillaCreateDTO createDTO);
        Task<T> UpdateAsync<T>(VillaUpdateDTO updateDTO);
        Task<T> DeleteAsync<T>(int id);
    }
}
