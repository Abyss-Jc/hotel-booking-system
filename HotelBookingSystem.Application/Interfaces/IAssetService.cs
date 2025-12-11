using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IAssetService
    {
        Task<List<AssetDto>> GetAllAssetsAsync();
        Task<AssetDto?> GetAssetByIdAsync(int id);
        Task<AssetDto> AddAssetAsync(CreateAssetDto dto);
        Task UpdateAssetAsync(int id, CreateAssetDto dto);
        Task DeleteAssetAsync(int id);
        
    }
}