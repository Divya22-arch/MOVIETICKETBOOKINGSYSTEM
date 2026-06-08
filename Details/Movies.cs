namespace MOVIETICKETBOOKINGSYSTEM.Details;

    public class Movies
    {
        public string MovieName { get; set; }
        public string Theatre { get; set; }
        public string ShowTime { get; set; }
        public string CustomerName{get ; set;}
        public decimal TicketPrice{get; set;}
        public string PaymentMethod{get; set;}

        
        public Movies(string movieName, string theatre, string showTime ,string customerName,decimal  ticketprice, string paymentMethod)
        {
            MovieName = movieName;
            Theatre = theatre;
            ShowTime = showTime;
            CustomerName = customerName;
            TicketPrice = ticketprice;
            PaymentMethod = paymentMethod;
        }
    }
