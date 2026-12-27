using System;
using System.Collections.Generic;

namespace ChessBot
{
        public class Opening
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Moves { get; set; }
        public string Category { get; set; }

        // Конструктор (именно его не хватало!)
        public Opening(int id, string name, string moves, string category)
        {
            Id = id;
            Name = name;
            Moves = moves;
            Category = category;
        }

        // Текст для карточки в Telegram
        public string ToHtml()
        {
            return $"♟ <b>{Name}</b>\n" +
                   $"➡️ Ходы: <code>{Moves}</code>\n" +
                   $"📂 Категория: {Category}";
        }
    }
    public class OpeningCatalog
    {
        private List<Opening> _openings = new List<Opening>();

        public OpeningCatalog()
        {
            FillWithDefaults();
        }

        public List<Opening> GetAll()
        {
            return _openings;
        }

        public Opening GetById(int id)
        {
            foreach (var o in _openings)
            {
                if (o.Id == id) return o;
            }
            return null;
        }

        public List<Opening> Search(string query)
        {
            var result = new List<Opening>();
            if (string.IsNullOrWhiteSpace(query)) return _openings;

            string q = query.Trim().ToLower();
            foreach (var o in _openings)
            {
                if (o.Name.ToLower().Contains(q) ||
                    o.Moves.ToLower().Contains(q) ||
                    o.Category.ToLower().Contains(q))
                {
                    result.Add(o);
                }
            }
            return result;
        }

        public List<Opening> ByCategory(string category)
        {
            var result = new List<Opening>();
            foreach (var o in _openings)
            {
                if (o.Category.ToLower() == category.ToLower())
                    result.Add(o);
            }
            return result;
        }

        public List<string> GetCategories()
        {
            var result = new List<string>();
            foreach (var o in _openings)
            {
                if (!result.Contains(o.Category))
                    result.Add(o.Category);
            }
            result.Sort();
            return result;
        }

        private void FillWithDefaults()
        {
            AddNew("Испанская партия", "1.e4 e5 2.Nf3 Nc6 3.Bb5", "Открытые");
            AddNew("Итальянская партия", "1.e4 e5 2.Nf3 Nc6 3.Bc4", "Открытые");
            AddNew("Шотландская партия", "1.e4 e5 2.Nf3 Nc6 3.d4", "Открытые");
            AddNew("Дебют четырёх коней", "1.e4 e5 2.Nf3 Nc6 3.Nc3 Nf6", "Открытые");
            AddNew("Русская партия", "1.e4 e5 2.Nf3 Nf6", "Открытые");
            AddNew("Венская партия", "1.e4 e5 2.Nc3", "Открытые");
            AddNew("Королевский гамбит", "1.e4 e5 2.f4", "Открытые");

            AddNew("Сицилианская защита", "1.e4 c5", "Полуоткрытые");
            AddNew("Французская защита", "1.e4 e6", "Полуоткрытые");
            AddNew("Защита Каро-Канн", "1.e4 c6", "Полуоткрытые");
            AddNew("Защита Алехина", "1.e4 Nf6", "Полуоткрытые");
            AddNew("Скандинавская защита", "1.e4 d5", "Полуоткрытые");
            AddNew("Защита Пирца-Уфимцева", "1.e4 d6 2.d4 Nf6", "Полуоткрытые");

            AddNew("Ферзевый гамбит", "1.d4 d5 2.c4", "Закрытые");
            AddNew("Защита Грюнфельда", "1.d4 Nf6 2.c4 g6 3.Nc3 d5", "Закрытые");
            AddNew("Защита Нимцовича", "1.d4 Nf6 2.c4 e6 3.Nc3 Bb4", "Закрытые");
            AddNew("Славянская защита", "1.d4 d5 2.c4 c6", "Закрытые");
            AddNew("Каталонское начало", "1.d4 Nf6 2.c4 e6 3.g3", "Закрытые");
            AddNew("Защита Бенони", "1.d4 Nf6 2.c4 c5", "Закрытые");

            AddNew("Английское начало", "1.c4", "Фланговые");
            AddNew("Дебют Рети", "1.Nf3", "Фланговые");
            AddNew("Дебют Берда", "1.f4", "Фланговые");
            AddNew("Дебют Сокольского", "1.b4", "Фланговые");
        }

        private void AddNew(string name, string moves, string category)
        {
            int newId = _openings.Count + 1;
            var opening = new Opening(newId, name, moves, category);
            _openings.Add(opening);
        }
    }
}