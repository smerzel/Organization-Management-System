//using GMap.NET;
//using GMap.NET.MapProviders;
//using GMap.NET.WindowsPresentation;
//using System.Windows;
//using System.Windows.Media;
//using System.Windows.Shapes;


//namespace PL
//{
//    public static class MapHelper
//    {
//        // Registered attached property - מפעילה את המפה כאשר הערך נקבע ל־true ב־XAML
//        public static readonly DependencyProperty EnableMapInitProperty =
//            DependencyProperty.RegisterAttached(
//                "EnableMapInit",
//                typeof(bool),
//                typeof(MapHelper),
//                new PropertyMetadata(false, OnEnableMapInitChanged));

//        public static void SetEnableMapInit(DependencyObject element, bool value)
//        {
//            element.SetValue(EnableMapInitProperty, value);
//        }

//        public static bool GetEnableMapInit(DependencyObject element)
//        {
//            return (bool)element.GetValue(EnableMapInitProperty);
//        }

//        private static void OnEnableMapInitChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
//        {
//            if (d is GMapControl map && (bool)e.NewValue)
//            {
//                InitMap(map);
//            }
//        }

//        private static void InitMap(GMapControl map)
//        {
//            // בוחר ספק מפה (OpenStreetMap חינמי)
//            map.MapProvider = GMapProviders.OpenStreetMap;

//            // הגדרות זום
//            map.MinZoom = 2;
//            map.MaxZoom = 18;
//            map.Zoom = 13;

//            // מיקום מרכז המפה - לדוגמה תל אביב
//            var volunteerLocation = new PointLatLng(32.0853, 34.7818);

//            map.Position = volunteerLocation;
//            map.ShowCenter = false;
//            map.CanDragMap = true;

//            // יצירת שכבת סמנים
//            var markersOverlay = new GMapOverlay("markers");

//            // סימון מיקום המתנדב (כחול)
//            markersOverlay.Markers.Add(CreateMarker(volunteerLocation, Brushes.Blue, "מתנדב"));

//            // סימון מיקום קריאה (אדום) - לדוגמה ראשון לציון
//            var callLocation = new PointLatLng(32.0606, 34.8890);
//            markersOverlay.Markers.Add(CreateMarker(callLocation, Brushes.Red, "קריאה"));

//            map.Overlays.Add(markersOverlay);

//            // יצירת שכבת מסלולים וקווים
//            var routesOverlay = new GMapOverlay("routes");

//            // קו אווירי בין המתנדב לקריאה
//            var route = new GMapRoute(new List<PointLatLng> { volunteerLocation, callLocation })
//            {
//                Stroke = new Pen(Brushes.Green, 2)
//            };

//            routesOverlay.Routes.Add(route);

//            map.Overlays.Add(routesOverlay);
//        }

//        private static GMapMarker CreateMarker(PointLatLng position, Brush color, string tooltip)
//        {
//            return new GMapMarker(position)
//            {
//                Shape = new Ellipse
//                {
//                    Width = 10,
//                    Height = 10,
//                    Stroke = Brushes.Black,
//                    StrokeThickness = 1.5,
//                    Fill = color,
//                    ToolTip = tooltip
//                }
//            };
//        }
//    }
//}
