#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//----------------------------------------------------
// ImagedTreeView.cs (c) 2006 by Charles Petzold
//----------------------------------------------------
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Petzold.RecurseDirectoriesIncrementally
{
    public class ImagedTreeViewItem : TreeViewItem
    {
        TextBlock text;
        Image img;
        ImageSource srcSelected, srcUnselected;

        // 생성자는 이미지와 텍스트를 스택패널에 추가
        public ImagedTreeViewItem()
        {
            StackPanel stack = new StackPanel();
            stack.Orientation = Orientation.Horizontal;
            Header = stack;

            img = new Image();
            img.VerticalAlignment = VerticalAlignment.Center;
            img.Margin = new Thickness(0, 0, 2, 0);
            stack.Children.Add(img);

            text = new TextBlock();
            text.VerticalAlignment = VerticalAlignment.Center;
            stack.Children.Add(text);
        }
        // 텍스트와 이미지에 대한 Public 프로퍼티
        public string Text
        {
            set { text.Text = value; }
            get { return text.Text; }
        }
        public ImageSource SelectedImage
        {
            set
            {
                srcSelected = value;

                if (IsSelected)
                    img.Source = srcSelected;
            }
            get { return srcSelected; }
        }
        public ImageSource UnselectedImage
        {
            set
            {
                srcUnselected = value;

                if (!IsSelected)
                    img.Source = srcUnselected;
            }
            get { return srcUnselected; }
        }
        // 이미지를 선택하는 이벤트 오버라이드
        protected override void OnSelected(RoutedEventArgs args)
        {
            base.OnSelected(args);
            img.Source = srcSelected;
        }
        protected override void OnUnselected(RoutedEventArgs args)
        {
            base.OnUnselected(args);
            img.Source = srcUnselected;
        }

        // 원본은 .BMP 리소스 파일(OPENFOLD.BMP 등)을 pack URI로 읽어들이지만,
        // 파일 기반 앱(FBA)은 아직 WPF Resource 빌드 항목을 지원하지 않으므로
        // 대신 단색 아이콘을 코드로 그려서 사용한다.
        public static ImageSource CreateIcon(Color color, bool folder)
        {
            DrawingGroup group = new DrawingGroup();

            using (DrawingContext dc = group.Open())
            {
                if (folder)
                {
                    dc.DrawRectangle(new SolidColorBrush(color),
                        new Pen(Brushes.Black, 1), new Rect(1, 3, 14, 10));
                    dc.DrawRectangle(new SolidColorBrush(color),
                        new Pen(Brushes.Black, 1), new Rect(1, 1, 6, 3));
                }
                else
                {
                    dc.DrawRectangle(new SolidColorBrush(color),
                        new Pen(Brushes.Black, 1), new Rect(1, 1, 14, 14));
                }
            }
            return new DrawingImage(group);
        }
    }

    //----------------------------------------------------
    // DirectoryTreeViewItem.cs (c) 2006 by Charles Petzold
    //----------------------------------------------------
    public class DirectoryTreeViewItem : ImagedTreeViewItem
    {
        DirectoryInfo dir;

        static readonly ImageSource srcOpenFolder = CreateIcon(Colors.Gold, true);
        static readonly ImageSource srcClosedFolder = CreateIcon(Colors.SaddleBrown, true);

        // DirectoryInfo 객체를 받는 생성자
        public DirectoryTreeViewItem(DirectoryInfo dir)
        {
            this.dir = dir;
            Text = dir.Name;

            SelectedImage = srcOpenFolder;
            UnselectedImage = srcClosedFolder;
        }
        // DirectoryInfo 객체에 대한 Public 프로퍼티
        public DirectoryInfo DirectoryInfo
        {
            get { return dir; }
        }
        // 항목들을 값과 연동시켜주는 Public 메소드
        public void Populate()
        {
            Items.Clear();
            DirectoryInfo[] dirs;

            try
            {
                dirs = dir.GetDirectories();
            }
            catch
            {
                return;
            }

            foreach (DirectoryInfo dirChild in dirs)
                Items.Add(new DirectoryTreeViewItem(dirChild));
        }
        // populate 하위 항목에 대한 이벤트 오버라이드
        protected override void OnExpanded(RoutedEventArgs args)
        {
            base.OnExpanded(args);

            foreach (object obj in Items)
            {
                DirectoryTreeViewItem item = obj as DirectoryTreeViewItem;
                item.Populate();
            }
        }
    }

    //----------------------------------------------------
    // DirectoryTreeView.cs (c) 2006 by Charles Petzold
    //----------------------------------------------------
    public class DirectoryTreeView : TreeView
    {
        // 생성자는 디렉터리 트리 일부를 생성
        public DirectoryTreeView()
        {
            RefreshTree();
        }
        public void RefreshTree()
        {
            BeginInit();
            Items.Clear();

            // 디스크 드라이브를 구함
            DriveInfo[] drives = DriveInfo.GetDrives();

            foreach (DriveInfo drive in drives)
            {
                char cdrive = drive.Name.ToUpper()[0];
                DirectoryTreeViewItem item =
                    new DirectoryTreeViewItem(drive.RootDirectory);

                // 드라이브 이름/볼륨 레이블 텍스트를 설정
                if (drive.IsReady && drive.VolumeLabel.Length > 0)
                    item.Text = String.Format("({0}:) {1}", cdrive,
                                              drive.VolumeLabel);
                else
                    item.Text = String.Format("({0}:) {1}", cdrive,
                                              drive.Name);

                // 드라이브 종류에 따른 아이콘을 설정
                if (cdrive == 'A' || cdrive == 'B')
                    item.SelectedImage = item.UnselectedImage =
                        ImagedTreeViewItem.CreateIcon(Colors.Silver, false);

                else if (drive.DriveType == DriveType.CDRom)
                    item.SelectedImage = item.UnselectedImage =
                        ImagedTreeViewItem.CreateIcon(Colors.LightSteelBlue, false);
                else
                    item.SelectedImage = item.UnselectedImage =
                        ImagedTreeViewItem.CreateIcon(Colors.Goldenrod, false);

                Items.Add(item);

                // 드라이브에 있는 아이템 트리를 채움
                if (cdrive >= 'A' && cdrive <= 'B' && drive.IsReady)
                    item.Populate();
            }
            EndInit();
        }
    }

    //-----------------------------------------------------------
    // RecurseDirectoriesIncrementally.cs (c) 2006 by Charles Petzold
    //-----------------------------------------------------------
    class RecurseDirectoriesIncrementally : Window
    {
        StackPanel stack;

        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new RecurseDirectoriesIncrementally());
        }
        public RecurseDirectoriesIncrementally()
        {
            Title = "Recurse Directories Incrementally";

            // 윈도우 Content를 채우기 위한 Grid 생성
            Grid grid = new Grid();
            Content = grid;

            // ColumnDefinition을 객체 정의
            ColumnDefinition coldef = new ColumnDefinition();
            coldef.Width = new GridLength(50, GridUnitType.Star);
            grid.ColumnDefinitions.Add(coldef);

            coldef = new ColumnDefinition();
            coldef.Width = GridLength.Auto;
            grid.ColumnDefinitions.Add(coldef);

            coldef = new ColumnDefinition();
            coldef.Width = new GridLength(50, GridUnitType.Star);
            grid.ColumnDefinitions.Add(coldef);

            // 왼쪽 열에 DirectoryTreeView를 추가
            DirectoryTreeView tree = new DirectoryTreeView();
            tree.SelectedItemChanged += TreeViewOnSelectedItemChanged;
            grid.Children.Add(tree);
            Grid.SetColumn(tree, 0);

            // 가운데 GridSplitter를 추가
            GridSplitter split = new GridSplitter();
            split.Width = 6;
            split.ResizeBehavior = GridResizeBehavior.PreviousAndNext;
            grid.Children.Add(split);
            Grid.SetColumn(split, 1);

            // 오른쪽에 스크롤되는 스택 패널을 추가
            ScrollViewer scroll = new ScrollViewer();
            grid.Children.Add(scroll);
            Grid.SetColumn(scroll, 2);

            stack = new StackPanel();
            scroll.Content = stack;
        }

        void TreeViewOnSelectedItemChanged(object sender,
                            RoutedPropertyChangedEventArgs<object> args)
        {
            // 선택된 항목을 구함
            DirectoryTreeViewItem item =
                args.NewValue as DirectoryTreeViewItem;

            // 스택패널을 지움
            stack.Children.Clear();

            if (item == null)
                return;

            // 다시 채움
            FileInfo[] infos;

            try
            {
                infos = item.DirectoryInfo.GetFiles();
            }
            catch
            {
                return;
            }

            foreach (FileInfo info in infos)
            {
                TextBlock text = new TextBlock();
                text.Text = info.Name;
                stack.Children.Add(text);
            }
        }
    }
}
