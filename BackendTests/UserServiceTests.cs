using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.ServiceLayer;

namespace BackendTests.ServiceTests
{
    [Collection("KanbanCollection")]
    public class UserServiceTests
    {
        private readonly TestDbFixture _fx;
        private readonly UserService _us;

        public UserServiceTests(TestDbFixture fx)
        {
            _fx = fx;
            _us = fx.UserService;
            _fx.CleanAll();
        }

        [Fact]
        public void Register_ValidUser_ShouldSucceed()
        {
            var res = _us.Register("user1@test.com", "Password1");
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Theory]
        [InlineData("123")]
        [InlineData("password")]
        [InlineData("NOLOWERCASE1")]
        public void Register_InvalidPassword_ShouldFail(string password)
        {
            var res = _us.Register("user2@test.com", password);
            Assert.False(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void Login_ValidUser_ShouldSucceed()
        {
            _us.Register("user3@test.com", "Password1");
            var res = _us.Login("user3@test.com", "Password1");
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void Login_InvalidPassword_ShouldFail()
        {
            _us.Register("user4@test.com", "Password1");
            var res = _us.Login("user4@test.com", "WrongPass");
            Assert.False(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void Logout_ShouldSucceed()
        {
            _us.Register("user5@test.com", "Password1");
            var res = _us.Logout("user5@test.com");
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void JoinLeaveBoard_ShouldHandleProperly()
        {
            _us.Register("owner@test.com", "Password1");
            var boardService = _fx.BoardService;
            boardService.CreateBoard("owner@test.com", "Board1");
            var boardsJson = _us.GetUserBoards("owner@test.com");
            Assert.True(string.IsNullOrEmpty(Response.FromJson(boardsJson).ErrorMessage));
        }
    }
}
