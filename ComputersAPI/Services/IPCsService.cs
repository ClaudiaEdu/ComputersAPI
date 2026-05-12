using ComputersAPI.DTOs;

namespace ComputersAPI.Services;

public interface IPCsService
{
    Task<IEnumerable<PCDto>> GetAllAsync();
    Task<PCComponentsDto?> GetComponentsAsync(int id);
    Task<PCDto> CreateAsync(UpsertPCDto dto);
    Task<PCDto?> UpdateAsync(int id, UpsertPCDto dto);
    Task<bool> DeleteAsync(int id);
}
