namespace ISYS_325_Assignment_3.Logger
{
    internal class FileLogger : ILogger
    {
        public void Log(string message)
        {
            System.IO.File.AppendAllText(@"C:\CS325\ISYS 325 Assignment 3\log.txt", message + Environment.NewLine);
        }
    }
}
