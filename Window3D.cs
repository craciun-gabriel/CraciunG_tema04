using OpenTK;
using OpenTK.Graphics.OpenGL;
using System.Drawing;
using System;
using OpenTK.Graphics;
using OpenTK.Input;
using System.Collections.Generic;
using System.Threading;
namespace CraciunG_tema04
{
    /// <summary>
    /// This is the main window class. Here goes the main loop of the application.
    /// </summary>
    class Window3D : GameWindow
    {

        private KeyboardState previousKeyboardState;
        private MouseState previousMouseState;
        private readonly Randomizer rando;
        private readonly Axes ax;
        private readonly Grid grid;
        private readonly Camera3DIsometric cam;

        // default background color
        private readonly Color DEFAULTT_BCK_COLOR = Color.Gray;

        private List<Objectoid> obiecte = new List<Objectoid>();
        private bool gravity_status = true;



        /// <summary>
        /// Constructor. Here goes all the initializations.
        /// </summary>
        public Window3D() : base (1280,768, new GraphicsMode(32, 24, 0, 4))
        {
            VSync = VSyncMode.On;

            //inits
            rando = new Randomizer();
            ax = new Axes();
            grid = new Grid();
            cam = new Camera3DIsometric();

            obiecte = new List<Objectoid>();


            displayHelp();

        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            GL.ClearColor(DEFAULTT_BCK_COLOR);

            GL.Enable(EnableCap.DepthTest);
            GL.DepthFunc(DepthFunction.Less);

            GL.Hint(HintTarget.PointSmoothHint, HintMode.Nicest);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            // set clear color
            GL.ClearColor(DEFAULTT_BCK_COLOR);

            // set viewport
            GL.Viewport(0,0,this.Width, this.Height);


            // set prespective
            Matrix4 projection = Matrix4.CreatePerspectiveFieldOfView(MathHelper.PiOver4, (float)Width / (float)Height, 1.0f,512);
            GL.MatrixMode(MatrixMode.Projection);
            GL.LoadMatrix(ref projection);


            cam.SetCamera();
        }

        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);

            //Cod logica

            KeyboardState thisKeyboard = Keyboard.GetState();
            MouseState thisMouse = Mouse.GetState();

            if(thisKeyboard.IsKeyDown(Key.Escape))
            {
                Exit();
            }

            if(thisKeyboard.IsKeyDown(Key.H) && !previousKeyboardState[Key.H])
            {
                displayHelp();
            }

            if(thisKeyboard.IsKeyDown(Key.B) && !previousKeyboardState[Key.B])
            {
                GL.ClearColor(rando.GetRandomColor());
            }

            if (thisKeyboard.IsKeyDown(Key.R) && !previousKeyboardState[Key.R])
            {
                GL.ClearColor(DEFAULTT_BCK_COLOR);
                ax.Show();
                grid.Show();
            }
            if (thisKeyboard.IsKeyDown(Key.V) && !previousKeyboardState[Key.V])
            {
                grid.ToggleVisibility();
            }
            if (thisKeyboard.IsKeyDown(Key.X) && !previousKeyboardState[Key.X])
            {
                ax.ToggleVisibility();
            }

            // camera movement
            if (thisKeyboard.IsKeyDown(Key.W))
            {
                cam.MoveForward();
            }
            if (thisKeyboard.IsKeyDown(Key.S))
            {
                cam.MoveBackward();
            }
            if (thisKeyboard.IsKeyDown(Key.A))
            {
                cam.MoveLeft();
            }
            if (thisKeyboard.IsKeyDown(Key.D))
            {
                cam.MoveRight();
            }
            if (thisKeyboard.IsKeyDown(Key.Q))
            {
                cam.MoveUp();
            }
            if (thisKeyboard.IsKeyDown(Key.E))
            {
                cam.MoveDown();
            }

            // object creation on left mouse click
            if (thisMouse.IsButtonDown(MouseButton.Left) && !previousMouseState[MouseButton.Left])
            {
                Objectoid obj = new Objectoid(gravity_status);
                obiecte.Add(obj);
            }

            // clear all objects on right mouse click
            if (thisMouse.IsButtonDown(MouseButton.Right) && !previousMouseState[MouseButton.Right])
            {
                obiecte.Clear();
            }

            // disable gravity for all objects on G key press
            if (thisKeyboard.IsKeyDown(Key.G) && !previousKeyboardState[Key.G]) 
            {
                gravity_status = !gravity_status;
            }

            
            // update object positions
            foreach (Objectoid obj in obiecte)
            {
                obj.UpdatePosition(gravity_status);
            }

            previousKeyboardState = thisKeyboard;
            previousMouseState = thisMouse;
        }


        /// <summary>
        /// OnRenderFrame method. Here goes all the drawing code.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);

            GL.Clear(ClearBufferMask.ColorBufferBit);
            GL.Clear(ClearBufferMask.DepthBufferBit);

            grid.Draw();
            ax.Draw();

            foreach (Objectoid obj in obiecte)
            {
                obj.Draw();
            }

            SwapBuffers();
        }

        private void displayHelp()
        {
            Console.WriteLine("Help Menu:");
            Console.WriteLine("H - Display Help Menu");
            Console.WriteLine("B - Change Background Color to Random Color");
            Console.WriteLine("R - Reset Background Color to Default (Yellow)");
            Console.WriteLine("V - Toggle Grid Visibility");
            Console.WriteLine("X - Toggle Axes Visibility");
            Console.WriteLine("W - Move Camera Forward");
            Console.WriteLine("S - Move Camera Backward");
            Console.WriteLine("A - Move Camera Left");
            Console.WriteLine("D - Move Camera Right");
            Console.WriteLine("Q - Move Camera Up");
            Console.WriteLine("E - Move Camera Down");
            Console.WriteLine("G - Disable Gravity for All Objects");
            Console.WriteLine("Left Mouse Button - Create New Object");
            Console.WriteLine("Right Mouse Button - Clear All Objects");
            Console.WriteLine("ESC - Exit Application");
        }
    }
}
