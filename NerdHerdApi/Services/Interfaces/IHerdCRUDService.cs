using NerdHerdApi.Data.DTOs.Herd;
using NerdHerdApi.Shared;

namespace NerdHerdApi.Services.Interfaces;

public interface IHerdCRUDService
{
    // Read services
    Task<Result<List<HerdNerdDTO>>> GetMyHerdsAsync(string q = "", int page = 0, int pageSize = 10);
    Task<Result<List<HerdDTO>>> GetHerdsAsync(string q = "", int page = 1, int pageSize = 10);
    Task<Result<List<HerdDTO>>> GetHerdsByFieldsAsync(List<int> fieldIds, int page = 1, int pageSize = 10);
    Task<Result<HerdDTO>> GetHerdByIdAsync(int herdId);
    Task<Result<HerdDTO>> GetHerdByNameAsync(string name);
    Task<Result<string?>> GetHerdRules(int herdId);


    // Create services
    Task<Result<HerdDTO>> CreateHerdAsync(HerdCreationOrUpdateDTO dto);

    // Update services
    Task<Result<HerdDTO>> UpdateHerdAsync(int id, HerdCreationOrUpdateDTO dto);
}