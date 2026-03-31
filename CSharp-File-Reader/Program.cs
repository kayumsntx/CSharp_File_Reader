using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_File_Reader
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            try
            {
                ManualClosing();
                GCClosing();
                UsingBlock();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadLine();
            }

        }

        
        
        
        private static void ManualClosing()
        {
            try
            {
                FileStream fs = new FileStream("Reader.txt", FileMode.Open);
                StreamReader reader = new StreamReader(fs);
                string line = "";
                int lineNo = 0;
                do
                {
                    line = reader.ReadLine();
                    if (line != null)
                    {
                        Console.WriteLine("{0}:{1}", lineNo, line);
                        lineNo++;
                    }
                }
                while (line != null);
                reader.Close();
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadLine();
            }

        
        }
        private static void GCClosing()
        {
            try
            {
                FileStream fs = new FileStream("Reader.txt", FileMode.Open);
                using (StreamReader reader = new StreamReader(fs))
                {
                    string line = "";
                    int lineNo = 0;

                    do
                    {

                        line = reader.ReadLine();

                        if (line != null)
                        {
                            Console.WriteLine("{0}:{1}", lineNo, line);
                            lineNo++;
                        }
                    }
                    while (line != null);
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.ReadLine();
            }
        }

        private static void UsingBlock()
        {
            try
            {
                using (FileStream fs = new FileStream("Reader.txt", FileMode.Open))
                {
                    using (StreamReader reader = new StreamReader(fs))
                    {
                        string line = "";
                        int lineNo = 0;
                        do
                        {
                            line = reader.ReadLine();
                            if (line != null)
                            {
                                Console.WriteLine("{0}:{1}", lineNo, line);
                                lineNo++;
                            }
                        }
                        while (line != null);
                    }
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine();
            }
        }

    }
}
