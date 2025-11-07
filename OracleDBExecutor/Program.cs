using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.ManagedDataAccess.Client;
using System.IO;


namespace OracleDBExecutor
{
    static class InfoMessages
    {
        public static string error;
    }

    class Program
    {
        public static void WarningHandler(object src, OracleInfoMessageEventArgs args)
        {
            Console.WriteLine("Source object is: " + src.GetType().Name);
            Console.WriteLine("InfoMessageArgs.Message is " + args.Message);
            Console.WriteLine("InfoMessageArgs.Source is " + args.Source);
            InfoMessages.error = args.Message;
        }

        static void Main(string[] args)
        {

            InfoMessages.error = "";
            OracleConnection con = new OracleConnection();

            Console.WriteLine("Starting");
            string host = args[0];
            Console.WriteLine("Param1:"+ args[0]);
            string service = args[1];
            Console.WriteLine("Param2:" + args[1]);
            string username = args[2];
            Console.WriteLine("Param3:" + args[2]);
            string password = args[3];
            Console.WriteLine("Param4:" + args[3]);
            string path = args[4];
            Console.WriteLine("Param5:" + args[4]);
            //string script = "CREATE PROCEDURE TEST_GIT_CICD IS BEGIN dbms_tput.PUT_LINE('Hello World'); END TEST_GIT_CICD;";
            string script = File.ReadAllText(path);

            Console.WriteLine(script);

            con.ConnectionString = $"user id={username};password={password};data source=//{host}:1521/{service}";
            con.Open();

            OracleCommand command = new OracleCommand(script, con);
            command.Connection.InfoMessage += new OracleInfoMessageEventHandler(WarningHandler);
            try
            {
                command.ExecuteNonQuery();
                Console.WriteLine("ZG1");
                Console.WriteLine("ZG:" + InfoMessages.error);

                if (InfoMessages.error.Contains("ORA-24344"))
                {
                    command.Dispose();
                    con.Dispose();
                    con.Close();
                    throw new ArgumentException("Code 0, Environment Exit");
                }
            }
            catch (OracleException ex)
            {
                Console.WriteLine(ex.Message);
                throw ex;
            }
            command.Dispose();
            con.Dispose();
            con.Close();
        }
    }
}
