using System;
using System.Drawing;
using System.Windows.Forms;

namespace Campus_Guide_Menu
{
    // Attaches a live digital clock label to any form's header panel.

    internal static class ClockHelper
    {
        private sealed class ClockBinding
        {
            public System.Windows.Forms.Timer Timer { get; init; } = null!;
            public EventHandler TickHandler { get; init; } = null!;
            public Form? ParentForm { get; init; }
            public FormClosingEventHandler? FormClosingHandler { get; init; }
        }

        public static Label Attach(Panel headerPanel, int rightMargin = 260)
        {
            // If this panel already has a clock binding, tear it down first.
            if (headerPanel.Tag is ClockBinding existing)
            {
                try
                {
                    existing.Timer.Tick -= existing.TickHandler;
                    existing.Timer.Stop();
                    existing.Timer.Dispose();
                }
                catch { /* no-op */ }

                if (existing.ParentForm != null && existing.FormClosingHandler != null)
                {
                    try { existing.ParentForm.FormClosing -= existing.FormClosingHandler; } catch { /* no-op */ }
                }

                var stale = headerPanel.Controls["lblClock"];
                if (stale != null)
                {
                    try { headerPanel.Controls.Remove(stale); } catch { /* no-op */ }
                    try { stale.Dispose(); } catch { /* no-op */ }
                }
            }

            // ── Clock label ──────────────────────────────────────────────────
            var lbl = new Label
            {
                Name      = "lblClock",
                AutoSize  = false,
                TextAlign = ContentAlignment.MiddleRight,
                Font      = new Font("Segoe UI", 15f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Size      = new Size(200, 40),
            };

            // Position: vertically centred, right-aligned inside the panel
            lbl.Location = new Point(
                headerPanel.Width - rightMargin - lbl.Width,
                (headerPanel.Height - lbl.Height) / 2);

            headerPanel.Controls.Add(lbl);

            // ── Timer ────────────────────────────────────────────────────────
            var timer = new System.Windows.Forms.Timer { Interval = 1000 };

            // Tick immediately so there's no 1-second blank on open
            void Tick(object s, EventArgs e)
            {
                if (lbl.IsDisposed || !lbl.IsHandleCreated) return;
                lbl.Text = DateTime.Now.ToString("hh:mm:ss tt");
            }
            EventHandler tickHandler = Tick;
            Tick(timer, EventArgs.Empty);
            timer.Tick += tickHandler;
            timer.Start();

            // ── Clean-up ─────────────────────────────────────────────────────
            bool disposed = false;
            void StopTimer()
            {
                if (disposed) return;
                disposed = true;
                try { timer.Tick -= tickHandler; } catch { /* no-op */ }
                try { timer.Stop(); } catch { /* no-op */ }
                try { timer.Dispose(); } catch { /* no-op */ }
            }

            // FormClosing fires before any controls are disposed — safest place to kill the timer.
            var parentForm = headerPanel.FindForm();
            FormClosingEventHandler? closeHandler = null;
            if (parentForm != null)
            {
                closeHandler = (s, e) => StopTimer();
                parentForm.FormClosing += closeHandler;
            }

            // Fallback: panel disposed without a parent form (edge case)
            headerPanel.Disposed += (s, e) => StopTimer();

            headerPanel.Tag = new ClockBinding
            {
                Timer = timer,
                TickHandler = tickHandler,
                ParentForm = parentForm,
                FormClosingHandler = closeHandler
            };

            return lbl;
        }
    }
}
