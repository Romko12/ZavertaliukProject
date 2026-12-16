using Project1;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public class HeroAnimator : IDisposable
{
    private readonly PictureBox _box;
    private readonly List<Image> _warrior;
    private readonly List<Image> _mage;
    private readonly Timer _timer;

    private List<Image> _current;
    private bool _busy;
    Form1 mainForm;

    public HeroAnimator(PictureBox box, string folder, Form1 mainForm)
    {
        _box = box;
        this.mainForm = mainForm;

        // 0 - idle, 1 - attack, 2 - heavy_attack, 3 - potion
        _warrior = new List<Image>
    {
        Load(folder, "tank_idle.gif"),
        Load(folder, "tank_attack.gif"),
        Load(folder, "tank_heavy_attack.gif"),
        Load(folder, "tank_potion.gif")
    };

        _mage = new List<Image>
    {
        Load(folder, "mage_idle.gif"),
        Load(folder, "mage_attack.gif"),
        Load(folder, "mage_heavy_attack.gif"),
        Load(folder, "mage_potion.gif")
    };

        _timer = new Timer();
        _timer.Tick += (s, e) =>
        {
            _timer.Stop();
            _busy = false;
            Idle();
        };

        SetSkin(mainForm.player.skinIndex);
    }

    private static Image Load(string folder, string file)
    {
        byte[] bytes = File.ReadAllBytes(Path.Combine(folder, file));
        return Image.FromStream(new MemoryStream(bytes));
    }

    // 0 - воїн, 1 - маг
    public void SetSkin(int skinIndex)
    {
        _current = (skinIndex == 2) ? _mage : _warrior;
        _busy = false;
        _timer.Stop();
        Idle();
    }

    public void Idle()
    {
        _box.Image = _current[0];
    }

    // index: 1 - атака, 2 - важка атака, 3 - зілля
    public void PlayOnce(int index, int durationMs = 800)
    {
        if (_busy || index < 1 || index >= _current.Count) return;

        _busy = true;
        Image gif = _current[index];
        gif.SelectActiveFrame(System.Drawing.Imaging.FrameDimension.Time, 0);
        _box.Image = gif;

        _timer.Interval = durationMs;
        _timer.Start();
    }

    public void Dispose()
    {
        _timer.Dispose();
        foreach (var img in _warrior) img.Dispose();
        foreach (var img in _mage) img.Dispose();
    }

    public void ShowWarriorIdleOnce()
    {
        _timer.Stop();
        _busy = false;
        _current = _warrior;
        Image gif = _warrior[0];
        gif.SelectActiveFrame(System.Drawing.Imaging.FrameDimension.Time, 0);
        _box.Image = gif;
    }

    public void ShowMageIdleOnce()
    {
        _timer.Stop();
        _busy = false;
        _current = _mage;
        Image gif = _mage[0];
        gif.SelectActiveFrame(System.Drawing.Imaging.FrameDimension.Time, 0);
        _box.Image = gif;
    }
}