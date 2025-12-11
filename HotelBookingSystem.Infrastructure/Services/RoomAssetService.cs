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

            if (newStatus == AssetStatus.UnderMaintenance)
            {
                roomAsset.LastMaintenanceDate = DateTimeOffset.UtcNow;
            }

            

            await _context.SaveChangesAsync();

            return MapToDto(roomAsset);
        }

        public async Task<RoomAssetDto> AssignAssetToRoomAsync(int roomId, int assetId)
        {
            
            var transaction = await _context.Database.BeginTransactionAsync();
            RoomAsset roomAsset = null;

            try
            {
                var room = await _context.Rooms.FindAsync(roomId);
                if (room == null) throw new KeyNotFoundException("Room not found");
            
                var asset = await _context.Assets.FindAsync(assetId);
                if (asset == null) throw new KeyNotFoundException("Asset not found");
            
                var currentCount = await _context.RoomAssets
                    .CountAsync(ra => ra.RoomId == roomId && ra.AssetId == assetId);

                switch (asset.AssetName)
                {
                    case "Bed":
                        if (currentCount >= 3)
                            throw new InvalidOperationException("Maximum 3 beds allowed per room");
                        break;
                    case "TV":
                    case "AC":
                    case "Shower":
                        if (currentCount >= 1)
                            throw new InvalidOperationException($"Only 1 {asset.AssetName} allowed per room");
                        break;
                    case "Fan":
                        if (currentCount >= 3)
                            throw new InvalidOperationException("Maximum 3 fans allowed per room");
                        break;
                }
            
            
                roomAsset = new RoomAsset
                {
                    RoomId = roomId,
                    AssetId = assetId,
                    AssetStatus = AssetStatus.Working,
                    LastMaintenanceDate = DateTimeOffset.UtcNow
                };

                _context.RoomAssets.Add(roomAsset);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }

            return MapToDto(roomAsset);
            
        }

        public async Task<List<RoomAssetDto>> GetAssetsByStatus(AssetStatus status)
        {
            
            
            return await _context.RoomAssets
                .AsNoTracking()
                .Where(ra => ra.AssetStatus == status)
                .Select(ra => MapToDto(ra))
                .OrderBy(ra => ra.RoomNumber)
                .ToListAsync();
        }
        
        public async Task RemoveAssetFromRoomAsync(int roomAssetId)
        {
            var roomAsset = await _context.RoomAssets
                .Include(ra => ra.Room)
                .Include(ra => ra.Asset)
                .FirstOrDefaultAsync(ra => ra.RoomAssetId == roomAssetId);

            if (roomAsset == null) throw new KeyNotFoundException("Room asset not found");

            
            var assetId = roomAsset.AssetId;
            var roomId = roomAsset.RoomId;
            var asset = roomAsset.Asset;
            
            var currentCount = await _context.RoomAssets
                .CountAsync(ra => ra.RoomId == roomId && ra.AssetId == assetId);
            
            switch (asset.AssetName)
            {
                case "Bed":
                    if (currentCount <= 1)
                        throw new InvalidOperationException("At least one bed must remain in the room");
                    break;
                case "TV":
                case "AC":
                case "Shower":
                    throw new InvalidOperationException($"Cannot remove the only {roomAsset.Asset.AssetName} from the room");
                case "Fan":
                    if (currentCount <= 1)
                        throw new InvalidOperationException("At least one fan must remain in the room");
                    break;
            }
            
            
            
            _context.RoomAssets.Remove(roomAsset);
            await _context.SaveChangesAsync();
        }

        private RoomAssetDto MapToDto(RoomAsset roomAsset)
        {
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
        
        
    }
}