using System;
using Microsoft.Owin.Hosting;

namespace Apitest.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string baseAddress = "http://localhost:9000/";

            using (WebApp.Start<Startup>(url: baseAddress))
            {
                Console.WriteLine("API demarree sur " + baseAddress);
                Console.WriteLine("Appuyez sur Entree pour arreter...");
                Console.ReadLine();
            }
        }
    }
}
