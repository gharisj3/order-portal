using OrderPortal.Api.Safety;

namespace OrderPortal.Api.Tests;

public class PracticeDatabaseGuardTests
{
    [Fact]
    public void EnsurePracticeDatabase_PracticeName_DoesNotThrow()
    {
        var exception = Record.Exception(() =>
            PracticeDatabaseGuard.EnsurePracticeDatabase(
                "Server=localhost\\SQLEXPRESS;Database=OrderPortal_Training_Test;Trusted_Connection=True;"));

        Assert.Null(exception);
    }

    [Fact]
    public void EnsurePracticeDatabase_NonPracticeName_Throws()
    {
        const string connectionString =
            "Server=localhost\\SQLEXPRESS;Database=SomeOtherDatabase;User Id=secretuser;Password=secretpass;";

        var exception = Assert.Throws<InvalidOperationException>(() =>
            PracticeDatabaseGuard.EnsurePracticeDatabase(connectionString));

        Assert.DoesNotContain(connectionString, exception.Message);
        Assert.DoesNotContain("secretuser", exception.Message);
        Assert.DoesNotContain("secretpass", exception.Message);
        Assert.DoesNotContain("localhost", exception.Message);
    }

    [Fact]
    public void EnsurePracticeDatabase_EmptyName_Throws()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            PracticeDatabaseGuard.EnsurePracticeDatabase("Server=localhost\\SQLEXPRESS;Database=;Trusted_Connection=True;"));

        Assert.Equal("Practice database check failed: no database name was found.", exception.Message);
    }

    [Fact]
    public void EnsurePracticeDatabase_MissingDatabaseKey_Throws()
    {
        var exception = Assert.Throws<InvalidOperationException>(() =>
            PracticeDatabaseGuard.EnsurePracticeDatabase("Server=localhost\\SQLEXPRESS;Trusted_Connection=True;"));

        Assert.Equal("Practice database check failed: no database name was found.", exception.Message);
    }
}
