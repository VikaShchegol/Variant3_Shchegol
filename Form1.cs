using System;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Variant3_Shchegol
{
    public partial class Form1 : Form
    {
        private Panel[] sections;
        private Label[] infoLabels;
        private Thread[] threads;
        private int[] intervals;
        private bool[] activeFlags;

        private readonly object[] locksArray = Array.Empty<object>();
        private readonly Random globalRandom = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonCreate_Click(object sender, EventArgs e)
        {
            StopAllThreads();
            CreateSections();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            if (sections == null || sections.Length == 0)
            {
                MessageBox.Show("Спочатку створіть частини робочої області.", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            StartThreads();
        }

        private void buttonStop_Click(object sender, EventArgs e)
        {
            StopAllThreads();
        }

        private void CreateSections()
        {
            workPanel.Controls.Clear();

            if (!int.TryParse(textBoxN.Text, out int n) || n <= 0)
            {
                MessageBox.Show("Введіть коректне значення N (ціле число більше 0).", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            sections = new Panel[n];
            infoLabels = new Label[n];
            threads = new Thread[n];
            intervals = new int[n];
            activeFlags = new bool[n];

            int sectionWidth = workPanel.ClientSize.Width / n;
            int remainder = workPanel.ClientSize.Width % n;

            for (int i = 0; i < n; i++)
            {
                int currentWidth = sectionWidth;
                if (i == n - 1)
                    currentWidth += remainder;

                Panel panel = new Panel();
                panel.BorderStyle = BorderStyle.FixedSingle;
                panel.BackColor = GetRandomColor();
                panel.Left = i * sectionWidth;
                panel.Top = 0;
                panel.Width = currentWidth;
                panel.Height = workPanel.ClientSize.Height;
                panel.Tag = i;
                panel.Cursor = Cursors.Hand;

                Label lbl = new Label();
                lbl.AutoSize = false;
                lbl.Width = panel.Width - 10;
                lbl.Height = 60;
                lbl.Left = 5;
                lbl.Top = 10;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.BackColor = Color.FromArgb(180, Color.White);
                lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);

                intervals[i] = 1000;
                lbl.Text = $"Частина {i + 1}\r\nІнтервал: {intervals[i]} мс";

                panel.Controls.Add(lbl);
                panel.Click += Section_Click;
                lbl.Click += Section_Click;

                sections[i] = panel;
                infoLabels[i] = lbl;

                workPanel.Controls.Add(panel);
            }

            labelStatus.Text = $"Створено {n} частин. Натисніть «Запустити».";
        }

        private void StartThreads()
        {
            StopAllThreadsOnlyFlags();

            for (int i = 0; i < sections.Length; i++)
            {
                activeFlags[i] = true;
                int index = i;

                threads[i] = new Thread(() => RunSection(index));
                threads[i].IsBackground = true;
                threads[i].Start();
            }

            labelStatus.Text = "Потоки запущено. Натискайте на секції, щоб збільшити інтервал.";
        }

        private void RunSection(int index)
        {
            Random rnd = new Random(Guid.NewGuid().GetHashCode());

            while (activeFlags[index])
            {
                Color newColor = Color.FromArgb(
                    rnd.Next(60, 256),
                    rnd.Next(60, 256),
                    rnd.Next(60, 256));

                int currentInterval = intervals[index];

                if (!IsDisposed && sections[index] != null)
                {
                    BeginInvoke(new Action(() =>
                    {
                        if (sections != null && index < sections.Length && sections[index] != null)
                        {
                            sections[index].BackColor = newColor;
                            infoLabels[index].Text = $"Частина {index + 1}\r\nІнтервал: {intervals[index]} мс";
                        }
                    }));
                }

                Thread.Sleep(currentInterval);
            }
        }

        private void Section_Click(object sender, EventArgs e)
        {
            if (sections == null || sections.Length == 0)
                return;

            Control clickedControl = sender as Control;
            int index = -1;

            if (clickedControl is Label label && label.Parent is Panel parentPanel && parentPanel.Tag != null)
            {
                index = (int)parentPanel.Tag;
            }
            else if (clickedControl is Panel panel && panel.Tag != null)
            {
                index = (int)panel.Tag;
            }

            if (index >= 0)
            {
                intervals[index] += 500;
                infoLabels[index].Text = $"Частина {index + 1}\r\nІнтервал: {intervals[index]} мс";
                labelStatus.Text = $"Для частини {index + 1} інтервал збільшено до {intervals[index]} мс.";
            }
        }

        private void StopAllThreads()
        {
            StopAllThreadsOnlyFlags();

            if (threads != null)
            {
                for (int i = 0; i < threads.Length; i++)
                {
                    if (threads[i] != null && threads[i].IsAlive)
                    {
                        threads[i].Join(200);
                    }
                }
            }

            labelStatus.Text = "Усі потоки зупинено.";
        }

        private void StopAllThreadsOnlyFlags()
        {
            if (activeFlags != null)
            {
                for (int i = 0; i < activeFlags.Length; i++)
                {
                    activeFlags[i] = false;
                }
            }
        }

        private Color GetRandomColor()
        {
            return Color.FromArgb(
                globalRandom.Next(60, 256),
                globalRandom.Next(60, 256),
                globalRandom.Next(60, 256));
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopAllThreads();
            base.OnFormClosing(e);
        }
    }
}