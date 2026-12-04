using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Data.DbContexts.Interfaces;

namespace NerdHerdApi.Data.DbContexts.Implementations;

public class PostgresNerdHerdDbContext(DbContextOptions<PostgresNerdHerdDbContext> options)
    : INerdHerdDbContextBase(options) { }
