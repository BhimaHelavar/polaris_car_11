using Car.Domain.Common;
using Car.Evidence.Domain;
using Car.Evidence.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Car.Evidence.Tests.Infrastructure;

public class EvidenceSeederTests(SqliteFixture database) : IClassFixture<SqliteFixture>
{
    [Fact]
    public async Task Seeding_adds_three_attachment_rows_once()
    {
        await using (var write = database.CreateContext())
        {
            foreach (var (id, number) in new[] { (Guid.NewGuid(), "CAR-0005"), (Guid.NewGuid(), "CAR-0007") })
            {
                write.Set<CarRequest>().Add(new CarRequest
                {
                    Id = id,
                    Number = number,
                    Title = "t",
                    Description = "d",
                    Severity = "Minor",
                    InitiatorId = "asha",
                    CreatedAt = new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero),
                });
            }

            await write.SaveChangesAsync();
        }

        for (var run = 0; run < 2; run++)
        {
            await using var db = database.CreateContext();
            await new EvidenceSeeder().SeedAsync(db, CancellationToken.None);
            await db.SaveChangesAsync();
        }

        await using var read = database.CreateContext();
        Assert.Equal(3, await read.Set<Attachment>().CountAsync());
    }
}
