﻿using System;
using System.Collections.Generic;
using MOVIETICKETBOOKINGSYSTEM.Exceptions;
using MOVIETICKETBOOKINGSYSTEM.Interfaces;
using MOVIETICKETBOOKINGSYSTEM.Models;
using MOVIETICKETBOOKINGSYSTEM.Services;
using MOVIETICKETBOOKINGSYSTEM.Details; 

namespace MOVIETICKETBOOKINGSYSTEM;

public class Program
{
    public static void Main()
    {
        Console.WriteLine("Program Started\n");
        try
        {
            // 1. Initialize services before processing bookings
            IPaymentService paymentService = new UpiPaymentService();
            INotificationService notificationService = new EmailNotificationService();
            FileService fileService = new FileService();
            BookingService bookingService = new BookingService(paymentService, notificationService, fileService);

            // 2. Loop through and execute the bookings
            foreach (var booking in Data.MovieBookings)
            {
                Console.WriteLine($"Movie: {booking.MovieName}");
                Console.WriteLine($"Theatre: {booking.Theatre}");
                Console.WriteLine($"Customer: {booking.CustomerName}");
                Console.WriteLine($"Show Time: {booking.ShowTime}");
                Console.WriteLine($"Price: {booking.TicketPrice}");
                Console.WriteLine($"Payment: {booking.PaymentMethod}");
                Console.WriteLine(new string('-', 30));

                
                
            }
            
            Console.WriteLine("\n--- Booking History ---");
            fileService.DisplayBookingHistory();
        }
        catch (BookingException ex)
        {
            Console.WriteLine($"Booking Error : {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"System Error: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("\nApplication Closed");
        }
    }
}