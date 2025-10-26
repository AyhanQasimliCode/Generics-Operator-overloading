namespace Generics_Operatoroverloading
{
    public class Program
    {
        public static void Main(string[] args)
        {

            #region Generic
            //StringList stringList = new();
            //stringList.Add("Muhammed");
            //stringList.Add("Aksin");
            //stringList.Add("Ilkin");

            //stringList.GetAll();


            //IntList intList = new IntList();
            //intList.Add(1);
            //intList.Add(2);
            //intList.Add(3);

            //intList.GetAll();


            //Book book1 = new()
            //{
            //    Id = 1,
            //    Name = "Qirmizi bashliqli qiz",
            //    Author = "Mehemmed Ezizov"
            //};
            //Book book2 = new()
            //{
            //    Id = 2,
            //    Name = "Bashsiz atli",
            //    Author = "Jack London"
            //};
            //Book book3 = new()
            //{
            //    Id = 3,
            //    Name = "Qumarbaz",
            //    Author = "Dostoyevski"
            //};
            //BookList booklist = new();
            //booklist.Add(book1);
            //booklist.Add(book2);
            //booklist.Add(book3);

            //booklist.GetAll();
            //Book findItem = booklist.GetById(2);
            //Console.WriteLine(findItem.Name);

            //DataList<string> stringList = new();

            //stringList.Add("Salam");
            //stringList.Add("Sagol");
            //stringList.Add("Necesen");

            //stringList.GetAll();

            //DataList<int> intList = new();
            //intList.Add(1);
            //intList.Add(2);
            //intList.Add(3);
            //intList.Add(4);

            //intList.GetAll();

            //DataList<Book, string> bookList = new();

            //bookList.Add(new Book { Id = 1, Name = "Example", Author = "Test" });
            //bookList.Add(new Book { Id = 2, Name = "test", Author = "Tostov" });
            //bookList.Add(new Book { Id = 3, Name = "Salam", Author = "Sagol" });
            //bookList.GetAll();
            #endregion

            Employee employee = new(5);
            Student student = new(19);
            if(employee > student)
            {
                Console.WriteLine(true);
            }
            else
            {
                Console.WriteLine(false);
            }


        }
        #region Generic
        public class DataList<T, U> where T : BookList
        {
            private T[] datas;
            public DataList()
            {
                datas = [];
            }
            public void Add(T item)
            {
                Array.Resize(ref datas, datas.Length + 1);
                datas[datas.Length - 1] = item;

            }
            public void GetAll()
            {
                foreach (var item in datas)
                {
                    if(item is Book book)
                    {
                        Console.WriteLine(book.Name + " - " + book.Author);
                    }
                    else
                    {
                        Console.WriteLine(item);
                    }
                }
            }
        }
        public class StringList
        {
            private string[] arr;
            public StringList()
            {
                arr = new string[0];
            }
            public void Add(string item)
            {
                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] = item;

            }
            public void GetAll()
            {
                foreach (var item in arr)
                {
                    Console.WriteLine(item);
                }
            }
        }
        public class IntList
        {
            private int[] arr;
            public IntList()
            {
                arr = new int[0];
            }
            public void Add(int item)
            {
                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] = item;

            }
            public void GetAll()
            {
                foreach (var item in arr)
                {
                    Console.WriteLine(item);
                }
            }
        }
        public class Book : BookList
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public String Author { get; set; }
        }
        public class BookList
        {
            private Book[] arr;
            public BookList()
            {
                arr = [];
            }
            public void Add(Book item)
            {
                Array.Resize(ref arr, arr.Length + 1);
                arr[arr.Length - 1] = item;

            }
            public void GetAll()
            {
                foreach (var item in arr)
                {
                    Console.WriteLine(item.Name + " " + item.Author);
                }
            }
            public Book GetById(int id)
            {
                foreach(var item in arr)
                {
                    if(item.Id == id)
                    {
                        return item;
                    }
                }
                return null;
            }
        }
        #endregion

        public class Employee
        {
            public int Count { get; set; }
            public int Age { get; set; }
            public Employee(int count)
            {
                Count = count;
            }
            public static bool operator > (Employee employee, Student student)
            {
                return employee.Count > student.Count;
            }
            public static bool operator < (Employee employee, Student student)
            {
                return employee.Count > student.Count;
            }
            public static bool operator == (Employee employee, Student student)
            {
                return employee.Age > student.Age;
            }
            public static bool operator != (Employee employee, Student student)
            {
                return employee.Age < student.Age;
            }
        }

        public class Student
        {
            public int Count { get; set; }
            public int Age { get; set; }
            public Student(int count)
            {
                Count = count;
            }
        }
    }
}