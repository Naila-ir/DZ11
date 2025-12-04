namespace Tumakov13.Classes
{
    internal class BuildingCollection
    {
        private readonly Building[] _buildings = new Building[10];
        private int _count = 0;

        public void Add(Building building)
        {
            if (_count >= _buildings.Length)
                throw new InvalidOperationException("Коллекция зданий заполнена.");
            _buildings[_count++] = building;
        }

        // Индексатор, возвращающий здание по его номеру (Домашнее задание 13.2)
        public Building this[int buildingNumber]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (_buildings[i].BuildingNum == buildingNumber)
                        return _buildings[i];
                }
                throw new IndexOutOfRangeException("Здание с таким номером не найдено.");
            }
        }
    }
}
