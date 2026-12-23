using Microsoft.EntityFrameworkCore;

namespace Treasury.Tests.Infrastructure.Persistence.Repositories;

public class AccountRepositoryTests : DatabaseTests
{
    public AccountRepositoryTests(PostgresServer server) : base(server) { }

    [Theory]
    [InlineData("ACC-USD-2", "ACC-ARS-1")]
    [InlineData("ACC-ARS-1", "ACC-USD-2")]
    public async Task GetForTransfer_Should_ReturnEachAccountInItsPlace_WhateverTheirOrder(string sourceId, string targetId)
    {
        var (source, target) = await NewRequest().Accounts.GetForTransfer(sourceId, targetId);

        Assert.Equal(sourceId, source?.Id);
        Assert.Equal(targetId, target?.Id);
    }

    [Fact]
    public async Task GetForTransfer_Should_ReturnNull_ForAnAccountThatDoesNotExist()
    {
        var (source, target) = await NewRequest().Accounts.GetForTransfer("ACC-NONE", "ACC-USD-1");

        Assert.Null(source);
        Assert.NotNull(target);
    }

    [Fact]
    public async Task GetForTransfer_Should_LockTheLowestIdFirst()
    {
        // In a database in use, PostgreSQL reads a small table in the order in which its rows last changed.
        // This leaves ACC-ARS-1 after ACC-USD-2.
        await NewRequest().Context.Database.ExecuteSqlAsync(
            $"""
            UPDATE "Accounts" SET "Status" = "Status" WHERE "Id" = 'ACC-ARS-1';
            ANALYZE "Accounts";
            """, TestToken);
        var holder = NewRequest();
        var waiting = NewRequest();
        await using var holderTransaction = await holder.Context.Database.BeginTransactionAsync(TestToken);
        await holder.Accounts.GetForTransfer("ACC-ARS-1", "ACC-ARS-1");

        await using var waitingTransaction = await waiting.Context.Database.BeginTransactionAsync(TestToken);
        var both = waiting.Accounts.GetForTransfer("ACC-USD-2", "ACC-ARS-1");
        await Task.Delay(300, TestToken);
        var free = await NewRequest().Context.Database
            .SqlQuery<string>($"""SELECT "Id" FROM "Accounts" FOR UPDATE SKIP LOCKED""")
            .ToListAsync(TestToken);
        await holderTransaction.RollbackAsync(TestToken);
        await both;

        // While it waited for the first account, it had not locked the second.
        Assert.Contains("ACC-USD-2", free);
    }
}
