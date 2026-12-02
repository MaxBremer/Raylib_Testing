
using Raylib_cs;
using System.Numerics;
namespace Raylib_Testing
{
    internal class Program
    {
        private static Dictionary<string, (bool active, Action action)> Lessons = new()
        {
            {"1 extra shapes", (false, ExtraShapes) },
            {"2 movable cube", (true, MovableCube) },
            {"3 orbiting cam", (false, OrbitingCamera) },
            {"4 third person cam", (true, ThirdPersonCam) },
            {"EX: sprint", (true, SprintButton) },
            {"5 + 6 grid world + collision", (true, GridWorld) },
            {"7 mouse cube select", (true, DoMouseCubeSelect) },
        };

        //private static List<BoundingBox> Walls = new();
        private static List<CubeObj> Walls = new();

        static int gridWidth = 5;
        static int gridHeight = 5;
        static float collisionEasing = 0.95f;

        private static int[,] wallGrid = 
        {
            {1,0,0,0,1 },
            {1,0,1,0,1 },
            {1,0,0,0,1 },
            {1,1,0,0,0 },
            {1,1,1,1,1 }
        }; 

        private static float inRadians(float angleDegree)
        {
            return angleDegree * (MathF.PI / 180f);
        }
        
        private static float getX(float angleDeg)
        {
            return MathF.Sin(inRadians(angleDeg));
        }

        private static float getZ(float angleDeg)
        {
            return MathF.Cos(inRadians(angleDeg));
        }

        private static bool lessonActive(string lesson)
        {
            return Lessons.ContainsKey(lesson) && Lessons[lesson].active;
        }

        private static BoundingBox boundingBoxOfCube(Vector3 cubePos, float sideLen)
        {
            Vector3 cubeOffset = new Vector3(sideLen / 2, sideLen / 2, sideLen / 2);
            Vector3 cornerOne = cubePos - cubeOffset;
            Vector3 cornerTwo = cubePos + cubeOffset;
            return new BoundingBox(cornerOne, cornerTwo);
        }

        private static CubeObj? MouseCube()
        {
            var mRay = Raylib.GetScreenToWorldRay(Raylib.GetMousePosition(), camera);
            var options = new List<(RayCollision collision, CubeObj option)>();
            foreach (var cube in Walls)
            {
                RayCollision coll = Raylib.GetRayCollisionBox(mRay, cube.Bounds);
                if (coll.Hit)
                    options.Add((coll, cube));
            }
            if (options.Any())
                return options.MinBy(x => x.collision.Distance).option;
            else
                return null;
        }

        private static void InitializeGrid()
        {
            for (int i = 0; i < gridHeight; i++)
            {
                for (int j = 0; j < gridWidth; j++)
                {
                    if (wallGrid[i, j] != 0)
                    {
                        Vector3 wallPos = new Vector3(i * 2f, 1, j * 2f);
                        wallPos = wallPos + gridOffset;
                        var bb = boundingBoxOfCube(wallPos, 2);
                        var c = Color.Black;
                        Walls.Add(new CubeObj(wallPos, bb, c));
                    }
                }
            }
        }

        static Vector3 cubePosition = new Vector3(0, 1, 0);
        static float moveMult = 1.1F;
        static float CurAngleDegrees = 0f;
        static Camera3D camera;
        static Vector3 cubeCameraOffset = new Vector3(6, 4, 6);
        static Vector3 gridOffset = new Vector3(-4, 0, -4);
        static CubeObj? curMouseCube = null;


        static void Main(string[] args)
        {
            Raylib.InitWindow(800, 600, "3D Sandbox");
            Raylib.SetTargetFPS(60); 

            camera = new Camera3D
            {
                Position = new Vector3(6, 4, 6),
                Target = new Vector3(0, 1, 0),
                Up = new Vector3(0, 1, 0),
                FovY = 45.0f,
                Projection = CameraProjection.Perspective
            };

            float CurAngleDegrees = 0f;

            if (lessonActive("5 + 6 grid world + collision"))
                InitializeGrid();

            while (!Raylib.WindowShouldClose())
            {
                // UPDATE
                // Game logic will eventually go here.

                // DRAW
                Raylib.BeginDrawing();
                Raylib.ClearBackground(Color.RayWhite);

                Raylib.BeginMode3D(camera);

                Raylib.DrawCube(cubePosition, 2, 2, 2, Color.Red);
                Raylib.DrawCubeWires(cubePosition, 2, 2, 2, Color.Maroon);

                foreach (var L in Lessons.Values)
                {
                    if (L.active)
                        L.action();
                }

                Raylib.DrawGrid(10, 1.0f);

                Raylib.EndMode3D();

                Raylib.DrawFPS(10, 10);
                Raylib.DrawText("My first 3D scene", 10, 570, 20, Color.DarkGray);

                Raylib.EndDrawing();
            }

            Raylib.CloseWindow();
        }
        static void EMPTY() { }
        static void ExtraShapes()
        {
            Vector3 cube2Position = new Vector3(0, 3, 0);
            Vector3 cube3Position = new Vector3(0, 1, 2);

            Vector3 spherePosition = new Vector3(1, 1, -1);

            Raylib.DrawCube(cube2Position, 2, 2, 2, Color.Blue);
            Raylib.DrawCube(cube3Position, 2, 2, 2, Color.Green);
            Raylib.DrawCubeWires(cube2Position, 2, 2, 2, Color.Maroon);
            Raylib.DrawCubeWires(cube3Position, 2, 2, 2, Color.Maroon);

            Raylib.DrawSphere(spherePosition, 1, Color.Yellow);
        }

        static void MovableCube()
        {
            Vector3 movementOffset = new Vector3(0, 0, 0);
            if (Raylib.IsKeyDown(KeyboardKey.S))
            {
                movementOffset.X += moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.W))
            {
                movementOffset.X -= moveMult * Raylib.GetFrameTime();
            }
            if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                movementOffset.Z -= moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                movementOffset.Z += moveMult * Raylib.GetFrameTime();
            }

            if(lessonActive("5 + 6 grid world + collision"))
            {
                var potentialPosition = cubePosition + movementOffset;
                var playerBB = boundingBoxOfCube(potentialPosition, 2 * collisionEasing);
                foreach (var bbObj in Walls)
                {
                    if (Raylib.CheckCollisionBoxes(playerBB, bbObj.Bounds))
                        return;
                }
            }

            cubePosition += movementOffset;
        }

        static void OrbitingCamera()
        {
            CurAngleDegrees = (CurAngleDegrees + 1f) % 360f;
            var camX = getX(CurAngleDegrees) * 6f;
            var camZ = getZ(CurAngleDegrees) * 6f;
            camera.Position = new Vector3(camX, 4, camZ);
        }

        static void ThirdPersonCam()
        {
            camera.Position = cubePosition + cubeCameraOffset;
            camera.Target = cubePosition;
        }

        static void SprintButton()
        {
            if (Raylib.IsKeyDown(KeyboardKey.LeftShift))
            {
                moveMult = 2.5f;
            }
            else
            {
                moveMult = 1.1f;
            }

        }

        static void GridWorld()
        {
            foreach (var w in Walls)
            {
                Raylib.DrawCube(w.Position, 2, 2, 2, w.Color);
            }
            /*for (int i = 0; i < gridHeight; i++)
            {
                for (int j = 0; j < gridWidth; j++)
                {
                    if (wallGrid[i,j] != 0)
                    {
                        Vector3 wallPos = new Vector3(i * 2f, 1, j * 2f);
                        wallPos = wallPos + gridOffset;
                        Raylib.DrawCube(wallPos, 2, 2, 2, Color.Black);
                    }
                }
            }*/
        }

        static void DoMouseCubeSelect()
        {
            var mCube = MouseCube();
            if(mCube == null && curMouseCube != null)
            {
                curMouseCube.SetColor(Color.Black);
                curMouseCube = null;
            }else if(mCube != null)
            {
                if (curMouseCube != null)
                    curMouseCube.SetColor(Color.Black);
                mCube.SetColor(Color.Green);
                curMouseCube = mCube;
            }
        }
    }
}
