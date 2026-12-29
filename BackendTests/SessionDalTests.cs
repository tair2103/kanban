using Xunit;
using BackendTests.Utilities;
using IntroSE.Kanban.Backend.DataAccessLayer;

namespace BackendTests.DalTests
{
    [Collection("KanbanCollection")]
    public class SessionDalTests
    {
        private readonly TestDbFixture _fx;

        public SessionDalTests(TestDbFixture fx)
        {
            _fx = fx;
            _fx.CleanAll();
        }

        [Fact]
        public void SetAndRead_LoginState_ShouldWork()
        {
            var dal = new SessionDalController();
            string email = "session@test.com";
            dal.SetLoginStatus(email, true);
            Assert.True(dal.IsLoggedIn(email));

            dal.SetLoginStatus(email, false);
            Assert.False(dal.IsLoggedIn(email));
        }

        [Fact]
        public void SetLoginStatus_NewUser_ShouldCreateEntry()
        {
            var dal = new SessionDalController();
            string email = "newsession@test.com";
            dal.SetLoginStatus(email, true);
            Assert.True(dal.IsLoggedIn(email));
        }
    }
}