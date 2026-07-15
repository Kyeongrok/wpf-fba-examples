#:sdk Microsoft.NET.Sdk
#:property UseWPF=true
#:property OutputType=WinExe
#:property TargetFramework=net10.0-windows
#:property PublishTrimmed=false

//-------------------------------------------------------
// ManuallyPopulateTreeView.cs (c) 2006 by Charles Petzold
//-------------------------------------------------------
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Petzold.ManuallyPopulateTreeView
{
    public class ManuallyPopulateTreeView : Window
    {
        [STAThread]
        public static void Main()
        {
            Application app = new Application();
            app.Run(new ManuallyPopulateTreeView());
        }
        public ManuallyPopulateTreeView()
        {
            Title = "Manually Populate TreeView";

            TreeView tree = new TreeView();
            Content = tree;

            TreeViewItem itemAnimal = new TreeViewItem();
            itemAnimal.Header = "Animal";
            tree.Items.Add(itemAnimal);

            TreeViewItem itemDog = new TreeViewItem();
            itemDog.Header = "Dog";
            itemDog.Items.Add("Beagle");
            itemDog.Items.Add("Collie");
            itemDog.Items.Add("German Shepherd");
            itemAnimal.Items.Add(itemDog);

            TreeViewItem itemCat = new TreeViewItem();
            itemCat.Header = "Cat";
            itemCat.Items.Add("Calico");

            TreeViewItem item = new TreeViewItem();
            item.Header = "Alley Cat";
            itemCat.Items.Add(item);

            Button btn = new Button();
            btn.Content = "Siamese";
            itemCat.Items.Add(btn);

            itemAnimal.Items.Add(itemCat);

            TreeViewItem itemMineral = new TreeViewItem();
            itemMineral.Header = "Mineral";
            itemMineral.Items.Add("Calcium");
            itemMineral.Items.Add("Magnesium");
            itemMineral.Items.Add("Iron");
            tree.Items.Add(itemMineral);

            TreeViewItem itemVegetable = new TreeViewItem();
            itemVegetable.Header = "Vegetable";
            itemVegetable.Items.Add("Carrot");
            itemVegetable.Items.Add("Asparagus");
            itemVegetable.Items.Add("Broccoli");
            tree.Items.Add(itemVegetable);
        }
    }
}
