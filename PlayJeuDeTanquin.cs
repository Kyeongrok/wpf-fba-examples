#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//----------------------------------------------
// Tank.cs (c) 2006 by Charles Petzold
//----------------------------------------------
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Petzold.PlayJeuDeTanquin
{
    public class Tile : Canvas
    {
        const int SIZE = 64;       // 타일 한 변의 크기
        const int BORD = 4;        // 입체 테두리 두께

        TextBlock txtblk;

        public Tile()
        {
            Width = SIZE;
            Height = SIZE;

            // 좌측과 상단의 밝은 면 다각형 정의
            Polygon poly = new Polygon();
            poly.Points = new PointCollection(new Point[] {
                new Point(0, 0),     new Point(SIZE, 0),
                new Point(SIZE - BORD, BORD),
                new Point(BORD, BORD),
                new Point(BORD, SIZE - BORD), new Point(0, SIZE)
            });
            poly.Fill = SystemColors.ControlLightLightBrush;
            Children.Add(poly);

            // 우측과 하단의 그림자 면 다각형 정의
            poly = new Polygon();
            poly.Points = new PointCollection(new Point[] {
                new Point(SIZE, SIZE), new Point(SIZE, 0),
                new Point(SIZE - BORD, BORD),
                new Point(SIZE - BORD, SIZE - BORD),
                new Point(BORD, SIZE - BORD), new Point(0, SIZE)
            });
            poly.Fill = SystemColors.ControlDarkBrush;
            Children.Add(poly);

            // 중앙의 면
            Border bord = new Border();
            bord.Width = SIZE - 2 * BORD;
            bord.Height = SIZE - 2 * BORD;
            bord.Background = SystemColors.ControlBrush;
            Children.Add(bord);
            SetLeft(bord, BORD);
            SetTop(bord, BORD);

            // 타일에 표시할 숫자
            txtblk = new TextBlock();
            txtblk.FontSize = 32;
            txtblk.Foreground = SystemColors.ControlTextBrush;
            txtblk.HorizontalAlignment = HorizontalAlignment.Center;
            txtblk.VerticalAlignment = VerticalAlignment.Center;
            bord.Child = txtblk;
        }

        // 텍스트로 설정할 public 프로퍼티
        public string Text
        {
            set { txtblk.Text = value; }
            get { return txtblk.Text; }
        }
    }

    //----------------------------------------------
    // Empty.cs (c) 2006 by Charles Petzold
    //----------------------------------------------
    class Empty : System.Windows.FrameworkElement
    {
    }

    //----------------------------------------------
    // PlayJeuDeTanquin.cs (c) 2006 by Charles Petzold
    //----------------------------------------------
    public class PlayJeuDeTanquin : Window
    {
        const int NumberRows = 4;
        const int NumberCols = 4;

        UniformGrid uniqrid;
        int xEmpty, yEmpty, iCounter;
        Key[] keys = { Key.Left, Key.Right, Key.Up, Key.Down };
        Random rand;
        UIElement elEmptySpace = new Empty();

        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new PlayJeuDeTanquin());
        }

        public PlayJeuDeTanquin()
        {
            Title = "Jeu de Tanquin";
            SizeToContent = SizeToContent.WidthAndHeight;
            ResizeMode = ResizeMode.CanMinimize;
            Background = SystemColors.ControlBrush;

            // StackPanel을 생성하고 창의 콘텐트로 지정
            StackPanel stack = new StackPanel();
            Content = stack;

            // 상단의 버튼을 생성
            Button btn = new Button();
            btn.Content = "_Scramble";
            btn.Margin = new Thickness(10);
            btn.HorizontalAlignment = HorizontalAlignment.Center;
            btn.Click += ScrambleOnClick;
            stack.Children.Add(btn);

            // 격자를 감싸는 Border 생성
            Border bord = new Border();
            bord.BorderBrush = SystemColors.ControlDarkDarkBrush;
            bord.BorderThickness = new Thickness(2);
            stack.Children.Add(bord);

            // UniformGrid를 생성하여 Border의 자식으로 지정
            uniqrid = new UniformGrid();
            uniqrid.Rows = NumberRows;
            uniqrid.Columns = NumberCols;
            bord.Child = uniqrid;

            // Tile 객체를 생성하여 차례로 격자에 추가
            for (int i = 0; i < NumberRows * NumberCols - 1; i++)
            {
                Tile tile = new Tile();
                tile.Text = (i + 1).ToString();
                tile.MouseLeftButtonDown += TileOnMouseLeftButtonDown;
                uniqrid.Children.Add(tile);
            }

            // 격자의 마지막 칸에 빈 엘리먼트 추가
            uniqrid.Children.Add(elEmptySpace);
            xEmpty = NumberCols - 1;
            yEmpty = NumberRows - 1;
        }

        void TileOnMouseLeftButtonDown(object sender,
                                       MouseButtonEventArgs args)
        {
            Tile tile = sender as Tile;
            int iMove = uniqrid.Children.IndexOf(tile);
            int xMove = iMove % NumberCols;
            int yMove = iMove / NumberCols;

            if (xMove == xEmpty)
            {
                while (yMove != yEmpty)
                    MoveTile(xEmpty, yMove > yEmpty ?
                             --yMove : ++yMove);
            }
            if (yMove == yEmpty)
            {
                while (xMove != xEmpty)
                    MoveTile(xMove > xEmpty ?
                             --xMove : ++xMove, yEmpty);
            }
        }

        protected override void OnKeyDown(KeyEventArgs args)
        {
            base.OnKeyDown(args);

            switch (args.Key)
            {
                case Key.Right: if (xEmpty > 0) MoveTile(xEmpty - 1, yEmpty); break;
                case Key.Left:  if (xEmpty < NumberCols - 1) MoveTile(xEmpty + 1, yEmpty); break;
                case Key.Down:  if (yEmpty > 0) MoveTile(xEmpty, yEmpty - 1); break;
                case Key.Up:    if (yEmpty < NumberRows - 1) MoveTile(xEmpty, yEmpty + 1); break;
            }
        }

        // uniqrid.Children 안에서 빈 칸과 지정한 타일의 위치를 맞바꾼다
        void MoveTile(int xTile, int yTile)
        {
            int iTile = yTile * NumberCols + xTile;
            int iEmpty = yEmpty * NumberCols + xEmpty;

            UIElement elementTile = uniqrid.Children[iTile];
            uniqrid.Children.RemoveAt(iTile);
            uniqrid.Children.Insert(iEmpty, elementTile);

            xEmpty = xTile;
            yEmpty = yTile;
        }

        void ScrambleOnClick(object sender, RoutedEventArgs args)
        {
            rand = new Random();
            iCounter = 50 * NumberCols * NumberRows;

            DispatcherTimer tmr = new DispatcherTimer();
            tmr.Interval = TimeSpan.FromMilliseconds(10);
            tmr.Tick += TimerOnTick;
            tmr.Start();
        }

        void TimerOnTick(object sender, EventArgs args)
        {
            for (int i = 0; i < 1; i++)
            {
                Key key = keys[rand.Next(keys.Length)];

                switch (key)
                {
                    case Key.Right: if (xEmpty > 0) MoveTile(xEmpty - 1, yEmpty); break;
                    case Key.Left:  if (xEmpty < NumberCols - 1) MoveTile(xEmpty + 1, yEmpty); break;
                    case Key.Down:  if (yEmpty > 0) MoveTile(xEmpty, yEmpty - 1); break;
                    case Key.Up:    if (yEmpty < NumberRows - 1) MoveTile(xEmpty, yEmpty + 1); break;
                }
            }

            if (--iCounter == 0)
                ((DispatcherTimer)sender).Stop();
        }
    }
}
