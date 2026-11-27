using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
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
            }
        }

        // ---------------------------------

        public Student EditedStudent
        {
            // Csak setterrel rendelkező tulajdonság: akkor fut le, amikor Save után visszajövünk az EditPage-ről
            set
            {
                if(value  != null)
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
            /// TODO
        }
    }
}
