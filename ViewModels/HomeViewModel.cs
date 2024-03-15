using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GymTracker.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymTracker.ViewModels
{
    public partial class HomeViewModel : ObservableObject

    {


       
      

        public HomeViewModel()
        {
            Items = new ObservableCollection<string>();
        }


        [ObservableProperty]
        ObservableCollection<string> items;

        [ObservableProperty]
        string text;


        [RelayCommand]
        void Add()
        {

            Items.Add(Text);
            Text = string.Empty;
        }


        [RelayCommand]
        void Delete(string s)
        {
            if (Items.Contains(s))
            {
                Items.Remove(s);
            }
            
        }

        [RelayCommand]
        async Task Click(string s)
        {
            await Shell.Current.GoToAsync($"{nameof(EntryPage)}?Text={s}");


        }



    }
}
