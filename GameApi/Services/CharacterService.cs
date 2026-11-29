using GameApi.Data;
using GameApi.DTOs;
using GameApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GameApi.Services;

public class CharacterService
{
    private readonly AppDbContext _db;

    public CharacterService(AppDbContext db) => _db = db;

    public async Task<List<CharacterResponse>> GetMineAsync(int accountId) =>
        await _db.Characters
            .Where(c => c.AccountId == accountId)
            .OrderBy(c => c.Id)
            .Select(c => CharacterResponse.From(c))
            .ToListAsync();

    public async Task<CharacterResponse?> CreateAsync(int accountId, CreateCharacterRequest request)
    {
        var character = new Character
        {
            Name = request.Name,
            Class = request.Class,
            AccountId = accountId,
            CreatedAt = DateTime.UtcNow
        };
        _db.Characters.Add(character);
        await _db.SaveChangesAsync();
        return CharacterResponse.From(character);
    }

    public async Task<CharacterResponse?> UpdateAsync(int accountId, int id, UpdateCharacterRequest request)
    {
        var character = await _db.Characters.FindAsync(id);
        if (character is null || character.AccountId != accountId)
            return null;

        character.Name = request.Name;
        character.Class = request.Class;
        character.Level = request.Level!.Value;
        character.Hp = request.Hp!.Value;
        await _db.SaveChangesAsync();
        return CharacterResponse.From(character);
    }

    public async Task<bool> DeleteAsync(int accountId, int id)
    {
        var character = await _db.Characters.FindAsync(id);
        if (character is null || character.AccountId != accountId)
            return false;

        _db.Characters.Remove(character);
        await _db.SaveChangesAsync();
        return true;
    }
}
