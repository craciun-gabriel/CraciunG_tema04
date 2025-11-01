using OpenTK;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CraciunG_tema04
{
    /// <summary>
    /// This class provides random values for various types used in the 3D scene.
    /// </summary>
    internal class Randomizer
    {
        // Random number generator instance
        private Random rand;

        // Constants defining ranges for random values
        private const int LOW_INT_VAL = -25;
        private const int HIGH_INT_VAL = 25;
        private const int LOW_COORD_VAL = -50;
        private const int HIGH_COORD_VAL = 50;

        /// <summary>
        /// Constructor.
        /// </summary>
        public Randomizer()
        {
            rand = new Random();
        }

        /// <summary>
        /// Generates a random 3D point within defined coordinate ranges.
        /// </summary>
        /// <returns></returns>
        public Vector3 Random3DPoint() {

            int x = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int y = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);
            int z = rand.Next(LOW_COORD_VAL, HIGH_COORD_VAL);

            return new Vector3(x, y, z);
        }

        /// <summary>
        /// Generates a random color.
        /// </summary>
        /// <returns></returns>
        public Color GetRandomColor()
        {
            int r = rand.Next(0, 256);
            int g = rand.Next(0, 256);
            int b = rand.Next(0, 256);
            return Color.FromArgb(r, g, b);
        }

        /// <summary>
        /// Generates a random integer within defined ranges.
        /// </summary>
        /// <returns></returns>
        public int RandomInt()
        {
            return rand.Next(LOW_INT_VAL, HIGH_INT_VAL);
        }

        /// <summary>
        /// Generates a random integer from 0 to maxval - 1.
        /// </summary>
        /// <param name="maxval"></param>
        /// <returns></returns>
        public int RandomInt(int maxval)
        {
            return rand.Next(maxval);
        }

        /// <summary>
        /// Generates a random integer between minval (inclusive) and maxval (exclusive).
        /// </summary>
        /// <param name="minval"></param>
        /// <param name="maxval"></param>
        /// <returns></returns>
        public int RandomInt(int minval, int maxval)
        {
            return rand.Next(minval, maxval);
        }
    }
}
