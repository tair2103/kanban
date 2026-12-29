using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace BackendTests.DalTests
{
    [Collection("KanbanCollection")]
    public class BoardUsersDalTests
    {
        private readonly TestDbFixture _fx;

        public BoardUsersDalTests(TestDbFixture fx)
        {
            _fx = fx;
            _fx.CleanAll();
        }

        [Fact]
        public void InsertAndSelect_BoardUser_ShouldWork()
        {
            var boardDal = new BoardDalController();
            var board = new IntroSE.Kanban.Backend.DataAccessLayer.DTOs.BoardDTO("BoardUsersTest", "owner@test.com");
            Assert.True(boardDal.Insert(board));

            var dal = new BoardUsersDalController();
            Assert.True(dal.Insert(board.Id, "member@test.com"));

            var users = dal.SelectUsersByBoardId(board.Id);
            Assert.Contains("member@test.com", users);
        }

        [Fact]
        public void RemoveUser_ShouldWork()
        {
            var boardDal = new BoardDalController();
            var board = new IntroSE.Kanban.Backend.DataAccessLayer.DTOs.BoardDTO("BoardUsersRemove", "owner@test.com");
            boardDal.Insert(board);

            var dal = new BoardUsersDalController();
            dal.Insert(board.Id, "user@test.com");
            Assert.True(dal.RemoveUser(board.Id, "user@test.com"));
        }
    }
}