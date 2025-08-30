

// Enable parallel execution
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

//[assembly: Parallelizable(ParallelScope.Fixtures)]
[assembly: LevelOfParallelism(2)]
namespace ParallelTestingDemo
{

#pragma warning disable NUnit1032 // An IDisposable field/property should be Disposed in a TearDown method
    [TestFixture]
    [Parallelizable(ParallelScope.Children)]
    public class Tests
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            int threadId= Thread.CurrentThread.ManagedThreadId;
            //Console.WriteLine($"Thread id at steup is {threadId}");
            driver = new ChromeDriver();
            Console.WriteLine($"Browser started on Thread: {threadId}");
        }

        /*[Test]
        public void Test1()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test1 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
            Thread.Sleep(3000);
            Console.WriteLine($"Test1 FINISHED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }
        [Test]
        public void Test2()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test2 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
            Thread.Sleep(3000);
            Console.WriteLine($"Test2 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }
        [Test]
        public void Test3()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test3 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
            Thread.Sleep(3000);
            Console.WriteLine($"Test3 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }*/

        [Test]
        public void SeleniumTest1()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test1 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");

            driver.Navigate().GoToUrl("https://www.google.com");
            Thread.Sleep(3000); // Simulate test work

            Console.WriteLine($"Test1 - Title: {driver.Title}");

            

            Console.WriteLine($"Test1 FINISHED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }

        [Test]
        public void SeleniumTest2()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test2 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");

            driver.Navigate().GoToUrl("https://www.youtube.com/");
            Thread.Sleep(3000); // Simulate test work

            Console.WriteLine($"Test2 - Title: {driver.Title}");

            

            Console.WriteLine($"Test2 FINISHED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }

        [Test]
        public void SeleniumTest3()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"Test3 STARTED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");

            driver.Navigate().GoToUrl("https://www.github.com");
            Thread.Sleep(3000); // Simulate test work

            Console.WriteLine($"Test3 - Title: {driver.Title}");

            

            Console.WriteLine($"Test3 FINISHED on Thread: {threadId} at {DateTime.Now:HH:mm:ss}");
        }

        [TearDown]
        public void Wrapup()
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;
            Console.WriteLine($"TearDown running on Thread: {threadId}");
            driver.Quit();
            //driver.Dispose();
        }
    }
}