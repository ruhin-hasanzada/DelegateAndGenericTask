namespace Task1114
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //List<IPayment> list = new List<IPayment>() { new CardPayment(100), new CashPayment(500), new CardPayment(300), new CashPayment(200) };

            //foreach (var item in list)
            //{
            //    item.Pay(100);
            //    item.GetPaymentInfo();
            //}



            //IRepository<Student> studentRepository = new InMemoryRepository<Student>();

            //Student student = new Student(1,"Ruhin",20);
            //Student student1 = new Student(2, "Hesen", 12);
            //Student student2 = new Student(3, "Ayxan", 32);

            //studentRepository.Add(student);
            //studentRepository.Add(student2);
            //studentRepository.Add(student1);

            //studentRepository.Delete(student);
            //List<Student> students = studentRepository.GetAll();

            //foreach (var item in students)
            //{
            //    Console.WriteLine($"Student Id: {item.Id} , Student Name: {item.Name} , Student Age: {item.Age}");
            //}


            Product p1 = new Product(1,"Pc",500);
            Product p2 = new Product(2, "Ps", 700);
            Product p3 = new Product(3, "Tv", 1200);

            List<Product> products = new List<Product>()
            {
                p1, p2, p3  
            };

            List <Product> newProducts =  Product.FilterProduct(products , p => p.Price > 600);
            

            foreach (var item in newProducts)
            {
                Console.WriteLine($"Product id: {item.Id} , Produtc Name: {item.Name} , Product Price: {item.Price}");
            }
        }
    }
}
