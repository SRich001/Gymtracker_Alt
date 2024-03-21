using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GymTracker.Views;
using GymTracker.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymTracker.ViewModels
{
    
    [QueryProperty(nameof(Text), nameof(Text))]
       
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
        void Recieved()
        {
            if (string.IsNullOrWhiteSpace(Text))
                {
                return;
            }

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
            
            await Shell.Current.GoToAsync(nameof(EntryPage));

        }


        [RelayCommand]
        async Task Edit(string s)
        {
            await Shell.Current.GoToAsync($"{nameof(EditPage)}?Text={s}");
        }
        


    }
}
