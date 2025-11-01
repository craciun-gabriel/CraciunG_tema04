using OpenTK;
using OpenTK.Graphics;
using OpenTK.Graphics.OpenGL;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CraciunG_tema04
{
    /// <summary>
    /// Clasa care defineste un obiect 3D simplu, format dintr-un set de coordonate si o culoare aleatoare
    /// </summary>
    class Objectoid
    {
        private bool visibility;
        private Color col;
        private List<Vector3d> coordList;
        private Randomizer rando;

        private const int GravityOffset = 1;


        /// <summary>
        /// Constructor. Initializarile vor fi aici facute
        /// </summary>
        public Objectoid(bool gravity_status)
        {
            rando = new Randomizer();

            visibility = true;
            col = rando.GetRandomColor();

            coordList = new List<Vector3d>();
            int offset = rando.RandomInt(3,7);  // permite crearea de obiecte de dimensiuni diferite
            int heightOffset = rando.RandomInt(40, 60); // permite plasarea obiectelor la inaltimi diferite
            int radialOffset = rando.RandomInt(5, 15); // permite plasarea obiectelor la distante diferite fata de origine

            coordList.Add(new Vector3d(0 * offset + radialOffset, 0 * offset + heightOffset, 1 * offset + radialOffset));
            coordList.Add(new Vector3d(0 * offset + radialOffset, 0 * offset + heightOffset, 0 * offset + radialOffset));
            coordList.Add(new Vector3d(1 * offset + radialOffset, 0 * offset + heightOffset, 1 * offset + radialOffset));
            coordList.Add(new Vector3d(1 * offset + radialOffset, 0 * offset + heightOffset, 0 * offset + radialOffset));
            coordList.Add(new Vector3d(1 * offset + radialOffset, 1 * offset + heightOffset, 1 * offset + radialOffset));
            coordList.Add(new Vector3d(1 * offset + radialOffset, 1 * offset + heightOffset, 0 * offset + radialOffset));
            coordList.Add(new Vector3d(0 * offset + radialOffset, 1 * offset + heightOffset, 1 * offset + radialOffset));
            coordList.Add(new Vector3d(0 * offset + radialOffset, 1 * offset + heightOffset, 0 * offset + radialOffset));
            coordList.Add(new Vector3d(0 * offset + radialOffset, 0 * offset + heightOffset, 1 * offset + radialOffset));
            coordList.Add(new Vector3d(0 * offset + radialOffset, 0 * offset + heightOffset, 0 * offset + radialOffset));

        }

        public void Draw()
        {
            if (visibility)
            {
                GL.Color3(col);
                GL.Begin(PrimitiveType.QuadStrip);
                foreach (Vector3d v in coordList)
                {
                    GL.Vertex3(v);
                }
                GL.End();
            }
        }

        public void UpdatePosition(bool gravity_status)
        {
            if(visibility && gravity_status && !GroundCollision())
            {
                for (int i = 0; i < coordList.Count; i++)
                {
                    coordList[i] = new Vector3d(coordList[i].X, coordList[i].Y - GravityOffset, coordList[i].Z);
                }
            }
        }

        public bool GroundCollision()
        {
            foreach(Vector3d v in coordList)
            {
                if (v.Y <= 0)
                {
                    return true; 
                }
            }
            return false;
        }

        public void ToggleVisibility()
        {
            visibility = !visibility;
        }


    }
}
