using System;
using System.Collections.Generic;

namespace ОТЗЫВЫ.App
{
    public class Review
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
    }
    public static class ReviewStorage
    {
        private static List<Review> reviews = new List<Review>();

        public static void Add(Review review)
        {
            reviews.Add(review);
        }

        public static List<Review> GetAll()
        {
            return reviews;
        }
    }
}