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
    public class AssetService : IAssetService
    {
        private readonly AppDbContext _context;

        public AssetService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AssetDto>> GetAllAssetsAsync()
        {
            var assets = await _context.Assets
                .Where(a => a.AssetName != null)
                .OrderBy(a => a.AssetName)
                .ToListAsync();

            return assets.Select(a => new AssetDto
            {
                AssetId = a.AssetId,
                AssetName = a.AssetName,
                Description = a.Description
            }).ToList();
        }
        
        
        public async Task<AssetDto?> GetAssetByIdAsync(int id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null) return null;

            return new AssetDto
            {
                AssetId = asset.AssetId,
                AssetName = asset.AssetName,
                Description = asset.Description
            };
        }

        public async Task<AssetDto> AddAssetAsync(CreateAssetDto dto)
        {
            if (string.IsNullOrEmpty(dto.AssetName))
                throw new Exception("Asset name cannot be empty");
            
            if (await _context.Assets.AnyAsync(a => a.AssetName == dto.AssetName))
                throw new Exception("Asset already exists");
            
            var asset = new Asset
            {
                AssetName = dto.AssetName,
                Description = dto.Description,
                CreatedAt = DateTimeOffset.UtcNow
            };
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            
            return new AssetDto
            {
                AssetId = asset.AssetId,
                AssetName = asset.AssetName,
                Description = asset.Description
            };
        }


        public async Task UpdateAssetAsync(int id, CreateAssetDto dto)
        {
            
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null)
                throw new KeyNotFoundException("Asset not found");
            
            if(await _context.Assets.AnyAsync(a => a.AssetName == dto.AssetName))
                throw new Exception($"Asset '{dto.AssetName}' already exists");
            
            asset.AssetName = dto.AssetName;
            asset.Description = dto.Description;
            await _context.SaveChangesAsync();
            
            
        }
        
        public async Task DeleteAssetAsync(int id)
        {
            var asset = await _context.Assets
                .Include(a => a.RoomAssets)
                .FirstOrDefaultAsync(a => a.AssetId == id);
            if (asset == null)
                throw new KeyNotFoundException("Asset not found");
            
            if (asset.RoomAssets.Any())
                throw new Exception("Cannot delete asset assigned to rooms");
            
            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();
        }
    }
}