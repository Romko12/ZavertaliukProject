using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public class ShieldTimingController
{
    private readonly Panel _bar;
    private readonly Panel _perfectZone;
    private readonly Panel _cursor;
    private readonly Timer _timer;
    private readonly Action<double> _onCompleted;
    private readonly Random _rng = new Random();

    private int _cursorSpeed;

    public bool IsActive { get; private set; }

    public ShieldTimingController(
        Panel bar,
        Panel perfectZone,
        Panel cursor,
        Timer timer,
        Action<double> onCompleted,
        int cursorSpeed = 5,
        int timerIntervalMs = 15)
    {
        _bar = bar;
        _perfectZone = perfectZone;
        _cursor = cursor;
        _timer = timer;
        _onCompleted = onCompleted;
        _cursorSpeed = cursorSpeed;

        _timer.Interval = timerIntervalMs;
        _timer.Tick += Timer_Tick;

        SetVisible(false);
    }

    public void StartTiming()
    {
        if (IsActive)
            return;

        IsActive = true;

        // Курсор стартує з лівого краю panelBar (локальний X = 0)
        _cursor.Left = 0;

        // Зелена зона ставиться у випадкове місце всередині ширини panelBar
        int minLeft = 60;
        int maxLeft = _bar.Width - _perfectZone.Width - 60;
        if (maxLeft > minLeft)
        {
            _perfectZone.Left = _rng.Next(minLeft, maxLeft + 1);
        }

        SetVisible(true);
        _bar.BringToFront();
        _perfectZone.BringToFront();
        _cursor.BringToFront();

        _timer.Start();
    }

    public void HandleKeyDown(KeyEventArgs e)
    {
        if (!IsActive || e.KeyCode != Keys.Space)
            return;

        e.SuppressKeyPress = true;

        int cursorCenter = _cursor.Left + (_cursor.Width / 2);
        int perfectCenter = _perfectZone.Left + (_perfectZone.Width / 2);
        int distance = Math.Abs(cursorCenter - perfectCenter);

        double dodgeRatio;
        if (distance <= 14)
        {
            dodgeRatio = 1.0;
        }
        else if (distance <= 34)
        {
            dodgeRatio = 0.75;
        }
        else if (distance <= 62)
        {
            dodgeRatio = 0.50;
        }
        else
        {
            dodgeRatio = 0.0;
        }

        Finish(dodgeRatio);
    }

    private void Timer_Tick(object sender, EventArgs e)
    {
        if (!IsActive)
            return;

        _cursor.Left += _cursorSpeed;

        // Перевіряємо правий край курсора відносно ширини panelBar
        if (_cursor.Right >= _bar.Width)
        {
            Finish(0.0);
        }
    }

    private void Finish(double dodgeRatio)
    {
        IsActive = false;
        _timer.Stop();
        SetVisible(false);
        _onCompleted?.Invoke(dodgeRatio);
    }

    private void SetVisible(bool visible)
    {
        _bar.Visible = visible;
        _perfectZone.Visible = visible;
        _cursor.Visible = visible;
    }
}