/*using System.Text.Json;
using log4net;
using System.Reflection;
using System.IO;


namespace BackendTests
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var logRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
            log4net.Config.XmlConfigurator.Configure(logRepository, new FileInfo("log4net.config"));

            var log = LogManager.GetLogger(typeof(Program));
            log.Info("🔧Starting test execution");


            TestBoardFacade ts = new TestBoardFacade();
            Console.WriteLine(ts.CreateBoardShouldFail());
            Console.WriteLine(ts.DeleteBoardShouldFail());

            BoardServiceTests tb = new BoardServiceTests();
            Console.WriteLine(tb.CreateBoardShouldFail());
            Console.WriteLine(tb.CreateBoardShouldFail());

            TestTaskService tts = new TestTaskService();
            Console.WriteLine(tts.AddTaskShouldFail());
            Console.WriteLine(tts.AddTaskShouldPass());
            Console.WriteLine(tts.MoveTaskShouldFail());
            Console.WriteLine(tts.EditTaskShouldFail());
            Console.WriteLine(tts.DeleteTaskShouldFail());

            TestUserBL tu = new TestUserBL();
            Console.WriteLine(tu.TestLoginShouldFail());
            Console.WriteLine(tu.TestLoginShouldPass());

            TestUserFacade tuf = new TestUserFacade();
            Console.WriteLine(tuf.TestLoginShouldPass());
            Console.WriteLine(tuf.TestLoginShouldFail());
            Console.WriteLine(tuf.TestRegisterShouldFail);
            Console.WriteLine(tuf.TestRegisterShouldPass);

            UserServiceTests tus = new UserServiceTests();
            Console.WriteLine(tus.TestRegisterShouldPass());
            Console.WriteLine(tus.TestRegisterShouldFail());
            Console.WriteLine(tus.TestLoginShouldPass());
            Console.WriteLine(tus.TestLoginShouldFail);
        }
    }
}

*/