using ThreeFatMenContracts.Infrastructure;

namespace ThreeFatMenTests.Infrastructure;

internal class ConfigurationDatabaseTest : IConfigurationDatabase
{
    public string ConnectionString =>
        "Host=127.0.0.1;Port=5432;Database=ThreeFatMen;Username=postgres;Password=psql12;";
}