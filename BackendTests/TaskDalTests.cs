using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;
using System;

namespace BackendTests.DalTests
{
    [Collection("KanbanCollection")]
    public class TaskDalTests
    {
        private readonly TestDbFixture _fx;

        public TaskDalTests(TestDbFixture fx)
        {
            _fx = fx;
            _fx.CleanAll();
        }

        [Fact]
        public void InsertAndSelect_Task_ShouldWork()
        {
            var boardDal = new BoardDalController();
            var board = new BoardDTO("TaskBoard", "owner@test.com");
            boardDal.Insert(board);

            var taskDal = new TaskDalController();
            var task = new TaskDTO(0, DateTime.UtcNow, "Task1", "Desc", DateTime.UtcNow.AddDays(1), "owner@test.com", board.Id, 0);
            Assert.True(taskDal.Insert(task));

            var tasks = taskDal.SelectByBoardId(board.Id);
            Assert.Single(tasks);
            Assert.Equal("Task1", tasks[0].Title);
        }

        [Fact]
        public void UpdateTask_ShouldWork()
        {
            var boardDal = new BoardDalController();
            var board = new BoardDTO("UpdateTaskBoard", "owner@test.com");
            boardDal.Insert(board);

            var taskDal = new TaskDalController();
            var task = new TaskDTO(0, DateTime.UtcNow, "Task2", "Desc", DateTime.UtcNow.AddDays(1), "owner@test.com", board.Id, 0);
            taskDal.Insert(task);

            task.Title = "UpdatedTitle";
            Assert.True(taskDal.Update(task));
        }
    }
}