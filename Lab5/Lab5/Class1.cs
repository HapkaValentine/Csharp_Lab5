using System;

namespace Lab5
{
    public class Exhibit
    {
        private int _id;
        private string _name;
        private string _epoch;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Epoch
        {
            get { return _epoch; }
            set { _epoch = value; }
        }

        public Exhibit() { }

        public Exhibit(int id, string name, string epoch)
        {
            _id = id;
            _name = name;
            _epoch = epoch;
        }

        public override string ToString()
        {
            return $"ID: {_id} | Название: {_name} | Эпоха: {_epoch}";
        }
    }

    public class Visitor
    {
        private int _id;
        private string _fullName;
        private string _city;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string FullName
        {
            get { return _fullName; }
            set { _fullName = value; }
        }

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        public Visitor() { }

        public Visitor(int id, string fullName, string city)
        {
            _id = id;
            _fullName = fullName;
            _city = city;
        }

        public override string ToString()
        {
            return $"ID: {_id} | ФИО: {_fullName} | Город: {_city}";
        }
    }

    public class Ticket
    {
        private int _id;
        private int _exhibitId;
        private int _visitorId;
        private DateTime _date;
        private decimal _price;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int ExhibitId
        {
            get { return _exhibitId; }
            set { _exhibitId = value; }
        }

        public int VisitorId
        {
            get { return _visitorId; }
            set { _visitorId = value; }
        }

        public DateTime Date
        {
            get { return _date; }
            set { _date = value; }
        }

        public decimal Price
        {
            get { return _price; }
            set { _price = value; }
        }

        public Ticket() { }

        public Ticket(int id, int exhibitId, int visitorId, DateTime date, decimal price)
        {
            _id = id;
            _exhibitId = exhibitId;
            _visitorId = visitorId;
            _date = date;
            _price = price;
        }

        public override string ToString()
        {
            return $"ID: {_id} | ID Экспоната: {_exhibitId} | ID Посетителя: {_visitorId} | Дата: {_date:dd.MM.yyyy} | Цена: {_price} руб.";
        }
    }
}