using OCP.After;
using OCP.Befor;
namespace OCP
{
    internal class Program
    {
        static void Main(string[] args)
        {


            var quiz01 = new Befor.Quiz( Befor.QuestionBank.Generate());

            quiz01.Print();


            var quiz02 = new After.Quiz(After.QuestionBank.Generate());

            quiz02.Print();

        }
    }
}
