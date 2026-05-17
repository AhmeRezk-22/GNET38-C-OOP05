namespace oop5
{
    // Define the missing interfaces to fix CS0246 errors
    public interface IEnglishSpeaker
    {
        void Greet();
    }

    public interface IArabicSpeaker
    {
        void Greet();
    }
    #region 2 
    interface IPrintable
    {
        void Print();
    }

    interface IBookable
    {
        bool Book();
        bool Cancel();
    }
    #endregion
    #region 1

    /*
     Part 01 (Theory)

Q1: Interface

عقد (Contract) بيحدد ميثودز بدون implementation
الفوائد:
loose coupling
polymorphism
testing أسهل
extensibility

Q2: Problem

a) المشكلة: نفس الميثود Greet
→ الكلاس مش بيفرق بينهم

b) الحل:
*/

    class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IEnglishSpeaker.Greet()
        {
            Console.WriteLine("Hello");
        }

        void IArabicSpeaker.Greet()
        {
            Console.WriteLine("Ahlan");
        }
    }

    //  Explicit Interface Implementation

    // c)  لا مينفعش ننادي ع طول

    //((IEnglishSpeaker)translator).Greet();
    //((IArabicSpeaker)translator).Greet();
    /*
Q3: Shallow vs Deep Copy

Shallow: بينسخ reference
Deep: بينسخ object كامل

الخطر: تغيير النسخة يغير الأصل

Q4: Output

Dev - Testing
QA - Testing

السبب: الاتنين بيشاوروا على نفس Department
    */
    #endregion

    #region 2 complete 
    class Ticket : IPrintable, IBookable, ICloneable
    {
        public string MovieName;
        public bool IsBooked;

        public virtual void Print()
        {
            Console.WriteLine($"{MovieName} | Booked: {IsBooked}");
        }

        public bool Book()
        {
            if (IsBooked) return false;
            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked) return false;
            IsBooked = false;
            return true;
        }

        public virtual object Clone()
        {
            return this.MemberwiseClone(); // override for deep later
        }
    }
    #endregion
    class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            foreach (var item in items)
                item.Print();
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
