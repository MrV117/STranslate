using System.Windows.Input;

namespace STranslate.Helpers;

internal sealed class DoubleCtrlGesture
{
    private const uint TapIntervalMs = 500;
    private Key _pressedCtrl;
    private uint _pressedAt;
    private uint? _firstReleaseAt;

    internal bool Observe(Key key, bool isKeyDown, bool anotherKeyIsDown, uint timestamp)
    {
        if (anotherKeyIsDown || (key is not Key.LeftCtrl and not Key.RightCtrl))
        {
            Reset();
            return false;
        }

        if (isKeyDown)
        {
            if (_pressedCtrl == key)
                return false;

            _pressedCtrl = key;
            _pressedAt = timestamp;
            if (_firstReleaseAt is { } first && unchecked(timestamp - first) > TapIntervalMs)
                _firstReleaseAt = null;
            return false;
        }

        if (_pressedCtrl != key)
            return false;

        _pressedCtrl = Key.None;
        if (unchecked(timestamp - _pressedAt) > TapIntervalMs)
        {
            _firstReleaseAt = null;
            return false;
        }

        if (_firstReleaseAt is { } release && unchecked(timestamp - release) <= TapIntervalMs)
        {
            _firstReleaseAt = null;
            return true;
        }

        _firstReleaseAt = timestamp;
        return false;
    }

    internal void Reset()
    {
        _pressedCtrl = Key.None;
        _firstReleaseAt = null;
    }
}
