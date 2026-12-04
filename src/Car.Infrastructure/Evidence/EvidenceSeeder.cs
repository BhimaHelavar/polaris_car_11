using Car.Application.Abstractions;
using Car.Domain.Common;
using Car.Domain.Evidence;
using Car.Infrastructure.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Car.Infrastructure.Evidence;

/// <summary>Three attachment rows on two CARs. Only the database rows are seeded; no real files are written.</summary>
public sealed class EvidenceSeeder : IDataSeeder
{
    public int Order => 30;

    public async Task SeedAsync(IAppDbContext db, CancellationToken cancellationToken)
    {
        if (await db.Set<Attachment>().AnyAsync(cancellationToken))
        {
            return;
        }

        var cars = await db.Set<CarRequest>()
            .Where(c => c.Number == "CAR-0007" || c.Number == "CAR-0005")
            .ToDictionaryAsync(c => c.Number, cancellationToken);

        if (cars.TryGetValue("CAR-0007", out var seal))
        {
            Add(db, seal, "seal-photo-1.png", "image/png", 412_000, SeedUsers.Asha.Id, 1);
            Add(db, seal, "inspection-sheet.pdf", "application/pdf", 88_000, SeedUsers.Dev.Id, 2);
        }

        if (cars.TryGetValue("CAR-0005", out var plate))
        {
            Add(db, plate, "supplier-email.pdf", "application/pdf", 120_000, SeedUsers.Ravi.Id, 3);
        }
    }

    private static void Add(IAppDbContext db, CarRequest car, string fileName, string contentType, long size, string uploadedBy, int daysAfterCreated)
    {
        db.Set<Attachment>().Add(new Attachment
        {
            Id = Guid.NewGuid(),
            CarId = car.Id,
            FileName = fileName,
            StoredName = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName),
            ContentType = contentType,
            SizeBytes = size,
            UploadedBy = uploadedBy,
            UploadedAt = car.CreatedAt.AddDays(daysAfterCreated),
        });
    }
}
