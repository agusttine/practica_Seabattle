using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeaBattle.Models
{
    public class Ship
    {
        /// <summary>
        /// название корабля
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// размер корабля в палубах
        /// </summary>
        public int Size { get; set; }
        /// <summary>
        /// Оставшиеся палубы
        /// </summary>
        public int Health { get; private set; }
        /// <summary>
        /// Проверяет, уничтожен ли корабль
        /// </summary>
        public bool IsDestroyed
        {
            get {  return Health <= 0; }
        }
        /// <summary>
        /// Координаты клеток, которые занимает корабль
        /// </summary>
        public List<Cell> Cells { get; set; }
        /// <summary>
        /// Создает новый корабль
        /// </summary>
        /// <param name="name">назавание</param>
        /// <param name="size">кол-во палуб</param>
        public Ship(string name, int size)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new System.ArgumentException("Название корабля не задано");
            if (size <= 0)
                throw new System.ArgumentException("Размер корабля должен быть больше нуля");
            Name = name;
            Size = size;
            Health = size;
            Cells = new List<Cell>();
        }
        /// <summary>
        /// наносит повреждение кораблю
        /// </summary>
        public void TakeDamage()
        {
            if (Health > 0)
                Health--;
        }
        /// <summary>
        /// Восстанавливает здоровье корабля при загрузке игры.
        /// </summary>
        public void RestoreHealth(int health)
        {
            if (health < 0)
                health = 0;

            if (health > Size)
                health = Size;

            Health = health;
        }

        /// <summary>
        /// Проверяет, уничтожен ли корабль.
        /// </summary>
        public bool CheckDestroyed()
        {
            return IsDestroyed;
        }
    }
}
