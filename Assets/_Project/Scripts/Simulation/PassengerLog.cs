using System;
using System.Collections.Generic;
using System.Globalization;
using IronCaravan.Collections;

namespace TrenOyunu.Simulation
{
    /// <summary>
    /// Everybody who boarded today, in the order the player wants. Each way of sorting is used where it fits:
    /// quick sort for the numbers, because no two are equal; merge sort for the other columns, because equal rows keep
    /// their last order; insertion sort when passengers are added, because the list is nearly sorted then.
    /// </summary>
    public sealed class PassengerLog
    {
        private static readonly CompareInfo Turkish = CultureInfo.GetCultureInfo("tr-TR").CompareInfo;

        private readonly List<Passenger> _passengers = new List<Passenger>(1024);
        private Comparison<Passenger> _order;

        public PassengerLog(PassengerService service)
        {
            _order = OrderOf(Column, IsDescending);
            service.Boarded += (passenger, _) => Add(passenger);
            service.GotOff += (_, _) => Version++;
            service.WentBack += (_, _) => RemoveWaiting();
        }

        public int Count => _passengers.Count;
        public Passenger this[int index] => _passengers[index];

        public PassengerColumn Column { get; private set; } = PassengerColumn.Number;
        public bool IsDescending { get; private set; } = true; // The newest passengers first.

        /// <summary>Changes whenever the list looks different.</summary>
        public int Version { get; private set; }

        /// <summary>Sorts by a column. Choosing the same column again turns the order around.</summary>
        public void SortBy(PassengerColumn column)
        {
            IsDescending = column == Column && !IsDescending;
            Column = column;
            _order = OrderOf(column, IsDescending);
            if (column == PassengerColumn.Number) Sorting.QuickSort(_passengers, _order);
            else Sorting.MergeSort(_passengers, _order);
            Version++;
        }

        /// <summary>Call it after everybody got off: happy and angry people may have to move to another place.</summary>
        internal void Update()
        {
            if (Column == PassengerColumn.State) Sorting.InsertionSort(_passengers, _order);
        }

        private void Add(Passenger passenger)
        {
            _passengers.Add(passenger);
            Sorting.InsertionSort(_passengers, _order);
            Version++;
        }

        /// <summary>After a rewind the riders stand on the platform again.</summary>
        private void RemoveWaiting()
        {
            int kept = 0;
            for (int i = 0; i < _passengers.Count; i++)
                if (_passengers[i].State != PassengerState.Waiting) _passengers[kept++] = _passengers[i];
            _passengers.RemoveRange(kept, _passengers.Count - kept);
            Version++;
        }

        private static Comparison<Passenger> OrderOf(PassengerColumn column, bool descending)
        {
            if (descending) return (a, b) => Compare(b, a, column);
            return (a, b) => Compare(a, b, column);
        }

        private static int Compare(Passenger a, Passenger b, PassengerColumn column)
        {
            switch (column)
            {
                case PassengerColumn.Name: return Turkish.Compare(a.Name, b.Name);
                case PassengerColumn.Destination: return Turkish.Compare(StationNames.Of(a.Destination), StationNames.Of(b.Destination));
                case PassengerColumn.Fare: return a.Fare.CompareTo(b.Fare);
                case PassengerColumn.State: return ((int)a.State).CompareTo((int)b.State);
                default: return a.Number.CompareTo(b.Number);
            }
        }
    }
}
