#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//----------------------------------------------------------
// RecurseDirectoriesInefficiently.cs (c) 2006 by Charles Petzold
//----------------------------------------------------------
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Petzold.RecurseDirectoriesInefficiently
{
    public class RecurseDirectoriesInefficiently : Window
    {
        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new RecurseDirectoriesInefficiently());
        }
        public RecurseDirectoriesInefficiently()
        {
            Title = "Recurse Directories Inefficiently";

            TreeView tree = new TreeView();
            Content = tree;

            // 디스크별 디렉터리를 가장으로 TreeView에 생성
            TreeViewItem item = new TreeViewItem();
            item.Header = Path.GetPathRoot(Environment.SystemDirectory);
            item.Tag = new DirectoryInfo(item.Header as string);
            tree.Items.Add(item);

            // 자식의 디렉터리를 항목에 채움
            GetSubDirectories(item);
        }
        void GetSubDirectories(TreeViewItem item)
        {
            DirectoryInfo dir = item.Tag as DirectoryInfo;
            DirectoryInfo[] subdirs;

            try
            {
                subdirs = dir.GetDirectories();
            }
            catch
            {
                return;
            }

            // 각 자식 디렉터리에 대해 트리뷰를 수행
            foreach (DirectoryInfo subdir in subdirs)
            {
                // 이 디렉터리에 대해 새로운 TreeViewItem 생성
                TreeViewItem subitem = new TreeViewItem();
                subitem.Header = subdir.Name;
                subitem.Tag = subdir;
                item.Items.Add(subitem);

                // 재귀적으로 트리 디렉터리를 구함
                GetSubDirectories(subitem);
            }
        }
    }
}
