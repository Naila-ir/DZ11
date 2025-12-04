namespace Tumakov14.Classes
{
    [DeveloperInfo("Денисенко Вадим", "ООО ЖизньМоя")]
    internal class Building
    {
        private static int _lastBuildingNum = 1;
        public int BuildingNum { get; }
        public double Height { get; set; }
        public int Floors { get; set; }
        public int Apartments { get; set; }
        public int Entrances { get; set; }

        public Building(double height, int floors, int apartments, int entrances)
        {
            BuildingNum = CreatBuildingNum();
            Height = height;
            Floors = floors;
            Apartments = apartments;
            Entrances = entrances;
        }

        /// <summary> Генерирует уникальный номер здания </summary>
        private static int CreatBuildingNum()
        {
            return _lastBuildingNum++;
        }

        /// <summary> Высота этажа </summary>
        public double FloorHeight
        {
            get { return Math.Round(Height / Floors, 2); }
        }

        /// <summary> Количество квартир в подъезде </summary>
        public int ApartmentsPerEntrance
        {
            get { return Apartments / Entrances; }
        }

        /// <summary> Количество квартир на этаже </summary>
        public int ApartmentsPerFloor
        {
            get { return Apartments / Floors; }
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Здание №{BuildingNum}");
            Console.WriteLine($"Высота: {Height} м");
            Console.WriteLine($"Количество этажей: {Floors}");
            Console.WriteLine($"Количество квартир: {Apartments}");
            Console.WriteLine($"Количество подъездов: {Entrances}");
            Console.WriteLine($"Высота этажа: {FloorHeight} м");
            Console.WriteLine($"Количество квартир в подъезде: {ApartmentsPerEntrance}");
            Console.WriteLine($"Количество квартир на этаже: {ApartmentsPerFloor}");
            Console.WriteLine();
        }
    }
}
