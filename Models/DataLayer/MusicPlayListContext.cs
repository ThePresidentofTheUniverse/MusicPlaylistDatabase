using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace MusicPlaylistDatabase.Models.DataLayer;
//We are using EF core with this project primarily because I feel more comfortable with it than ADO.NET
internal partial class MusicPlayListContext : DbContext
{
    public MusicPlayListContext() { }

    public MusicPlayListContext(DbContextOptions<MusicPlayListContext> options) : base(options) { }

    //The base playlist table
    public DbSet<PlayList> PlayLists { get; set; }

    //Modified the OnConfiguring here, so it is set up properly
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer(ConfigurationManager.ConnectionStrings["MusicPlayListDB"].ConnectionString);
        }
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
//Main table that holds playtlist information will be done with EF Core.
