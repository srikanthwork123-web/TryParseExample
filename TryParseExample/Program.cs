using System;

class Program
{
    static void Main()
    {
        //create string & integer
        string s = "1234";
        // string s = "Hello";
        string s1=null;
        int n;//For out noneed to pass the intial value.

        //try to convert "1234" into "int" data type. If the conversion is successful, it returns the value into the "out" parameter & "true" directly.
        //If the conversion is unsuccessful, it returns "false".
        // bool b = int.TryParse(s, out n);//===uncomment this one and try once.
        bool b = int.TryParse(s1, out n);
        //chaniging int type
        //*************Two ways we can convert the data into one type another type*************
        int result=int.Parse(s);//here we are converting string type to  int type
        int result1 = Convert.ToInt32(s);//here we are converting string type to int type.
        //*****int .parse doesn't handle the null values it will throw error at runtime.
        //**Convert.ToInt32() handle the null values ,it will return empty;
        //int result4 = int.Parse(s1);//Here it will throw the error.beacuse int.parse doesnot handle null values.
        int result5 = Convert.ToInt32(s1);//Convert.ToInt32 it handles the null values.it will not throw any error,if null value is there it will return Default value of datatype
        //****************************************
        //display
        System.Console.WriteLine(n); //Output: 1234
        System.Console.WriteLine(b); //Output: True

        System.Console.ReadKey();
    }
}

