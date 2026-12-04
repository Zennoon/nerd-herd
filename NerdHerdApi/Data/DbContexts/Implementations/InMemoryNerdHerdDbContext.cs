using Microsoft.EntityFrameworkCore;
using NerdHerdApi.Data.DbContexts.Interfaces;

namespace NerdHerdApi.Data.DbContexts.Implementations;

public class InMemoryNerdHerdDbContext(DbContextOptions<InMemoryNerdHerdDbContext> options)
    : INerdHerdDbContextBase(options) { }
