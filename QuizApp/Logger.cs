using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace QuizApp
{
    public class Logger
    {
        private static Logger instance;

        private Logger()
        {

        }

        public static Logger Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Logger();
                }

                return instance;
            }
        }

        public void Log(string message)
        {
            string logMessage =
                "[LOG] "
                + DateTime.Now
                + " : "
                + message;

            Console.WriteLine(logMessage);

            File.AppendAllText(
                "log.txt",
                logMessage
                + Environment.NewLine);
        }
    }
}
