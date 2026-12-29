using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.ServiceLayer;
using System;

namespace BackendTests.ServiceTests
{
    [Collection("KanbanCollection")]
    public class BoardServiceTests
    {
        private readonly TestDbFixture _fx;
        private readonly BoardService _bs;
        private readonly UserService _us;

        public BoardServiceTests(TestDbFixture fx)
        {
            _fx = fx;
            _bs = fx.BoardService;
            _us = fx.UserService;
            _fx.CleanAll();
        }

        private string RegisterAndCreateBoard(string email, string boardName)
        {
            _us.Register(email, "Password1");
            return _bs.CreateBoard(email, boardName);
        }

        [Fact]
        public void CreateBoard_Valid_ShouldSucceed()
        {
            var res = RegisterAndCreateBoard("boarduser1@test.com", "Board1");
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void CreateBoard_Duplicate_ShouldFail()
        {
            var email = "boarduser2@test.com";
            _us.Register(email, "Password1");
            _bs.CreateBoard(email, "Board1");
            var res = _bs.CreateBoard(email, "Board1");
            Assert.False(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void AddTask_Valid_ShouldSucceed()
        {
            var email = "boarduser3@test.com";
            var board = "Board1";
            RegisterAndCreateBoard(email, board);
            var res = _bs.AddTask(email, board, "Task1", "Description", DateTime.UtcNow.AddDays(1));
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void AddTask_InvalidDueDate_ShouldFail()
        {
            var email = "boarduser4@test.com";
            var board = "Board1";
            RegisterAndCreateBoard(email, board);
            var res = _bs.AddTask(email, board, "Task1", "Description", DateTime.UtcNow.AddDays(-1));
            Assert.False(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void DeleteBoard_Valid_ShouldSucceed()
        {
            var email = "boarduser5@test.com";
            var board = "Board1";
            RegisterAndCreateBoard(email, board);
            var res = _bs.DeleteBoard(email, board);
            Assert.True(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }

        [Fact]
        public void AssignTask_InvalidUser_ShouldFail()
        {
            var email = "boarduser6@test.com";
            var board = "Board1";
            RegisterAndCreateBoard(email, board);
            var add = _bs.AddTask(email, board, "Task1", "Description", DateTime.UtcNow.AddDays(1));
            var taskId = Response.FromJson(add).ReturnValue?.ToString();
            var res = _bs.AssignTask(email, board, 0, int.Parse(taskId ?? "0"), "invalid@test.com");
            Assert.False(string.IsNullOrEmpty(Response.FromJson(res).ErrorMessage));
        }
    }
}