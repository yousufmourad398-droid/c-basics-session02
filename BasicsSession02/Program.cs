namespace BasicsSession02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Book
            //Book book = new Book();
            //book.title = "The Great ";
            //book.pages = 180;
            //Console.WriteLine(book.pages);
            //Console.WriteLine(book.title);
            //Console.WriteLine(book.ToString());
            //Console.WriteLine(book.GetType());
            //Console.WriteLine(book.GetHashCode());
            //Console.WriteLine(book.Equals(book));
            #endregion
            #region casting 
            //            int pages = "464"; //compile time error
            // int pages = 464; 
            //int x = 10;
            //float y = 0;
            //try
            //{
            //    double result = x / y;

            //}
            //catch (Exception)
            //{
            //    Console.WriteLine("cannont divide by zero");

            //    throw;
            //}
            //int pages = 100;
            //double d = pages;
            //double price = 10.5;
            //int priceInt = (int)price;
            //string text = "100";
            //int textInt = Convert.ToInt32(text);
            //string textyear = "2023";
            //int textyearInt = int.Parse(textyear);
            //string badtext="abc";
            //bool Isparsed = int.TryParse(badtext, out int badtextInt);
            //if (Isparsed)
            //{
            //    Console.WriteLine(badtextInt);
            //}
            //else
            //{
            //    Console.WriteLine("invaild number");
            //}
            #endregion
            #region string && boxing
            //int pages = 464;
            //string pagesStr = pages.ToString();
            //Console.WriteLine(pagesStr.GetType()); // الناتج: System.String

            //int copies = 100;
            //object boxedCopies = copies;          // Boxing (نقل القيمة من Stack إلى Heap)
            //int unboxedCopies = (int)boxedCopies; // Unboxing (استرجاع القيمة من Heap إلى Stack)

            //Console.WriteLine(boxedCopies);   // 100
            //Console.WriteLine(unboxedCopies); // 100
            #endregion



        }
    }
}
