
using Raylib_cs;
using System.Numerics;
namespace Raylib_Testing
{
    internal class Program
    {
        private static Dictionary<string, (bool active, Action action)> Lessons = new()
        {
            {"1 extra shapes", (true, ExtraShapes) },
            {"2 movable cube", (false, MovableCube) },
            {"3 orbiting cam", (true, OrbitingCamera) },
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

        static Vector3 cubePosition = new Vector3(0, 1, 0);
        const float moveMult = 1.1F;
        static float CurAngleDegrees = 0f;
        static Camera3D camera;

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
            if (Raylib.IsKeyDown(KeyboardKey.S))
            {
                cubePosition.X += moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.W))
            {
                cubePosition.X -= moveMult * Raylib.GetFrameTime();
            }
            if (Raylib.IsKeyDown(KeyboardKey.A))
            {
                cubePosition.Z -= moveMult * Raylib.GetFrameTime();
            }
            else if (Raylib.IsKeyDown(KeyboardKey.D))
            {
                cubePosition.Z += moveMult * Raylib.GetFrameTime();
            }
        }

        static void OrbitingCamera()
        {
            CurAngleDegrees = (CurAngleDegrees + 1f) % 360f;
            var camX = getX(CurAngleDegrees) * 6f;
            var camZ = getZ(CurAngleDegrees) * 6f;
            camera.Position = new Vector3(camX, 4, camZ);
        }
    }
}
