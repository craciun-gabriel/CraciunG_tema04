using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CraciunG_tema04
{
    /// <summary>
    /// This is the main program class. It contains the entry point of the application. :)
    /// </summary>
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            using (Window3D ex = new Window3D())
            {
                ex.Run(60.0, 0.0);
            }
        }
    }
}
