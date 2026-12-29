using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.DataAccessLayer;
using IntroSE.Kanban.Backend.DataAccessLayer.DTOs;

namespace BackendTests.DalTests
{
    [Collection("KanbanCollection")]
    public class UserDalTests
    {
        private readonly TestDbFixture _fx;

        public UserDalTests(TestDbFixture fx)
        {
            _fx = fx;
            _fx.CleanAll();
        }

        [Fact]
        public void InsertAndSelect_User_ShouldWork()
        {
            var dal = new UserDalController();
            var user = new UserDTO(0, "daluser@test.com", "Password1");
            Assert.True(dal.Insert(user));
            var fetched = dal.SelectByEmail(user.Email);
            Assert.NotNull(fetched);
            Assert.Equal(user.Email, fetched.Email);
        }

        [Fact]
        public void Insert_Duplicate_ShouldFail()
        {
            var dal = new UserDalController();
            var user = new UserDTO(0, "daluser2@test.com", "Password1");
            Assert.True(dal.Insert(user));
            var duplicate = new UserDTO(0, "daluser2@test.com", "Password1");
            Assert.False(dal.Insert(duplicate));
        }
    }
}