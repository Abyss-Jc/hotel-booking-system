using System.Collections.Generic;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Domain.Enums;

namespace HotelBookingSystem.Application.Interfaces
{
    public interface IRoomAssetService
    {
        Task<List<RoomAssetDto>> GetAssetsByRoomAsync(int roomId);
        Task<RoomAssetDto> UpdateAssetStatusAsync(int roomAssetId, Domain.Enums.AssetStatus newStatus);
        Task AssignAssetToRoomAsync(int roomId, int assetId);
        Task<List<RoomAssetDto>> GetMaintenanceReportAsync(AssetStatus status);
    }
}