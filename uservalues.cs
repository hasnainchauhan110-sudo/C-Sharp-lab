//reading values from users
using System;
	class user{
		static void Main(){
			Console.WriteLine("enter your name : ");
			String name=Console.ReadLine();
			
			Console.WriteLine("enter your age : ");
			int age= Convert.ToInt32(Console.ReadLine());
			Console.WriteLine(" your age is : "+age);
			
			Console.WriteLine("enter your rollno : ");
			long rollno = Convert.ToInt64(Console.ReadLine());
			
			Console.WriteLine("enter your adhar number : ");
			double adhar = Convert.ToDouble(Console.ReadLine());
			
			Console.WriteLine(" your adhar number : "+adhar);
		}
	}