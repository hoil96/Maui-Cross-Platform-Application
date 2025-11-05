
using Microsoft.Maui.Controls;
using Microcharts;
using SkiaSharp;
using System.Collections.Generic;
using System.Linq;

namespace Assessement2;


public partial class ChartsPage : ContentPage
    {
        private readonly List<Farm> _livestock;

        public ChartsPage(List<Farm> livestock)
        {
            InitializeComponent();
            _livestock = livestock;
            LoadCharts();
        }

        private void LoadCharts()
        {
            if (_livestock == null || _livestock.Count == 0)
                return;

            // 🐄 Bar chart - livestock count by type
            var typeGroups = _livestock.GroupBy(x => x.GetType().Name)
                                       .Select(g => new ChartEntry(g.Count())
                                       {
                                           Label = g.Key,
                                           ValueLabel = g.Count().ToString(),
                                           Color = SKColor.Parse("#4CAF50")
                                       }).ToList();

            TypeChart.Chart = new BarChart
            {
                Entries = typeGroups,
                LabelTextSize = 30,
                BackgroundColor = SKColor.Parse("#00000000")
            };

            // 🎨 Pie chart - livestock by colour
            var colourGroups = _livestock.GroupBy(x => x.Colour)
                                         .Select(g => new ChartEntry(g.Count())
                                         {
                                             Label = g.Key ?? "Unknown",
                                             ValueLabel = g.Count().ToString(),
                                             Color = GetRandomColor()
                                         }).ToList();

            ColourChart.Chart = new DonutChart
            {
                Entries = colourGroups,
                LabelTextSize = 30,
                BackgroundColor = SKColor.Parse("#00000000")
            };

            // 💰 Line chart - profit per animal
            var profitEntries = _livestock.Select(x => new ChartEntry((float)x.Profit)
            {
                Label = $"{x.GetType().Name} #{x.Id}",
                ValueLabel = $"{x.Profit:F1}",
                Color = SKColor.Parse("#2196F3")
            }).ToList();

            ProfitChart.Chart = new LineChart
            {
                Entries = profitEntries,
                LabelTextSize = 25,
                LineMode = LineMode.Straight,
                BackgroundColor = SKColor.Parse("#00000000")
            };
        }

        private SKColor GetRandomColor()
        {
            var random = new System.Random();
            return new SKColor((byte)random.Next(256),
                               (byte)random.Next(256),
                               (byte)random.Next(256));
        }
    }

