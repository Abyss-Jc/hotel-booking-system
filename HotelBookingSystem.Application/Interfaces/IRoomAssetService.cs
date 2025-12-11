using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IRoomAssetService
    {
        Task<List<RoomAssetDto>> GetAssetsByRoomAsync(int roomId);
        Task<RoomAssetDto> UpdateAssetStatusAsync(int roomAssetId, AssetStatus newStatus);
        Task<RoomAssetDto> AssignAssetToRoomAsync(int roomId, int assetId);
        Task<List<RoomAssetDto>> GetAssetsByStatus(AssetStatus status);
        
        Task RemoveAssetFromRoomAsync(int roomAssetId);
    }
}