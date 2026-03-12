using System;
using System.Collections.Generic;
using System.Text;

namespace TextFormat_Activity
{
    internal class AlterParagraph
    {
        private string input1;

        public AlterParagraph(string input1)
        {
            this.input1 = input1;
        }

        public void setInput1(string input1)
        {
            this.input1 = input1;
        }

        public string getInput1()
        {
            return this.input1;
        }

        public void changeParagraph()
        {

            string input1 = this.input1;

            //testing for double spaces/////////////////////////////////////////////////////////////////////////////////

            bool isRepeatDoubleSpace = false;

            do
            {
                isRepeatDoubleSpace = false;
                for (int i = 0; i < input1.Length - 1; i++)
                {

                    if ((input1[i] == ' ') && (input1[i + 1] == ' '))
                    {

                        input1 = input1.Remove(i, 1);
                        isRepeatDoubleSpace = true;
                        break;

                    }

                }
            } while (isRepeatDoubleSpace);

            //Inserting fullStops//////////////////////////////////////////////////////////////////////////////////////

            int insertCount = 0;

            for (int k = 1; k <= (input1.Length / 50); k++)
            {

                int insertPos = input1.IndexOf(" ", 50 * k + insertCount);

                if (insertPos != -1)
                {
                    input1 = input1.Insert(insertPos, ".");
                    insertCount++;
                }

            }

            //Capitalization//////////////////////////////////////////////////////////////////////////////////////////

            char upperChar = char.ToUpper(input1[1]);

            for (int u = 0; u < input1.Length; u++)
            {

                if (input1[u] == 'i')
                {
                    input1.Insert(u, "I");
                }

            }


            //print the string/////////////////////////////////////////////////////////////////////////////////////////
            Console.WriteLine(input1);

        }

    }
}
