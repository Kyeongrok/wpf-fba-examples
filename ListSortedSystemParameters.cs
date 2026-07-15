#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//------------------------------------------
// SystemParam.cs (c) 2006 by Charles Petzold
//------------------------------------------
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;

namespace Petzold.ListSortedSystemParameters
{
    public class SystemParam
    {
        string strName;
        object objValue;

        public string Name
        {
            get { return strName; }
            set { strName = value; }
        }
        public object Value
        {
            get { return objValue; }
            set { objValue = value; }
        }

        public override string ToString()
        {
            return Name + " = " + Value;
        }
    }

    //---------------------------------------------------------
    // ListSortedSystemParameters.cs (c) 2006 by Charles Petzold
    //---------------------------------------------------------
    public class ListSortedSystemParameters : Window
    {
        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new ListSortedSystemParameters());
        }
        public ListSortedSystemParameters()
        {
            Title = "List Sorted System Parameters";

            // 윈도우 Content를 위한 ListView 생성
            ListView lstvue = new ListView();
            Content = lstvue;

            // ListView에 View로 사용하기 위해 GridView 생성
            GridView grdvue = new GridView();
            lstvue.View = grdvue;

            // GridView 열 2개 생성
            GridViewColumn col = new GridViewColumn();
            col.Header = "Property Name";
            col.Width = 200;
            col.DisplayMemberBinding = new Binding("Name");
            grdvue.Columns.Add(col);

            col = new GridViewColumn();
            col.Header = "Value";
            col.Width = 200;
            grdvue.Columns.Add(col);

            // 두 번째 컬럼 위한 데이터 셀들로 템플릿 생성
            DataTemplate template = new DataTemplate(typeof(string));
            FrameworkElementFactory factoryTextBlock =
                new FrameworkElementFactory(typeof(TextBlock));
            factoryTextBlock.SetBinding(TextBlock.TextProperty,
                new Binding("Value"));
            template.VisualTree = factoryTextBlock;
            col.CellTemplate = template;

            // 배열로 모든 시스템 파라미터를 구함
            PropertyInfo[] props = typeof(SystemParameters).GetProperties();

            // SystemParam 객체가 정렬된 SortedList 생성
            SortedList<string, SystemParam> sortlist =
                new SortedList<string, SystemParam>();

            // PropertyInfo 배열로 SortedList의 객체를 채움
            foreach (PropertyInfo prop in props)
                if (prop.PropertyType != typeof(ResourceKey))
                {
                    SystemParam sysparam = new SystemParam();
                    sysparam.Name = prop.Name;
                    sysparam.Value = prop.GetValue(null, null);
                    sortlist.Add(prop.Name, sysparam);
                }

            // ListView의 ItemsSource 프로퍼티로 설정
            lstvue.ItemsSource = sortlist.Values;
        }
    }
}
