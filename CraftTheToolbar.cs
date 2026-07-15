#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//---------------------------------------------------
// CraftTheToolbar.cs (c) 2006 by Charles Petzold
//---------------------------------------------------
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Petzold.CraftTheToolbar
{
    public class CraftTheToolbar : Window
    {
        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new CraftTheToolbar());
        }

        public CraftTheToolbar()
        {
            Title = "Craft the Toolbar";

            RoutedUICommand[] comm =
            {
                ApplicationCommands.New, ApplicationCommands.Open,
                ApplicationCommands.Save, ApplicationCommands.Print,
                ApplicationCommands.Cut, ApplicationCommands.Copy,
                ApplicationCommands.Paste, ApplicationCommands.Delete
            };

            // 윈도우 Content를 위한 DockPanel 생성
            DockPanel dock = new DockPanel();
            dock.LastChildFill = false;
            Content = dock;

            // 윈도우 상단에 배치할 툴바 생성
            ToolBar toolbar = new ToolBar();
            dock.Children.Add(toolbar);
            DockPanel.SetDock(toolbar, Dock.Top);

            // 툴바 버튼 생성
            for (int i = 0; i < 8; i++)
            {
                if (i == 4)
                    toolbar.Items.Add(new Separator());

                // 버튼 생성 (원본은 이미지 아이콘을 쓰지만,
                // 프로젝트 리소스 선언 없이 바로 돌리기 위해 텍스트로 대체)
                Button btn = new Button();
                btn.Command = comm[i];
                btn.Content = comm[i].Text;
                toolbar.Items.Add(btn);

                // ToolCommand 텍스트가 버튼의 툴팁 생성
                ToolTip tip = new ToolTip();
                tip.Content = comm[i].Text;
                btn.ToolTip = tip;
            }

            // 각각 명령에 대한 이벤트 추가
            CommandBindings.Add(
                new CommandBinding(ApplicationCommands.New, OnNewButtonClick));
        }

        // 모든 명령은 자유 버튼에 대한 이벤트 핸들러
        void OnNewButtonClick(object sender, ExecutedRoutedEventArgs args)
        {
            RoutedUICommand comm = args.Command as RoutedUICommand;
            MessageBox.Show(comm.Name +
                " command not yet implemented", Title);
        }
    }
}
