#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//------------------------------------------
// SystemParam.cs (c) 2006 by Charles Petzold
//------------------------------------------
using System;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Petzold.ListSystemParameters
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

    //----------------------------------------------------
    // ListSystemParameters.cs (c) 2006 by Charles Petzold
    //----------------------------------------------------
    class ListSystemParameters : Window
    {
        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new ListSystemParameters());
        }
        public ListSystemParameters()
        {
            Title = "List System Parameters";

            // 윈도우 Content를 위한 ListView 생성
            ListView lstvue = new ListView();
            Content = lstvue;

            // ListView의 View로 사용하기 위해 GridView 생성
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
            col.DisplayMemberBinding = new Binding("Value");
            grdvue.Columns.Add(col);

            // 배열에서 모든 시스템 파라미터를 구함
            PropertyInfo[] props = typeof(SystemParameters).GetProperties();

            // ListView에 항목 추가
            foreach (PropertyInfo prop in props)
                if (prop.PropertyType != typeof(ResourceKey))
                {
                    SystemParam sysparam = new SystemParam();
                    sysparam.Name = prop.Name;
                    sysparam.Value = prop.GetValue(null, null);
                    lstvue.Items.Add(sysparam);
                }
        }
    }
}
