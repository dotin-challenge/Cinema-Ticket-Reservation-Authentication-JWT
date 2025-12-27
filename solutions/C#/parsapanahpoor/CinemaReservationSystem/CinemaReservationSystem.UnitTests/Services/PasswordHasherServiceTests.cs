using FluentAssertions;
using CinemaReservationSystem.Application.Interfaces;
using CinemaReservationSystem.Infrastructure.Services;

namespace CinemaReservationSystem.UnitTests.Services;

public class PasswordHasherServiceTests
{
    private readonly IPasswordHasher _passwordHasher;

    public PasswordHasherServiceTests()
    {
        _passwordHasher = new PasswordHasherService();
    }

    [Fact]
    public void HashPassword_ShouldReturnDifferentHash_ForSamePassword()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hash1 = _passwordHasher.HashPassword(password);
        var hash2 = _passwordHasher.HashPassword(password);

        // Assert
        hash1.Should().NotBeNullOrEmpty();
        hash2.Should().NotBeNullOrEmpty();
        hash1.Should().NotBe(hash2); // BCrypt generates different hashes each time
    }

    [Fact]
    public void VerifyPassword_ShouldReturnTrue_ForCorrectPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var hash = _passwordHasher.HashPassword(password);

        // Act
        var result = _passwordHasher.VerifyPassword(password, hash);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void VerifyPassword_ShouldReturnFalse_ForIncorrectPassword()
    {
        // Arrange
        var password = "TestPassword123!";
        var wrongPassword = "WrongPassword123!";
        var hash = _passwordHasher.HashPassword(password);

        // Act
        var result = _passwordHasher.VerifyPassword(wrongPassword, hash);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void HashPassword_ShouldNotReturnPlainText()
    {
        // Arrange
        var password = "TestPassword123!";

        // Act
        var hash = _passwordHasher.HashPassword(password);

        // Assert
        hash.Should().NotBe(password);
        hash.Should().NotContain(password);
    }
}
