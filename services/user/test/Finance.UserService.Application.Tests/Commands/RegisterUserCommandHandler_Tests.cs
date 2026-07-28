using Finance.Shared.Exceptions;
using Finance.UserService.Application.Users.Commands;
using Finance.UserService.Domain.Users;
using NSubstitute;
using Shouldly;

namespace Finance.UserService.UnitTests.Commands;

public class RegisterUserCommandHandler_Tests
{
    private readonly IUserRepository _userRepository = Substitute.For<IUserRepository>();
    private readonly IPasswordHasher _passwordHasher = Substitute.For<IPasswordHasher>();
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandler_Tests()
    {
        _handler = new RegisterUserCommandHandler(_userRepository, _passwordHasher);
    }

    [Fact]
    public async Task Should_CreateUserAndReturnResponse_When_NameIsNew()
    {
        _userRepository.ExistsByNameAsync("testLogin", Arg.Any<CancellationToken>()).Returns(false);
        _passwordHasher.Hash("testPassword").Returns("hashedPassword");

        var registerCommand = new RegisterUserCommand
        {
            Name = "testLogin",
            Password = "testPassword"
        };

        var response = await _handler.Handle(registerCommand, CancellationToken.None);

        response.Name.ShouldBe("testLogin");
        await _userRepository.Received(1).AddAsync(
            Arg.Is<User>(user => user!.Name == "testLogin" && user.Password == "hashedPassword"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Should_ThrowConflictException_When_UserAlreadyExists()
    {
        _userRepository.ExistsByNameAsync("testLogin", Arg.Any<CancellationToken>()).Returns(true);

        var registerCommand = new RegisterUserCommand
        {
            Name = "testLogin",
            Password = "testPassword"
        };

        await Should.ThrowAsync<ConflictException>(() =>
            _handler.Handle(registerCommand, CancellationToken.None));

        await _userRepository.DidNotReceive().AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }
}
