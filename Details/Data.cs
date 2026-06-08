using System.Collections.Generic;
using MOVIETICKETBOOKINGSYSTEM.Models;
namespace MOVIETICKETBOOKINGSYSTEM.Details;


    public static class Data
    {
        public static List<Movies> MovieBookings = new List<Movies>()
    
    
        {
            new Movies("OG","PVR Cinemas","Divya","10:00 AM",250,"UPI"),

            new Movies("Pushpa 2","INOX","Rahul","01:30 PM",300 ,"Credit Card"),

            new Movies("Salaar","Asian Cinemas","Priya","06:00 PM",280,"Cash")
        };
    }
