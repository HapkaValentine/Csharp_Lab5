using ClosedXML.Excel;
using Lab5;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Lab5
{
    public class MuseumManager
    {
        private List<Exhibit> _exhibits;
        private List<Visitor> _visitors;
        private List<Ticket> _tickets;

        public List<Exhibit> Exhibits { get { return _exhibits; } }
        public List<Visitor> Visitors { get { return _visitors; } }
        public List<Ticket> Tickets { get { return _tickets; } }

        public MuseumManager()
        {
            _exhibits = new List<Exhibit>();
            _visitors = new List<Visitor>();
            _tickets = new List<Ticket>();
        }

        public void LoadData(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл базы данных не найден!", path);

            using (XLWorkbook workbook = new XLWorkbook(path))
            {
                _exhibits.Clear();
                IXLWorksheet sheetEx = workbook.Worksheet("Экспонаты");
                foreach (IXLRow row in sheetEx.RowsUsed().Skip(1))
                {
                    _exhibits.Add(new Exhibit(
                        row.Cell(1).GetValue<int>(),
                        row.Cell(2).GetValue<string>(),
                        row.Cell(3).GetValue<string>()
                    ));
                }

                _visitors.Clear();
                IXLWorksheet sheetVis = workbook.Worksheet("Посетители");
                foreach (IXLRow row in sheetVis.RowsUsed().Skip(1))
                {
                    _visitors.Add(new Visitor(
                        row.Cell(1).GetValue<int>(),
                        row.Cell(2).GetValue<string>(),
                        row.Cell(3).GetValue<string>()
                    ));
                }

                _tickets.Clear();
                IXLWorksheet sheetTic = workbook.Worksheet("Билеты");
                foreach (IXLRow row in sheetTic.RowsUsed().Skip(1))
                {
                    _tickets.Add(new Ticket(
                        row.Cell(1).GetValue<int>(),
                        row.Cell(2).GetValue<int>(),
                        row.Cell(3).GetValue<int>(),
                        row.Cell(4).GetValue<DateTime>(),
                        row.Cell(5).GetValue<decimal>()
                    ));
                }
            }
        }

        public void SaveData(string path)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet sheetEx = workbook.Worksheets.Add("Экспонаты");
                sheetEx.Cell(1, 1).Value = "ID";
                sheetEx.Cell(1, 2).Value = "Название";
                sheetEx.Cell(1, 3).Value = "Эпоха";
                for (int i = 0; i < _exhibits.Count; i++)
                {
                    sheetEx.Cell(i + 2, 1).Value = _exhibits[i].Id;
                    sheetEx.Cell(i + 2, 2).Value = _exhibits[i].Name;
                    sheetEx.Cell(i + 2, 3).Value = _exhibits[i].Epoch;
                }

                IXLWorksheet sheetVis = workbook.Worksheets.Add("Посетители");
                sheetVis.Cell(1, 1).Value = "ID";
                sheetVis.Cell(1, 2).Value = "ФИО";
                sheetVis.Cell(1, 3).Value = "Город";
                for (int i = 0; i < _visitors.Count; i++)
                {
                    sheetVis.Cell(i + 2, 1).Value = _visitors[i].Id;
                    sheetVis.Cell(i + 2, 2).Value = _visitors[i].FullName;
                    sheetVis.Cell(i + 2, 3).Value = _visitors[i].City;
                }

                IXLWorksheet sheetTic = workbook.Worksheets.Add("Билеты");
                sheetTic.Cell(1, 1).Value = "ID";
                sheetTic.Cell(1, 2).Value = "ID Экспоната";
                sheetTic.Cell(1, 3).Value = "ID Посетителя";
                sheetTic.Cell(1, 4).Value = "Дата";
                sheetTic.Cell(1, 5).Value = "Цена";
                for (int i = 0; i < _tickets.Count; i++)
                {
                    sheetTic.Cell(i + 2, 1).Value = _tickets[i].Id;
                    sheetTic.Cell(i + 2, 2).Value = _tickets[i].ExhibitId;
                    sheetTic.Cell(i + 2, 3).Value = _tickets[i].VisitorId;
                    sheetTic.Cell(i + 2, 4).Value = _tickets[i].Date;
                    sheetTic.Cell(i + 2, 5).Value = _tickets[i].Price;
                }

                workbook.SaveAs(path);
            }
        }

        public bool DeleteExhibit(int id)
        {
            Exhibit ex = _exhibits.FirstOrDefault(e => e.Id == id);
            if (ex != null) { _exhibits.Remove(ex); return true; }
            return false;
        }

        public bool DeleteVisitor(int id)
        {
            Visitor vis = _visitors.FirstOrDefault(v => v.Id == id);
            if (vis != null) { _visitors.Remove(vis); return true; }
            return false;
        }

        public bool DeleteTicket(int id)
        {
            Ticket tic = _tickets.FirstOrDefault(t => t.Id == id);
            if (tic != null) { _tickets.Remove(tic); return true; }
            return false;
        }

        public decimal Query1_TotalRevenue()
        {
            return _tickets.Sum(t => t.Price);
        }

        public List<string> Query2_ExhibitsByVisitor(string visitorName)
        {
            return _tickets
                .Join(_visitors, t => t.VisitorId, v => v.Id, (t, v) => new { t, v })
                .Where(x => x.v.FullName.Contains(visitorName))
                .Join(_exhibits, tv => tv.t.ExhibitId, e => e.Id, (tv, e) => e.Name)
                .Distinct()
                .ToList();
        }

        public List<string> Query3_VisitorsByEpoch(string epoch)
        {
            return _tickets
                .Join(_visitors, t => t.VisitorId, v => v.Id, (t, v) => new { t, v })
                .Join(_exhibits, tv => tv.t.ExhibitId, e => e.Id, (tv, e) => new { tv, e })
                .Where(x => x.e.Epoch == epoch)
                .Select(x => x.tv.v.FullName)
                .Distinct()
                .ToList();
        }

        public decimal Query4_RenaissanceRevenueJune2023()
        {
            return _tickets
                .Join(_exhibits, t => t.ExhibitId, e => e.Id, (t, e) => new { t, e })
                .Where(x => x.e.Epoch == "Ренессанс" && x.t.Date.Month == 6 && x.t.Date.Year == 2023)
                .Sum(x => x.t.Price);
        }
    }
}