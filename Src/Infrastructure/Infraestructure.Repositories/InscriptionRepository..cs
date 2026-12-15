using Domain.Entity;
using Domain.Interface;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class InscriptionRepository : BaseRepository<Inscription>, IInscriptionRepository
    {
        public InscriptionRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Inscription>> GetByUserId(Guid userId)
        {
            return await _context.Inscriptions
                .Include(i => i.Schedule)
                .Where(i => i.UserId == userId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetByUserIdWithClass(Guid userId)
        {
            return await _context.Inscriptions
                .Include(i => i.Class)
                .Include(i => i.Schedule)
                .Where(i => i.UserId == userId)
                .OrderByDescending(i => i.ClassDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetByScheduleId(Guid scheduleId)
        {
            return await _context.Inscriptions
                .Where(i => i.ScheduleId == scheduleId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetActiveByScheduleWithUser(Guid scheduleId)
        {
            return await _context.Inscriptions
                .Include(i => i.User)
                .Where(i => i.ScheduleId == scheduleId && i.IsActive)
                .OrderBy(i => i.InscriptionDate)
                .ToListAsync();
        }

        public async Task<Inscription?> GetByUserAndSchedule(Guid userId, Guid scheduleId)
        {
            return await _context.Inscriptions
                .Where(i =>
                    i.UserId == userId &&
                    i.ScheduleId == scheduleId &&
                    i.IsActive)
                .OrderByDescending(i => i.InscriptionDate)
                .FirstOrDefaultAsync();
        }

        // NUEVO: Obtener inscripción por usuario, horario y fecha específica
        public async Task<Inscription?> GetByUserScheduleAndDate(Guid userId, Guid scheduleId, DateTime classDate)
        {
            return await _context.Inscriptions
                .Where(i =>
                    i.UserId == userId &&
                    i.ScheduleId == scheduleId &&
                    i.ClassDate.Date == classDate.Date &&
                    i.IsActive)
                .FirstOrDefaultAsync();
        }

        // NUEVO: Obtener inscripciones por horario y fecha específica
        public async Task<IEnumerable<Inscription>> GetByScheduleAndDate(Guid scheduleId, DateTime classDate)
        {
            return await _context.Inscriptions
                .Where(i =>
                    i.ScheduleId == scheduleId &&
                    i.ClassDate.Date == classDate.Date &&
                    i.IsActive)
                .ToListAsync();
        }

        public async Task<bool> ExistsByScheduleId(Guid scheduleId)
        {
            return await _context.Inscriptions.AnyAsync(i =>
                i.ScheduleId == scheduleId &&
                i.IsActive);  // AGREGAR ESTO - Solo activas
        }
        public async Task<int> CountActiveByScheduleId(Guid scheduleId)
        {
            return await _context.Inscriptions.CountAsync(i =>
                i.ScheduleId == scheduleId &&
                i.IsActive);
        }

        public async Task<IEnumerable<Inscription>> GetByClassId(Guid classId)
        {
            return await _context.Inscriptions
                .Where(i => i.ClassId == classId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscription>> GetActiveByClassWithUser(Guid classId)
        {
            return await _context.Inscriptions
                .Include(i => i.User)
                .Where(i => i.ClassId == classId && i.IsActive)
                .ToListAsync();
        }

        public async Task<bool> ExistsByClassId(Guid classId)
        {
            return await _context.Inscriptions.AnyAsync(i =>
                i.ClassId == classId &&
                i.IsActive);
        }

        public async Task<int> CountActiveByClassId(Guid classId)
        {
            return await _context.Inscriptions.CountAsync(i =>
                i.ClassId == classId &&
                i.IsActive);
        }

        public async Task<IEnumerable<Inscription>> GetPastActiveInscriptions(DateTime date)
        {
            return await _context.Inscriptions
                .Include(i => i.Schedule)
                .Where(i => i.IsActive && i.ClassDate < date)
                .ToListAsync();
        }
    }
}