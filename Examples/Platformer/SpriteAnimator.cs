using Lumi2D.Core;
using Lumi2D.Core.Math;

namespace Platformer
{
    public class SpriteAnimator
    {
        public Dictionary<string, SpriteAnimation> AnimationByName = [];
        public SpriteAnimation? CurrentAnimation { get; private set; }
        public string? CurrentAnimationName { get; private set; }

        public bool Playing { get; set; }

        public float Time => CurrentAnimation != null ? CurrentAnimation.Time : 0;

        public void Play(string name, float time = 0)
        {
            if (!AnimationByName.TryGetValue(name, out SpriteAnimation? animation))
            {
                Logger.Error($"Tried to set animation to {name} when it doesn't exist! Valid animations are: {AnimationByName.Keys}");
                return;
            }
            CurrentAnimation = animation;
            CurrentAnimationName = name;
            Play(time);
        }
        public void Play(float time = 0)
        {
            CurrentAnimation?.Time = time;
            Unpause();
        }
        public void Unpause()
        {
            Playing = true;
        }
        public void Pause()
        {
            Playing = false;
        }

        public void Stop()
        {
            CurrentAnimation?.Time = 0;
            CurrentAnimation = null;
            CurrentAnimationName = null;
            Pause();
        }

        public void SetTime(float time)
        {
            CurrentAnimation?.Time = time;
        }

        public Rect? Update(float dt)
        {
            if (CurrentAnimation != null && Playing)
            {
                CurrentAnimation.Time += dt;
                return CurrentAnimation.GetFrame();
            }

            return null;
        }
    }
}
