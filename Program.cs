namespace TextFormat_Activity
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int numInput = 0;
            bool isContinue = true;

            do
            {
                Console.WriteLine("Enter the question number (1-3)");

                try
                {
                    numInput = int.Parse(Console.ReadLine());

                }catch (FormatException)
                {
                    isContinue = false;
                    return;
                }

                if ((numInput > 3) || (numInput < 1))
                {
                    isContinue = false;
                    return;
                }

                switch (numInput) 
                {
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case 1:

                        string defaultParagraph = "i really like sleep   and coding  it's relaxing and fun sometimes i stay up late coding and then sleep late the next day   " +
                            "sleep helps me think better i love coding challenges and solving problems";

                        Console.WriteLine("Enter a paragraph, that will be altered by the program\nIf you don't input a paragraph, there is a default one loaded");

                        string input1 = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(input1))
                        {
                            input1 = defaultParagraph;
                        }

                        AlterParagraph altPar = new AlterParagraph(input1);
                        altPar.changeParagraph();

                        return;
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case 2:
                        return;
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
                    case 3:
                        return;
                    ////////////////////////////////////////////////////////////////////////////////////////////////////////
                    default:
                        return;

                }

            }while (!isContinue);

        }
    }
}
