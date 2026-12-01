using STranslate.Helpers;
using System.Windows.Input;

namespace STranslate.Tests;

public class DoubleCtrlGestureTests
{
    [Theory]
    [InlineData(Key.LeftCtrl)]
    [InlineData(Key.RightCtrl)]
    public void TriggersOnSecondReleaseOnly(Key ctrl)
    {
        var gesture = new DoubleCtrlGesture();
        Assert.False(gesture.Observe(ctrl, true, false, 50));
        Assert.False(gesture.Observe(ctrl, false, false, 100));
        Assert.False(gesture.Observe(ctrl, true, false, 200));
        Assert.True(gesture.Observe(ctrl, false, false, 250));
        Assert.False(Tap(gesture, 350, ctrl));
    }

    [Fact]
    public void HeldCtrlAndAutoRepeatDoNotCountAsTaps()
    {
        var gesture = new DoubleCtrlGesture();
        Assert.False(Tap(gesture, 10));
        Assert.False(gesture.Observe(Key.LeftCtrl, true, false, 150));
        Assert.False(gesture.Observe(Key.LeftCtrl, true, false, 220));
        Assert.False(gesture.Observe(Key.LeftCtrl, true, false, 580));
        Assert.False(gesture.Observe(Key.LeftCtrl, false, false, 700));
        Assert.False(Tap(gesture, 750));
    }

    [Fact]
    public void CtrlCopyCancelsPendingGesture()
    {
        var gesture = new DoubleCtrlGesture();
        Assert.False(Tap(gesture, 10));
        Assert.False(gesture.Observe(Key.LeftCtrl, true, false, 100));
        Assert.False(gesture.Observe(Key.C, true, true, 110));
        Assert.False(gesture.Observe(Key.C, false, true, 120));
        Assert.False(gesture.Observe(Key.LeftCtrl, false, false, 130));
        Assert.False(Tap(gesture, 180));
        Assert.True(Tap(gesture, 240));
    }

    [Fact]
    public void OtherHeldKeyDisqualifiesCtrlTap()
    {
        var gesture = new DoubleCtrlGesture();
        Assert.False(Tap(gesture, 10));
        Assert.False(gesture.Observe(Key.LeftCtrl, true, true, 100));
        Assert.False(gesture.Observe(Key.LeftCtrl, false, false, 120));
        Assert.False(Tap(gesture, 180));
    }

    [Fact]
    public void ExpiredTapStartsNewPair()
    {
        var gesture = new DoubleCtrlGesture();
        Assert.False(Tap(gesture, 10));
        Assert.False(Tap(gesture, 600));
        Assert.True(Tap(gesture, 700));
    }

    private static bool Tap(DoubleCtrlGesture gesture, uint time, Key ctrl = Key.LeftCtrl)
    {
        Assert.False(gesture.Observe(ctrl, true, false, time));
        return gesture.Observe(ctrl, false, false, time + 20);
    }
}
