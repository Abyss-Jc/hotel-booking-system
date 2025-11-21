using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HotelBookingSystem.Application.Interfaces;
using HotelBookingSystem.Domain.Entities;
using HotelBookingSystem.Domain.Enums;
using HotelBookingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HotelBookingSystem.Infrastructure.Services
{
    public class AssetService : IAssetService
    {
        private readonly AppDbContext _context;

        public AssetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Asset>> GetAllAssetsAsync()
        {
            return await _context.Assets
                .Where(a => a.AssetName != null)
                .OrderBy(a => a.AssetName)
                .ToListAsync();
        }

        public async Task UpdateAssetStatusAsync(int roomAssetId, AssetStatus newStatus)
        {
            var roomAsset = await _context.RoomAssets
                .Include(ra => ra.Asset)
                .FirstOrDefaultAsync(ra => ra.RoomAssetId == roomAssetId);

            if (roomAsset == null)
                throw new KeyNotFoundException("Room asset not found");

            roomAsset.AssetStatus = newStatus;
            roomAsset.LastMaintenanceDate = DateTimeOffset.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}