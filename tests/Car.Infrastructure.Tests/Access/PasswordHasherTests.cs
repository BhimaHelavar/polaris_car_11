using Car.Infrastructure.Access;

namespace Car.Infrastructure.Tests.Access;

public class PasswordHasherTests
{
    private readonly PasswordHasherAdapter _hasher = new(1000);

    [Fact]
    public void Correct_password_verifies()
    {
        Assert.True(_hasher.Verify("secret", _hasher.Hash("secret")));
    }

    [Fact]
    public void Wrong_password_does_not_verify()
    {
        Assert.False(_hasher.Verify("other", _hasher.Hash("secret")));
    }

    [Fact]
    public void Same_password_hashes_differently_each_time()
    {
        Assert.NotEqual(_hasher.Hash("secret"), _hasher.Hash("secret"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("garbage")]
    [InlineData("v1.abc.def.ghi")]
    [InlineData("v1.1000.!!!.???")]
    public void Malformed_hash_is_rejected_not_thrown(string hash)
    {
        Assert.False(_hasher.Verify("secret", hash));
    }

    [Fact]
    public void Dummy_hash_is_a_valid_hash()
    {
        Assert.False(_hasher.Verify("secret", _hasher.DummyHash));
        Assert.Equal(_hasher.DummyHash, _hasher.DummyHash);
    }
}
