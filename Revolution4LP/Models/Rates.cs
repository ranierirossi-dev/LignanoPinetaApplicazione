using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Revolution4LP.Models
{
    public class RatesRequest
    {
        public string token { get; set; }
        public string from { get; set; }
        public string to { get; set; }
    }

    public class dataRate
    {
        public string date { get; set; }
        public List<roomRate> rooms { get; set; }
    }

    public class roomRate
    {
        public string code { get; set; }
        public double rate { get; set; }
    }
    public class RateResponse
    {
        public int code { get; set; }
        public string message { get; set; }
        public List<dataRate> data { get; set; }
    }

    public class Rate4Program
    {
        public DateTime date { get; set; }
        public double light { get; set; }
        public double vip { get; set; }
        public double elite { get; set; }

    }
    public class rateRevenue
    {
        public int id { get; set; }
        public DateTime data { get; set; }
        public string code { get; set; }

        public string sub { get; set; }
        public double intera { get; set; }
        public double mezza { get; set; }

    }
}