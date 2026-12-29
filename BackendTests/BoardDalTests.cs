using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;

namespace BackendTests.DalTests
{
    [Collection("KanbanCollection")]
    public class BoardDalTests
    {
        private readonly TestDbFixture _fx;

        public BoardDalTests(TestDbFixture fx)
        {
            _fx = fx;
            _fx.CleanAll();
        }

        [Fact]
        public void InsertAndSelect_Board_ShouldWork()
        {
            var dal = new BoardDalController();
            var board = new BoardDTO("TestBoard", "owner@test.com");
            Assert.True(dal.Insert(board));
            var fetched = dal.Select(board.Id) as BoardDTO;
            Assert.NotNull(fetched);
            Assert.Equal(board.Name, fetched.Name);
            Assert.Equal(board.Owner, fetched.Owner);
        }

        [Fact]
        public void Delete_Board_ShouldRemove()
        {
            var dal = new BoardDalController();
            var board = new BoardDTO("DeleteBoard", "owner@test.com");
            dal.Insert(board);
            Assert.True(dal.Delete(board.Id));
            Assert.Null(dal.Select(board.Id));
        }
    }
}