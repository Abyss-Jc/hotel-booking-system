using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IAssetService
    {
        Task<List<Asset>> GetAllAssetsAsync();
        Task UpdateAssetStatusAsync(int roomAssetId, AssetStatus newStatus);
    }
}