//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Numerics;
//using System.Runtime.Intrinsics.X86;
//using System.Text;
//using System.Threading.Tasks;

//namespace Уп_по_ИСРПО_Сборник_Шести_Задач
//{
//    public class User
//    {
//        public int Id { get; set; }
//        public string FirstName { get; set; }
//        public string LastName { get; set; }
//        public string Email { get; set; }
//        public string Phone { get; set; }
//        public DateTime RegistrationDate { get; set; }

//        public User(int id, string firstName, string lastName, string email, string phone)
//        {
//            Id = id;
//            FirstName = firstName;
//            LastName = lastName;
//            Email = email;
//            Phone = phone;
//            RegistrationDate = DateTime.Now;
//        }

//        public void DisplayUserInfo()
//        {
//            Console.WriteLine($"ID: {Id}");
//            Console.WriteLine($"Имя: {FirstName}");
//            Console.WriteLine($"Фамилия: {LastName}");
//            Console.WriteLine($"Email: {Email}");
//            Console.WriteLine($"Телефон: {Phone}");
//            Console.WriteLine($"Дата регистрации: {RegistrationDate:dd.MM.yyyy}");
//            Console.WriteLine(new string('-', 30));
//            Console.WriteLine();
//        }
//    }

//    // Класс для управления пользователями
//    public class UserManager
//    {
//        private List<User> users;
//        private int nextId;

//        public UserManager()
//        {
//            users = new List<User>();
//            nextId = 1;
//        }

//        public void AddUser(User user)
//        {
//            user.Id = nextId++;
//            users.Add(user);
//            Console.WriteLine($"Пользователь {user.FirstName} {user.LastName} успешно добавлен!");
//        }

//        public void DisplayAllUsers()
//        {
//            if (users.Count == 0)
//            {
//                Console.WriteLine("Пользователи не найдены.");
//                return;
//            }

//            Console.WriteLine("Список всех пользователей:");
//            foreach (var user in users)
//            {
//                user.DisplayUserInfo();
//            }
//        }

//        public User FindUserById(int id)
//        {
//            return users.Find(u => u.Id == id);
//        }

//        public void RemoveUser(int id)
//        {
//            var user = FindUserById(id);
//            if (user != null)
//            {
//                users.Remove(user);
//                Console.WriteLine($"Пользователь с ID {id} удален.");
//            }
//            else
//            {
//                Console.WriteLine($"Пользователь с ID {id} не найден.");
//            }
//        }

//    }

//    internal class Task1TouristAgency
//    {
//        static void Main(string[] args)
//        {
//            UserManager userManager = new UserManager();

//            User user1 = new User(1, "Иван", "Петров", "ivan@mail.ru", "+7-999-123-45-67");
//            User user2 = new User(1, "Иван", "Петров", "ivan@mail.ru", "+7-999-123-45-67");

//            // Добавление пользователей
//            userManager.AddUser(user1);
//            userManager.AddUser(user2);

//            Console.WriteLine();

//            // Отображение всех пользователей
//            userManager.DisplayAllUsers();

//            // Поиск пользователя по ID
//            Console.WriteLine("Поиск пользователя с ID 1:");
//            var foundUser = userManager.FindUserById(1);
//            if (foundUser != null)
//            {
//                foundUser.DisplayUserInfo();
//            }

//            // Удаление пользователя
//            Console.WriteLine("Пытаемся удалить пользователя с ID 2:");
//            userManager.RemoveUser(2);

//            Console.WriteLine("Текущий список пользователей:");
//            userManager.DisplayAllUsers();
//        }
//    }
//}
