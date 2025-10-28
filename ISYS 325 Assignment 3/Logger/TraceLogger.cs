namespace ISYS_325_Assignment_3.Logger
{
    internal class TraceLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }
}
