

using Dfust.Hotkeys;
using System.ComponentModel;
using System.Configuration;
using VTuneHelper.Helpers;
using System.Drawing;
using System.Drawing.Imaging;
using VTuneHelper.Paths;
using System.Drawing.Drawing2D;

namespace VTuneHelper
{
    public partial class MainForm : Form
    {
        private enum State
        {
            WaitingForCapture,
            Editing
        }
        internal HotkeyCollection Hotkeys = new HotkeyCollection(Enums.Scope.Global);
        internal Bitmap? CurrentImage = null;
        internal RECT ActiveWindowRect;
        internal POINT ActiveWindowOrigin;
        internal IntPtr ActiveWindowHandle;
        internal List<Paths.Path> PathList { get; }
        internal Pen Pen;
        internal int HoveredPathIndex = -1;
        internal int HoveredPointIndex = -1;
        internal int ClickedPathIndex = -1;
        internal int ClickedPointIndex = -1;
        internal bool CreateMode => KeyboardHelpers.IsKeyDown(Keys.ShiftKey);
        internal bool MadeInThisClick = false;
        internal int CreatingPathIndex = -1;
        internal int CreatingPointIndex = -1;
        private State mState = State.WaitingForCapture;
        public void TriggerOverlay()
        {
            if (mState == State.WaitingForCapture)
            {
                ActiveWindowHandle = WindowHelpers.GetForegroundWindow();
                WindowHelpers.GetClientRect(ActiveWindowHandle, out ActiveWindowRect);
                ActiveWindowOrigin = new POINT() { X = 0, Y = 0 };
                WindowHelpers.ClientToScreen(ActiveWindowHandle, ref ActiveWindowOrigin);

                if (CurrentImage != null)
                {
                    CurrentImage.Dispose();
                    CurrentImage = null;
                }
                CurrentImage = new Bitmap(ActiveWindowRect.Right, ActiveWindowRect.Bottom, PixelFormat.Format32bppArgb);

                var gfx = Graphics.FromImage(CurrentImage);
                gfx.CopyFromScreen(ActiveWindowRect.Left + ActiveWindowOrigin.X, ActiveWindowRect.Top + ActiveWindowOrigin.Y, 0, 0, new Size(ActiveWindowRect.Right, ActiveWindowRect.Bottom), CopyPixelOperation.SourceCopy);
                gfx.Dispose();

                /*using (OverlayForm form = new OverlayForm())
                {
                    form.ShowDialog();
                }*/
                pictureBox1.Image = CurrentImage;
                pictureBox1.Location = new Point(0, 0);
                pictureBox1.Width = CurrentImage.Width;
                pictureBox1.Height = CurrentImage.Height;
                Width = ActiveWindowRect.Right;
                Height = ActiveWindowRect.Bottom;
                Location = new Point(ActiveWindowOrigin.X, ActiveWindowOrigin.Y);

                //var Path = new VTuneHelper.Paths.Path();
                //Path.Points.Add(new PathPoint() { Shape = CurveShape.Smoothstep, X = ActiveWindowRect.Left + 960, Y = ActiveWindowRect.Top + 540 });
                //Path.Points.Add(new PathPoint() { Shape = CurveShape.Smoothstep, X = ActiveWindowRect.Right - 480, Y = ActiveWindowRect.Bottom - 270 });
                //Path.Points.Add(new PathPoint() { Shape = CurveShape.Smoothstep, X = ActiveWindowRect.Right - 240, Y = ActiveWindowRect.Bottom - 135 });
                //PathList.Add(Path);

                //var Path2 = new VTuneHelper.Paths.Path();
                //Path2.Points.Add(new PathPoint() { Shape = CurveShape.Linear, X = ActiveWindowRect.Left + 240, Y = ActiveWindowRect.Top + 135 });
                //Path2.Points.Add(new PathPoint() { Shape = CurveShape.Linear, X = ActiveWindowRect.Right - 480, Y = ActiveWindowRect.Bottom - 270 });
                //Path2.Points.Add(new PathPoint() { Shape = CurveShape.Linear, X = ActiveWindowRect.Right - 960, Y = ActiveWindowRect.Bottom - 540 });
                //PathList.Add(Path2);

                Opacity = 1.0;  // make the window tangible
                BringToFront();
                Activate();
                mState = State.Editing;
            }
        }
        internal MainForm()
        {
            InitializeComponent();

            Hotkeys.RegisterHotkey(Keys.Control | Keys.Shift | Keys.F, null, handled: true);

            Hotkeys.HotkeyTriggered += e => TriggerOverlay();

            PathList = new List<Paths.Path>();
            Pen = new Pen(Brushes.Red);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Hotkeys.Dispose();
            base.OnFormClosing(e);
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            Hotkeys.Dispose();
            base.OnClosing(e);
        }

        protected override void OnClosed(EventArgs e)
        {
            Hotkeys.Dispose();
            base.OnClosed(e);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Hotkeys.Dispose();
            base.OnFormClosed(e);
        }

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (mState == State.Editing)
            {
                if (e.KeyCode == Keys.Escape)
                {
                    // insert point disposal code here
                    Opacity = 0.0;
                    //MessageBox.Show("Window should become transparent (Cancel Branch)");
                    //PathList.Clear();
                    WindowHelpers.SetForegroundWindow(ActiveWindowHandle);
                    mState = State.WaitingForCapture;
                }
                if (e.KeyCode == Keys.Enter)
                {
                    // insert point Drawing code here
                    Opacity = 0.0;
                    //MessageBox.Show("Window should become transparent (Confirm Branch)");
                    WindowHelpers.SetForegroundWindow(ActiveWindowHandle);
                    Application.DoEvents();
                    foreach (var path in PathList)
                    {
                        // set mouse to start of path
                        MouseHelpers.MoveCursor(path.Points[0].X + ActiveWindowOrigin.X, path.Points[0].Y + ActiveWindowOrigin.Y);
                        // Set mouse down
                        MouseHelpers.SetMouseHeld();
                        for (int i = 0; i < path.Points.Count; i++)
                        {
                            if (i == path.Points.Count - 1)
                            {
                                break;
                            }

                            switch (path.Points[i].Shape)
                            {
                                case CurveShape.Linear:
                                    for (int j = 0; j < 5000; j++)
                                    {
                                        MouseHelpers.MoveCursor((int)(float)(path.Points[i].X + ActiveWindowOrigin.X + (path.Points[i + 1].X - path.Points[i].X) * j / 5000.0f), (int)(float)(path.Points[i].Y + ActiveWindowOrigin.Y + (path.Points[i + 1].Y - path.Points[i].Y) * j / 5000.0f));
                                    }
                                    break;
                                case CurveShape.EaseIn:
                                    for (int j = 0; j < 5000; j++)
                                    {
                                        float t = Math.Clamp(j / 5000.0f, 0.0f, 1.0f);
                                        t = t * t;
                                        MouseHelpers.MoveCursor((int)(float)(path.Points[i].X + ActiveWindowOrigin.X + (path.Points[i + 1].X - path.Points[i].X) * j / 5000.0f), (int)(float)(path.Points[i].Y + ActiveWindowOrigin.Y + (path.Points[i + 1].Y - path.Points[i].Y) * t));
                                    }
                                    break;
                                case CurveShape.EaseOut:
                                    for (int j = 0; j < 5000; j++)
                                    {
                                        float t = 1.0f - Math.Clamp(j / 5000.0f, 0.0f, 1.0f);
                                        t = 1.0f - (t * t);
                                        MouseHelpers.MoveCursor((int)(float)(path.Points[i].X + ActiveWindowOrigin.X + (path.Points[i + 1].X - path.Points[i].X) * j / 5000.0f), (int)(float)(path.Points[i].Y + ActiveWindowOrigin.Y + (path.Points[i + 1].Y - path.Points[i].Y) * t));
                                    }
                                    break;
                                case CurveShape.EaseInOut:
                                    for (int j = 0; j < 5000; j++)
                                    {
                                        float t = Math.Clamp(j / 5000.0f, 0.0f, 1.0f) < 0.5f ? 2.0f * Math.Clamp(j / 5000.0f, 0.0f, 1.0f) * Math.Clamp(j / 5000.0f, 0.0f, 1.0f) : 1.0f - MathF.Pow(-2.0f * Math.Clamp(j / 5000.0f, 0.0f, 1.0f) + 2.0f, 2.0f) / 2.0f;
                                        MouseHelpers.MoveCursor((int)(float)(path.Points[i].X + ActiveWindowOrigin.X + (path.Points[i + 1].X - path.Points[i].X) * j / 5000.0f), (int)(float)(path.Points[i].Y + ActiveWindowOrigin.Y + (path.Points[i + 1].Y - path.Points[i].Y) * t));
                                    }
                                    break;
                                case CurveShape.Smoothstep:
                                    for (int j = 0; j < 5000; j++)
                                    {
                                        float t = Math.Clamp(j / 5000.0f, 0.0f, 1.0f);
                                        t = t * t * (3.0f - 2.0f * t);
                                        MouseHelpers.MoveCursor((int)(float)(path.Points[i].X + ActiveWindowOrigin.X + (path.Points[i + 1].X - path.Points[i].X) * j / 5000.0f), (int)(float)(path.Points[i].Y + ActiveWindowOrigin.Y + (path.Points[i + 1].Y - path.Points[i].Y) * t));
                                    }
                                    break;
                                default:
                                    throw new NotImplementedException($"Unsupported curve type {path.Points[i].Shape.ToString()}");
                            }
                        }
                        MouseHelpers.SetMouseReleased();
                    }
                    PathList.Clear();
                    mState = State.WaitingForCapture;
                }
            }
        }



        private void pictureBox1_Paint(object sender, PaintEventArgs e)
        {
            foreach (var path in PathList)
            {
                GraphicsPath gPath = new GraphicsPath();

                for (int i = 0; i < path.Points.Count; i++)
                {
                    gPath.AddEllipse(path.Points[i].X - 5, path.Points[i].Y - 5, 10, 10);
                    if (i == path.Points.Count - 1)
                        break;

                    switch (path.Points[i].Shape)
                    {
                        case CurveShape.Linear:
                            {
                                gPath.AddLine(new Point(path.Points[i].X, path.Points[i].Y), new Point(path.Points[i + 1].X, path.Points[i + 1].Y));
                                break;
                            }
                        case CurveShape.EaseIn:
                            {
                                int prevX = path.Points[i].X;
                                int prevY = path.Points[i].Y;
                                for (int j = 0; j < 100; j++)
                                {
                                    float t = Math.Clamp(j / 100.0f, 0.0f, 1.0f);
                                    t = t * t;

                                    int nextX = (int)(float)(path.Points[i].X + (path.Points[i + 1].X - path.Points[i].X) * j / 100.0f);
                                    int nextY = (int)(float)(path.Points[i].Y + (path.Points[i + 1].Y - path.Points[i].Y) * t);

                                    gPath.AddLine(new Point(prevX, prevY), new Point(nextX, nextY));
                                    prevX = nextX;
                                    prevY = nextY;
                                }
                                break;
                            }
                        case CurveShape.EaseOut:
                            {
                                int prevX = path.Points[i].X;
                                int prevY = path.Points[i].Y;
                                for (int j = 0; j < 100; j++)
                                {
                                    float t = 1.0f - Math.Clamp(j / 100.0f, 0.0f, 1.0f);
                                    t = 1.0f - (t * t);

                                    int nextX = (int)(float)(path.Points[i].X + (path.Points[i + 1].X - path.Points[i].X) * j / 100.0f);
                                    int nextY = (int)(float)(path.Points[i].Y + (path.Points[i + 1].Y - path.Points[i].Y) * t);

                                    gPath.AddLine(new Point(prevX, prevY), new Point(nextX, nextY));
                                    prevX = nextX;
                                    prevY = nextY;
                                }
                                break;
                            }
                        case CurveShape.EaseInOut:
                            {
                                int prevX = path.Points[i].X;
                                int prevY = path.Points[i].Y;
                                for (int j = 0; j < 100; j++)
                                {
                                    float t = Math.Clamp(j / 100.0f, 0.0f, 1.0f) < 0.5f ? 2.0f * Math.Clamp(j / 100.0f, 0.0f, 1.0f) * Math.Clamp(j / 100.0f, 0.0f, 1.0f) : 1.0f - MathF.Pow(-2.0f * Math.Clamp(j / 100.0f, 0.0f, 1.0f) + 2.0f, 2.0f) / 2.0f;

                                    int nextX = (int)(float)(path.Points[i].X + (path.Points[i + 1].X - path.Points[i].X) * j / 100.0f);
                                    int nextY = (int)(float)(path.Points[i].Y + (path.Points[i + 1].Y - path.Points[i].Y) * t);

                                    gPath.AddLine(new Point(prevX, prevY), new Point(nextX, nextY));
                                    prevX = nextX;
                                    prevY = nextY;
                                }
                                break;
                            }
                        case CurveShape.Smoothstep:
                            {
                                int prevX = path.Points[i].X;
                                int prevY = path.Points[i].Y;
                                for (int j = 0; j < 100; j++)
                                {
                                    float t = Math.Clamp(j / 100.0f, 0.0f, 1.0f);
                                    t = t * t * (3.0f - 2.0f * t);

                                    int nextX = (int)(float)(path.Points[i].X + (path.Points[i + 1].X - path.Points[i].X) * j / 100.0f);
                                    int nextY = (int)(float)(path.Points[i].Y + (path.Points[i + 1].Y - path.Points[i].Y) * t);

                                    gPath.AddLine(new Point(prevX, prevY), new Point(nextX, nextY));
                                    prevX = nextX;
                                    prevY = nextY;
                                }
                                break;
                            }
                        default:
                            throw new NotImplementedException($"Unsupported curve type {path.Points[i].Shape.ToString()}");
                    }
                }

                e.Graphics.DrawPath(Pen, gPath);

            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            // detect if the mouse is hovering over a control point.
            var mouseLocation = e.Location;

            if (ClickedPathIndex == -1 && ClickedPointIndex == -1)
            {
                int radius = 16; // 10 px.
                for (int i = 0; i < PathList.Count; i++)
                {
                    for (int j = 0; j < PathList[i].Points.Count; j++)
                    {
                        int dX = PathList[i].Points[j].X - e.Location.X;
                        int dY = PathList[i].Points[j].Y - e.Location.Y;

                        if (dX * dX + dY * dY <= radius)
                        {
                            HoveredPathIndex = i;
                            HoveredPointIndex = j;
                            break;
                        }
                        else
                        {
                            HoveredPathIndex = -1;
                            HoveredPointIndex = -1;
                        }
                    }
                    if (HoveredPathIndex != -1 && HoveredPointIndex != -1)
                    {
                        break;
                    }
                }
            }

            if ((HoveredPathIndex != -1 && HoveredPointIndex != -1) || (ClickedPathIndex != -1 && ClickedPointIndex != -1))
            {
                pictureBox1.Cursor = Cursors.Hand;
            }
            else
            {
                pictureBox1.Cursor = Cursors.Default;
            }

            if (e.Button == MouseButtons.Left)
            {
                if (CreateMode)
                {
                    if (!MadeInThisClick)
                    {
                        Paths.Path p = new Paths.Path();
                        PathPoint start = new PathPoint() { Shape = CurveShape.Smoothstep, X = e.Location.X, Y = e.Location.Y };
                        PathPoint end = new PathPoint() { Shape = CurveShape.Smoothstep, X = e.Location.X, Y = e.Location.Y };

                        p.Points.Add(start);
                        p.Points.Add(end);

                        PathList.Add(p);

                        MadeInThisClick = true;
                    }

                    HoveredPathIndex = PathList.Count - 1;
                    HoveredPointIndex = 1;
                    ClickedPathIndex = PathList.Count - 1;
                    ClickedPointIndex = 1;

                    PathPoint createTail = PathList[ClickedPathIndex].Points[ClickedPointIndex];

                    PathList[ClickedPathIndex].Points[ClickedPointIndex] = new PathPoint() { Shape = createTail.Shape, X = e.Location.X, Y = e.Location.Y };
                    Invalidate();
                }
                else
                {
                    ClickedPathIndex = HoveredPathIndex == -1 ? ClickedPathIndex : HoveredPathIndex;
                    ClickedPointIndex = HoveredPointIndex == -1 ? ClickedPointIndex : HoveredPointIndex;
                    if (ClickedPathIndex != -1 && ClickedPointIndex != -1)
                    {
                        PathPoint tmp = PathList[ClickedPathIndex].Points[ClickedPointIndex];
                        // check if it's going to move past neighbouring control points
                        var points = PathList[ClickedPathIndex].Points;

                        PathPoint? next = ClickedPointIndex < points.Count - 1 ? points[ClickedPointIndex + 1] : null;

                        PathPoint? prev = ClickedPointIndex > 0 ? points[ClickedPointIndex - 1] : null;

                        int minX = prev?.X ?? 0;
                        int minY = prev?.Y ?? 0;
                        int maxX = next?.X ?? 65535;
                        int maxY = next?.Y ?? 65535;

                        int destX = Math.Clamp(e.Location.X, minX, maxX);

                        PathList[ClickedPathIndex].Points[ClickedPointIndex] = new PathPoint() { Shape = tmp.Shape, X = destX, Y = e.Location.Y };
                        Invalidate();
                    }
                }
            }
            else
            {
                ClickedPathIndex = -1;
                ClickedPointIndex = -1;
                MadeInThisClick = false;
                // sort the points and paths to ensure LtoR order
                if (PathList.Count > 1)
                {
                    PathList.Last().Points.Sort((x, y) => x.X.CompareTo(y.X));
                    PathList.Sort((x, y) => x.Points[0].X.CompareTo(y.Points[0].X));
                }
                Invalidate(); // needed? not sure?
            }
        }

        private void MainForm_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void MainForm_MouseClick(object sender, MouseEventArgs e)
        {
        }

        private void MainForm_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Right)
            {
                // a context menu of some kind?
                ClickedPathIndex = HoveredPathIndex == -1 ? ClickedPathIndex : HoveredPathIndex;
                ClickedPointIndex = HoveredPointIndex == -1 ? ClickedPointIndex : HoveredPointIndex;
                if (ClickedPathIndex != -1 && ClickedPointIndex != -1)
                {
                    ContextMenuStrip rMenu = new ContextMenuStrip();
                    foreach (CurveShape shape in Enum.GetValues<CurveShape>())
                    {
                        var item = new ToolStripMenuItem(shape.ToString())
                        {
                            Tag = shape,
                            CheckOnClick = false
                        };

                        PathPoint old = PathList[ClickedPathIndex].Points[ClickedPointIndex];

                        item.Click += (_, _) =>
                        {
                            PathList[ClickedPathIndex].Points[ClickedPointIndex] = new PathPoint() { Shape = shape, X = old.X, Y = old.Y };
                            Invalidate();
                        };

                        rMenu.Items.Add(item);
                    }

                    var insertItem = new ToolStripMenuItem("Insert control point");
                    insertItem.Click += (_, _) =>
                    {
                        if (ClickedPointIndex != PathList[ClickedPathIndex].Points.Count - 1)
                        {
                            PathPoint mid = new PathPoint()
                            {
                                Shape = CurveShape.Smoothstep,
                                X = (int)((PathList[ClickedPathIndex].Points[ClickedPointIndex].X + PathList[ClickedPathIndex].Points[ClickedPointIndex + 1].X) / 2.0f),
                                Y = (int)((PathList[ClickedPathIndex].Points[ClickedPointIndex].Y + PathList[ClickedPathIndex].Points[ClickedPointIndex + 1].Y) / 2.0f),
                            };

                            PathList[ClickedPathIndex].Points.Insert(ClickedPointIndex + 1, mid);
                            Invalidate();
                        }
                    };

                    rMenu.Items.Add(insertItem);


                    rMenu.Opening += (_, _) =>
                    {
                        foreach (ToolStripMenuItem item in rMenu.Items)
                        {
                            if (item.Tag is CurveShape shape)
                            {
                                item.Checked = shape == PathList[ClickedPathIndex].Points[ClickedPointIndex].Shape;
                            }
                        }
                    };

                    rMenu.Show(new Point(e.Location.X + ActiveWindowOrigin.X, e.Location.Y + ActiveWindowOrigin.Y));
                }
            }
        }
    }
}
