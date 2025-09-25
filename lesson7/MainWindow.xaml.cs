using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Windows.Controls.Image;
namespace lesson7;
using System.IO;
using System.Collections.Generic;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
/// 

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();

        ReadFile(@"C:\Users\USER\Documents", listBox1);
        ReadFile(@"C:\Users\USER\OneDrive\Desktop", listBox2);

    }


    void OneStepBack(string path)
    {
        string parentPath = Directory.GetParent(path)?.FullName;
        if (parentPath != null)
        {
            ReadFile(parentPath, listBox1);
        }
        else
        {
            MessageBox.Show("No parent directory.");
        }
    }

    void GoPath(object sender, RoutedEventArgs e)
    {
        ReadFile(textBox.Text, listBox1);
    }

    void GoItemPath(string name, string type)
    {
        if (type == "folder")
        {
            try
            {
                string newPath = System.IO.Path.Combine(textBox.Text, name);
                ReadFile(newPath, listBox1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        else if (name == "Back")
        {
            OneStepBack(textBox.Text);
        }
        else
        {
            MessageBox.Show($"You clicked on file: {name} with type: {type}");
        }
    }

    void ReadFile(string path, ListBox Listname)
    {
        if (!Directory.Exists(path))
        {
            MessageBox.Show("The specified path does not exist.");
            return;
        }

        Listname.Items.Clear();
        if (Listname == listBox1)
        {
            AddItem(name: "Back", icon: "Back", type: "Back", path: path, ThisLst: Listname);
        }
        GetFiles(path).ForEach(file =>
        {
            string Name = System.IO.Path.GetFileName(file);
            string type = System.IO.Path.GetExtension(file);
            if (file.EndsWith("/"))
            {
                type = "";
                Name = file.Split("/")[0];
            }

            string icon = "";
            //foto uzantilar
            List<string> photoExtensions = new List<string> { ".png", ".jpg", ".jpeg", ".gif", ".bmp", ".tiff" };
            List<string> docExtensions = new List<string> { ".doc", ".docx", ".pdf", ".txt", ".xls", ".xlsx", ".ppt", ".pptx" };
            List<string> vsExtensions = new List<string> { ".cs", ".sql", ".vb", ".cpp", ".h", ".java", ".py", ".js", ".ts", ".html", ".css", ".xml", ".json" };
            List<string> appExtensions = new List<string> { ".exe", ".msi", ".bat", ".cmd", ".com", ".lnk" };


            if (type == "")
            {
                type = "folder";
                icon = "folder";
            }
            else if (appExtensions.Contains(type))
            {
                icon = "app";
            }
            else if (photoExtensions.Contains(type))
            {
                icon = "image";
            }
            else if (vsExtensions.Contains(type))
            {
                icon = "vsc";
            }
            else if (docExtensions.Contains(type))
            {
                icon = "doc";

            }
            else if (type == ".zip" || type == ".rar" || type == ".7z")
            {
                icon = "zip";
            }
            else
            {
                icon = "default";
            }
            AddItem(Name, icon, type, path, Listname);
        });
    }

    List<string> GetFiles(string path)
    {
        List<string> result = new List<string>();



        if (Directory.Exists(path))
        {
            // Alt qovluqları əlavə edir
            foreach (var dir in Directory.GetDirectories(path))
            {
                result.Add(Path.GetFileName(dir) + "/"); // '/' qovluq olduğunu göstərmək üçün
            }

            // Faylları əlavə edir
            foreach (var file in Directory.GetFiles(path))
            {
                result.Add(Path.GetFileName(file));
            }
        }

        return result;
    }

    void AddItem(string name, string icon, string type, string path, ListBox ThisLst)
    {
        #region Method_Description
        //<Stack>
        //    <stackIconName>
        //        <Image/>
        //        <Label/>
        //    </stackIconName>
        //    <Label>
        //          Title
        //    </Label>
        //</Stack>
        //
        //tesviri 
        //[file icon | report1.docx]   [Title]
        //|____ stackIconName _____|   |____|=> txtType
        //|______________ stack ______________|=> stack

        #endregion

        if (ThisLst == listBox1 && type != "Back")
        {
            textBox.Text = path;
        }
        
        string BgColor = "#FFFFFFFF";
        if (type == "Back")
        {
            BgColor = "silver";
        }
        else 
        { 
            //list boxda movude satir sayi
            int count = ThisLst.Items.Count;
            if (count % 2 == 0)
            {
                BgColor = "#FFEEEEEE";
            }
        }


        //============= Main Stack left ==============//
        StackPanel stackIconName = new StackPanel
        {
            Orientation = Orientation.Horizontal,
        };

        Image img = new Image
        {
            Source = new BitmapImage(new Uri($"Icons/{icon}.png", UriKind.Relative)),
            Width = 16,
            Height = 16,
            Margin = new Thickness(0, 0, 5, 0)
        };

        TextBlock txtName = new TextBlock
        {
            Text = name,
        };

        stackIconName.Children.Add(img);
        stackIconName.Children.Add(txtName);

        //============= Main Stack right ==============//
     
        TextBlock txtType = new TextBlock
        {
            Text = type,
        };
        

        if (type == "Back") 
            txtType.Text = " ";


        Grid grid = new Grid
            {
                Width = 530,
                Background = (SolidColorBrush)(new BrushConverter().ConvertFrom(BgColor)),
            };

        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        Grid.SetColumn(stackIconName, 0);
        Grid.SetColumn(txtType, 1);
        
        grid.Children.Add(stackIconName);
        grid.Children.Add(txtType);




        //============= create list item  ==============//
        ListBoxItem item = new ListBoxItem
        {
            Content = grid
            
        };

        //============= add left and right to main stack  ==============//
        ThisLst.Items.Add(item);

        item.MouseDoubleClick += (s, e) =>
        {
            Grid g = (Grid)item.Content;

            // StackPanel içərisindən txtName tap
            StackPanel stackIconName = (StackPanel)g.Children[0];
            TextBlock txtName = (TextBlock)stackIconName.Children[1];

            // txtType Grid-də ikinci child-dir
            TextBlock txtType = (TextBlock)g.Children[1];

            // Funksiyanı çağır
            GoItemPath(txtName.Text, txtType.Text);
        };

    }

}