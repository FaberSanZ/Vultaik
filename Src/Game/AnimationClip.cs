namespace Vultaik;

public sealed class AnimationClip
{
    public Sprite[] Frames { get; }
    public float FramesPerSecond { get; }

    public int FrameCount => Frames.Length;
    public float Duration => FrameCount / FramesPerSecond;

    public AnimationClip(Sprite[] frames, float framesPerSecond)
    {
        Frames = frames;
        FramesPerSecond = framesPerSecond;
    }

    public Sprite GetFrame(float time)
    {
        int index = (int)(time * FramesPerSecond) % FrameCount;
        return Frames[index];
    }
}