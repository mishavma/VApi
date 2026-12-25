
using Microsoft.EntityFrameworkCore;
using ValeraApi.Data;
using ValeraApi.Models;

namespace ValeraApi.Services;

public class ValeraService
{
    private readonly AppDbContext _context;

    public ValeraService(AppDbContext context)
    {
        _context = context;
    }

    // Получить всех Валер (для Admin).
    public async Task<List<Valera>> GetAllAsync(string? search = null)
    {
        var query = _context.Valeras.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v => v.Name.Contains(search));

        return await query.ToListAsync();
    }

    // Получить только своих Валер (для User).
    public async Task<List<Valera>> GetMyAsync(
        int userId, string? search = null)
    {
        var query = _context.Valeras
            .Where(v => v.UserId == userId);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(v => v.Name.Contains(search));

        return await query.ToListAsync();
    }

    // Получить Валеру по ID с проверкой владельца.
    public async Task<Valera?> GetValeraAsync(
        int id, int userId, bool isAdmin)
    {
        var query = _context.Valeras.Where(v => v.Id == id);

        if (!isAdmin)
            query = query.Where(v => v.UserId == userId);

        return await query.FirstOrDefaultAsync();
    }

    // Создать Валеру и назначить владельца.
    public async Task<Valera> CreateValeraAsync(
        Valera valera, int userId)
    {
        valera.UserId = userId;

        _context.Valeras.Add(valera);
        await _context.SaveChangesAsync();

        return valera;
    }

    // Выполнить действие с проверкой владельца.
    public async Task<Valera?> PerformActionAsync(
        int id, string action, int userId, bool isAdmin)
    {
        var valera = await GetValeraAsync(id, userId, isAdmin);

        if (valera == null)
            return null;

        switch (action.ToLowerInvariant())
        {
            case "work":
                if (!valera.GoToWork())
                    throw new InvalidOperationException(
                        "Валера слишком уставший или пьяный для работы.");
                break;

            case "nature":
                valera.ContemplateNature();
                break;

            case "wine":
                valera.DrinkWineAndWatchSeries();
                break;

            case "bar":
                valera.GoToBar();
                break;

            case "marginals":
                valera.DrinkWithMarginals();
                break;

            case "sing":
                valera.SingInSubway();
                break;

            case "sleep":
                valera.Sleep();
                break;

            default:
                throw new ArgumentException("Неизвестное действие.");
        }

        await _context.SaveChangesAsync();
        return valera;
    }

    // Удалить Валеру (доступ будет только у Admin).
    public async Task<bool> DeleteValeraAsync(int id)
    {
        var valera = await _context.Valeras.FindAsync(id);

        if (valera == null)
            return false;

        _context.Valeras.Remove(valera);
        await _context.SaveChangesAsync();

        return true;
    }
}
