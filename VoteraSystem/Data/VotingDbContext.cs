using Microsoft.EntityFrameworkCore;
using VoteraSystem.Models;

namespace VoteraSystem.Data
{
    public class VotingDbContext:DbContext
    {
        public VotingDbContext(DbContextOptions<VotingDbContext> options):base (options)
                {
                    
                }

        public DbSet<User>Users  { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<vote> Votes { get; set; }
    }
}
