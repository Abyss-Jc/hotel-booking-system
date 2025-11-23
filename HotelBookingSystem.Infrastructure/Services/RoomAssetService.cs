// HotelBookingSystem.Infrastructure/Services/RoomAssetService.cs
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBookingSystem.Application.DTOs;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class RoomAssetService : IRoomAssetService
    {
        private readonly AppDbContext _context;

        public RoomAssetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<RoomAssetDto>> GetAssetsByRoomAsync(int roomId)
        {
            return await _context.RoomAssets
                .Include(ra => ra.Asset)
                .Include(ra => ra.Room)
                .Where(ra => ra.RoomId == roomId)
                .Select(ra => new RoomAssetDto
                {
                    RoomAssetId = ra.RoomAssetId,
                    RoomId = ra.RoomId,
                    RoomNumber = ra.Room.RoomNumber,
                    AssetId = ra.AssetId,
                    AssetName = ra.Asset.AssetName,
                    AssetStatus = ra.AssetStatus,
                    LastMaintenanceDate = ra.LastMaintenanceDate
                })
                .OrderBy(ra => ra.AssetName)
                .ToListAsync();
        }

        public async Task<RoomAssetDto> UpdateAssetStatusAsync(int roomAssetId, AssetStatus newStatus)
        {
            var roomAsset = await _context.RoomAssets
                .Include(ra => ra.Asset)
                .Include(ra => ra.Room)
                .FirstOrDefaultAsync(ra => ra.RoomAssetId == roomAssetId);

            if (roomAsset == null) throw new KeyNotFoundException("Room asset not found");

            roomAsset.AssetStatus = newStatus;
            roomAsset.LastMaintenanceDate = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();

            return new RoomAssetDto
            {
                RoomAssetId = roomAsset.RoomAssetId,
                RoomId = roomAsset.RoomId,
                RoomNumber = roomAsset.Room.RoomNumber,
                AssetId = roomAsset.AssetId,
                AssetName = roomAsset.Asset.AssetName,
                AssetStatus = roomAsset.AssetStatus,
                LastMaintenanceDate = roomAsset.LastMaintenanceDate
            };
        }

        public async Task AssignAssetToRoomAsync(int roomId, int assetId)
        {
            // Verificar que no exista ya
            if (await _context.RoomAssets.AnyAsync(ra => ra.RoomId == roomId && ra.AssetId == assetId))
                throw new InvalidOperationException("Asset already assigned to this room");

            var roomAsset = new RoomAsset
            {
                RoomId = roomId,
                AssetId = assetId,
                AssetStatus = AssetStatus.Working,
                LastMaintenanceDate = DateTimeOffset.UtcNow
            };

            _context.RoomAssets.Add(roomAsset);
            await _context.SaveChangesAsync();
        }

        public async Task<List<RoomAssetDto>> GetMaintenanceReportAsync(AssetStatus status)
        {
            return await _context.RoomAssets
                .Include(ra => ra.Asset)
                .Include(ra => ra.Room)
                    .ThenInclude(r => r.Floor)
                    .ThenInclude(f => f.Hotel)
                .Where(ra => ra.AssetStatus == status)
                .Select(ra => new RoomAssetDto
                {
                    RoomAssetId = ra.RoomAssetId,
                    RoomId = ra.RoomId,
                    RoomNumber = ra.Room.RoomNumber,
                    AssetId = ra.AssetId,
                    AssetName = ra.Asset.AssetName,
                    AssetStatus = ra.AssetStatus,
                    LastMaintenanceDate = ra.LastMaintenanceDate
                })
                .OrderBy(ra => ra.RoomNumber)
                .ToListAsync();
        }
    }
}