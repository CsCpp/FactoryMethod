using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var twitter = new TwitterMessanger("Tramp", "1234");
            var twit = twitter.CreateMessage("pipu na pupu", "Tramp", "pipa");
            twit.Send();
        }
    }
}
