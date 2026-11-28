using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace mobilprog_zhgyak1
{
    [QueryProperty(nameof(EditedStudent), "editedStudent")]
    public partial class MainPageViewModel : ObservableObject
    {
        public ObservableCollection<Student> ActiveStudents {  get; set; }
        public ObservableCollection<Student> PassiveStudents { get; set; }

        // Ide kerül az a hallgató, akire rákattintott a felhasználó bármelyik listában.
        [ObservableProperty]
        Student selectedStudent;

        //ctor
        public MainPageViewModel()
        {
            ActiveStudents = new ObservableCollection<Student>();
            PassiveStudents = new ObservableCollection<Student>();
        }

        //A [RelayCommand] ebből a metódusból automatikusan csinál egy "DeleteSelectedCommand" nevű parancsot, amit XAML-ben rá tudunk kötni a Delete gombra!
        [RelayCommand]
        void DeleteSelected()
        {
            if (SelectedStudent != null) // nagy betus!!
            {
                // Mindkettőből megpróbáljuk törölni – amelyikben nincs benne, ott nem csinál semmit (nem dob hibát)
                ActiveStudents.Remove(SelectedStudent);
                PassiveStudents.Remove(SelectedStudent);
                SelectedStudent = null; // Törlés után már nincs kiválasztva senki
                OnPropertyChanged(nameof(AllStudentsAverage));
            }
            else
            {
                WeakReferenceMessenger.Default.Send("Select an item to delete!");
            }
        }

        // ---------------------------------

        public Student EditedStudent
        {
            // Csak setterrel rendelkező tulajdonság: akkor fut le, amikor Save után visszajövünk az EditPage-ről
            set
            {
                if(value != null)
                {
                    if (SelectedStudent != null)
                    {
                        DeleteSelected();
                    }

                    if (value.IsActive)
                    {
                        ActiveStudents.Add(value);
                    }
                    else
                    {
                        PassiveStudents.Add(value);
                    }

                    OnPropertyChanged(nameof(AllStudentsAverage));
                }
            }
        }


        [RelayCommand]
        async Task NewStudentAsync()
        {
            SelectedStudent = null; // Fontos! Így visszatéréskor nem törli ki az előzőleg kijelölt hallgatót
            await Shell.Current.GoToAsync("edit", new ShellNavigationQueryParameters()
            {
                {"student", new Student() }
            });
        }

        [RelayCommand]
        async Task EditStudentAsync()
        {
            await Shell.Current.GoToAsync("edit", new ShellNavigationQueryParameters()
            {
                {"student", SelectedStudent.GetCopy() }
            });
        }

        public double AllStudentsAverage
        {
            get
            {
                if (ActiveStudents.Count + PassiveStudents.Count > 0)
                {
                    // .Concat() összefűzi a két listát egybe, .Average() pedig átlagolja az Average mezőjüket
                    return ActiveStudents.Concat(PassiveStudents).Average(s => s.Average);
                }
                else return 0;
            }
        }

        // A MainPage.xaml-ben a "Share average grade" gomb erre a ShareAverageCommand-ra van kötve
        [RelayCommand]
        async Task ShareAverageAsync()
        {
            await Share.Default.RequestAsync(new ShareTextRequest()
            {
                // Megnyitja a rendszer megosztás ablakát egy szöveges üzenettel
                Text = "Average grade of all students: " + AllStudentsAverage
            });
        }

        // Általános mentés: bármilyen hallgató-gyűjteményt (IEnumerable<Student>) kiír JSON szövegként a megadott fájlba
        public void SaveToJson(IEnumerable<Student> students, string filename)
        {
            File.WriteAllText(Path.Combine(FileSystem.Current.AppDataDirectory, filename), JsonSerializer.Serialize(students));
        }

        // Rövidített mentés: összefűzi az aktív és passzív hallgatókat, és meghívja a fenti metódust
        public void SaveToJson(string filename)
        {
            SaveToJson(ActiveStudents.Concat(PassiveStudents), filename);
        }

        public void LoadFromJson(string filename)
        {
            string path = Path.Combine(FileSystem.Current.AppDataDirectory, filename);
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                List<Student> sList = JsonSerializer.Deserialize<List<Student>>(json);
                if(sList != null && sList.Count > 0)
                {
                    foreach(var item in sList)
                    {
                        if (item.IsActive)
                        {
                            ActiveStudents.Add(item);
                        }
                        else
                        {
                            PassiveStudents.Add(item);
                        }
                    }
                    OnPropertyChanged(nameof(AllStudentsAverage));
                }
            }
        }

        [RelayCommand]
        async Task ShareListAsync()
        {
            SaveToJson(ActiveStudents, "activeStudents.json");

            await Share.Default.RequestAsync(new ShareFileRequest()
            {
                File = new ShareFile(Path.Combine(FileSystem.Current.AppDataDirectory, "activeStudents.json"))
            });
        }
    }
}
