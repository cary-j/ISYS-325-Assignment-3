namespace ISYS_325_Assignment_3.Logger
{
    internal class MessageBoxLogger : ILogger
    {
        public void Log(string message)
        {
            MessageBox.Show(message);
        }
    }
}
