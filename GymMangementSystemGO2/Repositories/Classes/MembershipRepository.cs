using GymManagement.Repositories.Interfaces;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagement.Repositories.Classes
{
    public class MembershipRepository : IMembershipRepository
    {
        private readonly GymDbContext _dbContext;

        public MembershipRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default)
        {
            return await _dbContext.Membership.AnyAsync(predicate, ct);
        }
    }
}
