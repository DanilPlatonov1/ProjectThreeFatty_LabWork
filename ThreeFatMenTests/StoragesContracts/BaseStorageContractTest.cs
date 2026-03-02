using ThreeFatMenDatabase;
using ThreeFatMenTests.Infrastructure;

namespace ThreeFatMenTests.StoragesContracts;

internal abstract class BaseStorageContractTest
{
    protected ThreeFatMenDbContext DbContext { get; private set; }

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        DbContext = new ThreeFatMenDbContext(new ConfigurationDatabaseTest());
        DbContext.Database.EnsureDeleted();
        DbContext.Database.EnsureCreated();
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        DbContext.Database.EnsureDeleted();
        DbContext.Dispose();
    }
}