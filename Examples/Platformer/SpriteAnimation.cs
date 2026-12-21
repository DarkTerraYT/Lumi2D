using Lumi2D.Core.Math;

namespace Platformer
{
    public class SpriteAnimation
    {
        public Rect[] Frames;
        public uint FPS;

        public float FrameTime => 1.0f / FPS;

        public float Time { get; set; }
        public uint Frame => (uint)(Loop ? Time / FrameTime % Frames.Length : Math.Min(Time / FrameTime, Frames.Length));

        public bool Loop;

        public SpriteAnimation(Rect[] frames, uint fps, bool loop)
        {
            Frames = frames;
            FPS = fps;
            Loop = loop;
        }

        public static SpriteAnimation Generate(uint fps, bool loop, int startX, int startY, int width, int height, int columns, int rows = 1)
        {
            Rect[] frames = new Rect[rows * columns]; 
            for (int row = 0; row < rows; row++)
            {
                int y = startY + row * height;
                for (int column = 0; column < columns; column++)
                {
                    int x = startX + column * width;
                    Rect frame = new(x, x + width, y, y + height);
                    frames[column + row * columns] = frame;
                }
            }

            return new SpriteAnimation(frames, fps, loop);
        }

        public void Restart()
        {
            Time = 0;
        }

        public Rect GetFrame()
        {
            return Frames[Frame];
        }
    }
}
