using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Input;
using Xamarin.Forms;

namespace Vidal.ViewModel
{
    public class OrderViewModel : BaseViewModel
    {

        public OrderViewModel()
        {
            MenuList = GetMenu();
        }
        public List<Pick> MenuList { get; set; }

        public ICommand BackCommand => new Command(() => Application.Current.MainPage.Navigation.PopAsync());



        private List<Pick> GetMenu()
        {
            return new List<Pick>
            {
                new Pick { Title = "Facemask", Image="Facemask.jpg", Description="A thing you can use in this time", Price="₱200.00"},
                new Pick { Title = "Beret Hats", Image="BeretHats.jpg", Description="The beret and the owner are one", Price="₱200.00"},
                new Pick {Title = "Daisy Knitted Top" , Image="AngelaTop.jpg", Description="A stretchy and knitted fabric that can fit to all sizes ", Price="₱200.00"},
                new Pick { Title = "Lace Collar Top", Image="AstraTop.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱200.00"},
                new Pick { Title = "Long Lace Collar Top", Image="StaceyTop.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱200.00"},
                new Pick {Title = "Dani Polo" , Image="RoseTop.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱200.00"},
                new Pick { Title = "Tennis Skirt", Image="Skirts.jpg", Description="A brandnew and high quality item that can fit to all sizes", Price="₱250.00"},
                new Pick { Title = "Baby Doll Dress", Image="Dress.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱300.00"},
                new Pick {Title = "Hayacinth Dress" , Image="Hayacinth.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱200.00"},
                new Pick { Title = "Blazer Polo", Image="Bea.jpg", Description="A brandnew and high quality item that can fit to all sizes", Price="₱350.00"},
                new Pick { Title = "Blue Plaid Set", Image="Althea.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱350.00"},
                new Pick {Title = "Faye Set", Image="Faye.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱400.00"},
                new Pick { Title = "Yuri Set", Image="Yuri.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱400.00"},
                new Pick { Title = "Charlotte Set", Image="Charlotte.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱400.00"},
                new Pick {Title = "Nathalia Set" , Image="Nathalia.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱400.00"},
                new Pick { Title = "String Set", Image="Precious.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱350.00"},
                new Pick { Title = "Deceweh", Image="Deceweh.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱100.00"},
                new Pick { Title = "Kristine", Image="Kristine.jpg", Description="A brandnew and high quality item that can fit to small, medium and large", Price="₱450.00"}
            };
        }
    }
}
