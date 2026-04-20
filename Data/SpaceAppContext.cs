using System;
using Microsoft.EntityFrameworkCore;
using SpaceWebApp.Models;

namespace SpaceWebApp;

public class SpaceAppContext(DbContextOptions<SpaceAppContext> options) : DbContext(options)
{
    public DbSet<Rocket> Rockets => Set<Rocket>();
    public DbSet<EngineType> EngineTypes => Set<EngineType>();
}
